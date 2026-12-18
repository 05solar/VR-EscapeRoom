"""Prepare CC0 samples from sounds.json. Run manually, never during gameplay."""
import json
import time
from pathlib import Path
from math import gcd
from urllib.request import urlopen

import numpy as np
import soundfile as sf
from scipy import signal

root = Path(__file__).resolve().parents[1]
cache = root / "Logs/sfx"
dest = root / "Assets/Resources/SFX"
cache.mkdir(parents=True, exist_ok=True)
dest.mkdir(parents=True, exist_ok=True)
cues = json.loads(Path(__file__).with_suffix(".json").read_text("utf8"))
rate = 32000
loops = {"shower", "tap", "air", "street", "forest"}


def prepare(name, src, start, end, url):
    path = cache / (src + Path(url).suffix)
    if not path.exists():
        time.sleep(0.5)
        with urlopen(url, timeout=45) as response:
            path.write_bytes(response.read())
    audio, hz = sf.read(path, always_2d=True)
    audio = audio[round(start * hz):round(end * hz)].mean(axis=1)
    filt = signal.butter(2, 40, btype="high", fs=hz, output="sos")
    div = gcd(hz, rate)
    x = signal.resample_poly(signal.sosfilt(filt, audio), rate // div, hz // div)
    if name == "breath":
        # Soften the hiss and both edges of the single, quiet exhalation.
        x = signal.sosfilt(signal.butter(2, [140, 3400], btype="bandpass", fs=rate, output="sos"), x)
        n = round(rate * .09)
        x[:n] *= np.linspace(0, 1, n)
        x[-n:] *= np.linspace(1, 0, n)
    elif name.startswith("carpet"):
        # Roll off low microphone movement without pitching up the shoes.
        x = signal.sosfilt(signal.butter(3, 125, btype="high", fs=rate, output="sos"), x)
        x[-1800:] *= np.linspace(1, 0, 1800)
        x[:240] *= np.linspace(0, 1, 240)
    elif name in loops:
        n = round(rate * 0.3)
        u = np.linspace(0, np.pi / 2, n)
        x = np.r_[x[n:-n], x[-n:] * np.cos(u) + x[:n] * np.sin(u)]
    else:
        n = min(len(x) // 8, round(rate * 0.03))
        x[:32] *= np.linspace(0, 1, 32)
        x[-n:] *= np.linspace(1, 0, n)
    peak = np.max(np.abs(x))
    if peak < 1e-5:
        raise ValueError(name)
    x *= min(0.89 / peak, 0.16 / np.sqrt(np.mean(x ** 2)))
    sf.write(dest / (name + ".wav"), x, rate, subtype="PCM_16")


for name, (label, src, start, end, title, user, link, url) in cues.items():
    prepare(name, src, start, end, url)
print(f"Prepared {len(cues)} clips from {len({v[6] for v in cues.values()})} sources.")
