"""Render the four unmasked readings of the demolition ending."""
from pathlib import Path
import numpy as np
import soundfile as sf
from supertonic import TTS

root = Path(__file__).resolve().parents[1] / "Assets/Resources"
lines = {row.split("|")[0]: row.split("|")[2] for row in (root / "Story.txt").read_text("utf-8-sig").splitlines()
            if row.startswith("powerWalk")}
model = TTS(model="supertonic-3", auto_download=True, intra_op_num_threads=5)
rate = model.sample_rate
for role, (style, speed, seed) in enumerate([
        ("F3", .94, 34), ("M2", .96, 52), ("M1", .96, 46), ("M4", .93, 81)]):
    text = lines[f"powerWalk{role}"]
    np.random.seed(seed)
    voice = model.get_voice_style(voice_name=style)
    sound, _ = model.synthesize(text.replace("좋으면 ", "좋으면, "), voice_style=voice,
                                lang="ko", speed=speed, total_steps=16)
    sound = sound.ravel()
    voiced = np.flatnonzero(np.abs(sound) > .025 * np.abs(sound).max())
    sound = sound[max(0, voiced[0]-rate//13):voiced[-1]+rate//6].copy()
    sound *= min(.91/np.abs(sound).max(), .15/sound.std())
    edge = np.linspace(0, 1, rate//80)
    sound[:len(edge)] *= edge
    sound[-len(edge):] *= edge[::-1]
    sound = np.pad(sound, (0, rate//4))
    print(style, len(sound)/rate)
    sf.write(root / "Story" / f"powerWalk{role}.wav", sound, rate, subtype="PCM_16")
