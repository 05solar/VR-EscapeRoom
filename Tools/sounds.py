"""Prepare CC0 samples from sounds.json. Run manually, never during gameplay."""
import json
import sys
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


# Short, tapered takes for close-up controls. Keep the full-length world sounds.
# Source cue, in/out seconds in the original recording, high cutoff in Hz.
details = {
    "pageTurn": ("paper", 1.08, 1.39, 6600),
    "threadPull": ("soft", 1.26, 1.46, 5800),
    "woodSlide": ("drawer", .055, .39, 3400),
    "waterPour": ("valve", 2.025, 2.455, 4800),
    "stageRustle": ("curtain", .58, 1.34, 6200),
    "gearSeat": ("gear", .48, .79, 3900),
}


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
    if name in details:
        x = signal.sosfilt(signal.butter(3, details[name][3], fs=rate, output="sos"), x)
        x[:320] *= np.linspace(0, 1, 320)
        n = min(len(x) // 3, 2880)
        x[-n:] *= np.linspace(1, 0, n)
    elif name == "breath":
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
    if name in details:
        # Match the loudest 50 ms, with headroom for short transients.
        levels = signal.fftconvolve(x*x, np.ones(1600)/1600, mode="valid")
        x *= min(.65/peak, .13/np.sqrt(levels.max()))
    else:
        x *= min(0.89 / peak, 0.16 / np.sqrt(np.mean(x ** 2)))
    sf.write(dest / (name + ".wav"), x, rate, subtype="PCM_16")


sources = cues.copy()
if '--details-only' in sys.argv:
    cues.clear()
for name, (base, start, end, _) in details.items():
    label, src, _, _, title, user, link, url = sources[base]
    cues[name] = (label, src, start, end, title, user, link, url)

for name, (label, src, start, end, title, user, link, url) in cues.items():
    prepare(name, src, start, end, url)
print(f"Prepared {len(cues)} clips from {len({v[6] for v in cues.values()})} sources.")
