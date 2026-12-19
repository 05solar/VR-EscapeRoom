"""Record the control room and the closing broadcast with the existing Korean voices."""
from pathlib import Path
import numpy as np
import soundfile as sf
from supertonic import TTS
root=Path(__file__).resolve().parents[1]/"Assets"/"Resources"
script={s.split("|")[0]:s.split("|")[2] for s in (root/"Endings.txt").read_text("utf-8-sig").splitlines() if s}
tts=TTS(model="supertonic-3", auto_download=False, intra_op_num_threads=5)
rate=tts.sample_rate
cues=[("cheer","M1",1.05),("graduate","M2",1.08),("arrestNews","F5",1.16),("arrestReport","F5",1.17),("blastReport","F5",1.17)]
for h,voice in enumerate(("F3","M2","M1","M4")):
    for key in ("callHelp","callWhere"):
        script[key+str(h)]=script[key]
        cues.append((key+str(h),voice,1.17))
for i,(key,voice,speed) in enumerate(cues):
    np.random.seed(57+i)
    x=tts.synthesize(script[key].replace("와!!","와!").replace("!!","!"),voice_style=tts.get_voice_style(voice_name=voice),lang="ko",speed=speed,total_steps=16)[0].ravel()
    a=np.flatnonzero(np.abs(x)>.02*np.abs(x).max())
    x=x[max(0,a[0]-rate//14):a[-1]+rate//7].copy()
    x*=min(.9/np.abs(x).max(),.135/np.std(x))
    edge=np.linspace(0,1,rate//100)
    x[:len(edge)]*=edge
    x[-len(edge):]*=edge[::-1]
    sf.write(root/"Story"/(key+".wav"),x,rate,subtype="PCM_16")
    print(key,len(x)/rate)
