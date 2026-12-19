"""Cache the supplied Pretendard webfonts as TrueType faces for ReportLab."""
from pathlib import Path
from urllib.request import urlopen
from fontTools.ttLib import TTFont

dest = Path("Logs/GuideFonts")
dest.mkdir(exist_ok=True, parents=True)
for name in ("Regular", "SemiBold", "Bold", "ExtraBold"):
    target = dest / (name + ".ttf")
    if not target.exists():
        web = target.with_suffix(".woff2")
        uri = "https://cdn.jsdelivr.net/gh/projectnoonnu/pretendard@1.0/Pretendard-" + name + ".woff2"
        web.write_bytes(urlopen(uri, timeout=40).read())
        face = TTFont(web)
        face.flavor = None
        face.save(target)
        print(name, face["name"].getDebugName(1))
