"""Render the six Korean news clips locally with Supertonic 3 and SoundFile."""
from pathlib import Path
import subprocess

import numpy as np
import soundfile as sf

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Resources"


def sentence(model, voice, left, right, index):
    # Each pair shares the comma's breath and intonation. Only the captions change there.
    np.random.seed(22 + index)
    audio, _ = model.synthesize(
        left + " " + right, voice_style=voice, lang="ko", speed=1.02, total_steps=12
    )
    rate = model.sample_rate
    audio = audio.ravel()
    hop = rate // 100
    rms = np.sqrt(np.mean(audio[:len(audio)//hop*hop].reshape(-1,hop)**2, axis=1))
    rms /= rms.max()
    voiced = np.flatnonzero(rms > .035)
    start = max(0, voiced[0]-9)
    end = min(len(rms), voiced[-1]+16)
    expected = start + (end-start)*len(left)/(len(left)+len(right))
    edges = np.diff(np.r_[False, rms < .022, False].astype(int))
    pauses = [(a,b) for a,b in zip(np.flatnonzero(edges==1),np.flatnonzero(edges==-1))
              if b-a>=5 and abs((a+b)/2-expected)<.15*(end-start)]
    if not pauses:
        raise ValueError(f"No mid-sentence pause in news{index}")
    a,b = max(pauses,key=lambda pair:pair[1]-pair[0]-.12*abs(sum(pair)/2-expected))
    cut = (a+b)//2
    audio *= min(.9/np.max(np.abs(audio)), .11/np.std(audio))
    print(index, "pause", a/100, b/100, "length", (end-start)/100)
    return audio[start*hop:cut*hop], audio[cut*hop:end*hop]


NEWS_TEMPO = 1.5


def change_tempo(audio, rate, speed):
    """Keep the speaker's pitch while scaling the entire clip, including its quiet tail."""
    result = subprocess.run(
        ["ffmpeg", "-v", "error", "-f", "f32le", "-ar", str(rate), "-ac", "1",
         "-i", "pipe:0", "-af", f"atempo={speed}", "-f", "f32le", "pipe:1"],
        input=np.asarray(audio, dtype="<f4").tobytes(), capture_output=True, check=True
    )
    samples = np.frombuffer(result.stdout, dtype="<f4")
    target = round(len(audio) / speed)
    if abs(len(samples) - target) > rate * .05:
        raise ValueError("Unexpected speech duration")
    return np.pad(samples[:target], (0, max(0, target - len(samples))))


def main():
    from supertonic import TTS

    lines = {k: text for k, _, text in (s.split("|",2) for s in
             (ROOT / "Story.txt").read_text("utf-8-sig").splitlines() if s)}
    model = TTS(model="supertonic-3", auto_download=True, intra_op_num_threads=5)
    voice = model.get_voice_style(voice_name="F5")
    clips = []
    for i in (0,2,4):
        clips.extend(sentence(model,voice,lines[f"news{i}"],lines[f"news{i+1}"],i))
    for i, clip in enumerate(clips):
        sf.write(ROOT / "Story" / f"news{i}.wav",change_tempo(clip, model.sample_rate, NEWS_TEMPO),model.sample_rate,subtype="PCM_16")


if __name__ == "__main__":
    main()
