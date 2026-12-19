"""Render the masked host locally. Run separately to leave the anchor clips alone."""
from pathlib import Path
import subprocess

import numpy as np
import soundfile as sf
from supertonic import TTS
from news import change_tempo

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Resources"
# Speed, seed, beat after each line. Leave space for the host's glance at the clock.
HOST_TEMPO = 1.5
CUES = [
    (.94, 37, .22), (1.00, 63, .40), (1.04, 72, .66),
    (1.04, 62, .21), (1.00, 81, .48), (.96, 48, .31),
    (1.03, 82, .27), (1.04, 73, .29), (1.04, 5, .36),
]


def mask(audio, rate):
    # A delayed, pitch-shifted shadow keeps consonants in the dry voice intelligible.
    graph = (
        "[0:a]highpass=f=65,lowpass=f=7800,asplit=2[main][copy];"
        f"[copy]asetrate={round(rate*.78)},aresample={rate},atempo=1.28205,"
        "lowpass=f=2900,adelay=28[low];"
        "[main][low]amix=inputs=2:weights='1 .46':duration=first:normalize=0,"
        "tremolo=f=37:d=.32,equalizer=f=2200:t=q:w=1.2:g=2,"
        "acompressor=threshold=.12:ratio=2.3:attack=6:release=120"
    )
    data = subprocess.run(
        ["ffmpeg", "-v", "error", "-f", "f32le", "-ar", str(rate), "-ac", "1",
         "-i", "pipe:0", "-filter_complex", graph, "-ar", str(rate), "-f", "f32le", "pipe:1"],
        input=np.asarray(audio, dtype="<f4").tobytes(), stdout=subprocess.PIPE, check=True
    ).stdout
    return np.frombuffer(data, dtype="<f4").copy()


def render(model, voice, text, speed, seed, beat, tempo=HOST_TEMPO):
    rate = model.sample_rate
    text = text.replace("15분", "십오 분").replace("……", "...")
    np.random.seed(seed)
    audio, _ = model.synthesize(text, voice_style=voice, lang="ko", speed=speed, total_steps=12)
    audio = audio.ravel()
    hop = rate // 100
    energy = np.sqrt(np.mean(audio[:len(audio)//hop*hop].reshape(-1, hop)**2, axis=1))
    voiced = np.flatnonzero(energy > .021*energy.max())
    start = max(0, (voiced[0]-8)*hop)
    end = (voiced[-1]+11)*hop
    speech = audio[start:end]
    speech = mask(speech*(.102/np.std(speech)), rate)
    speech *= min(.83/np.max(np.abs(speech)), .116/np.std(speech))
    fade = np.linspace(0, 1, rate//80)
    speech[:len(fade)] *= fade
    speech[-len(fade):] *= fade[::-1]
    return change_tempo(np.pad(speech, (0, round(beat*rate))), rate, tempo)


def main():
    lines = {k: text for k, _, text in (s.split("|", 2) for s in
             (ROOT / "Story.txt").read_text("utf-8-sig").splitlines() if s.startswith(("tv", "pier|")))}
    cues = {f"tv{i}": cue for i, cue in enumerate(CUES)}
    cues["pier"] = (.96, 42, .35)
    assert lines.keys() == cues.keys()
    model = TTS(model="supertonic-3", auto_download=True, intra_op_num_threads=5)
    voice = model.get_voice_style(voice_name="M5")
    for key, cue in cues.items():
        clip = render(model, voice, lines[key], *cue)
        print(key, round(len(clip)/model.sample_rate, 2), flush=True)
        sf.write(ROOT / "Story" / f"{key}.wav", clip, model.sample_rate, subtype="PCM_16")


if __name__ == "__main__":
    main()
