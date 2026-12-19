"""Local Korean speech for the basement recording and the wall intercom."""
from host import ROOT, TTS, render, np, sf

def shaken(clip, rate, index, breath):
    # Preserve the line lengths. Let the held vowels waver and catch the
    # breath between phrases, using the sob from the third speaker's take.
    t = np.arange(len(clip)) / rate
    phase = 2*np.pi*(4.6+.35*index)*t+.71*np.sin(9*t+index)
    swell = .55+.45*np.sin(5*t+index)
    delay = (.0012+.0014*swell)*np.sin(phase)+.0032*np.sin(11*t)
    out = np.interp(t+delay,t,clip)*(1-.29*swell*(1-np.cos(phase)))
    if index < 2:
        for offset,speed in [(.84,1.28 if index else 1.1),(len(clip)/rate-.46,1.39 if index else .99)]:
            n = int(offset*rate)
            gasp = np.interp(np.arange(0,len(breath),speed),np.arange(len(breath)),breath)
            out[n:n+len(gasp)] += (.46 if offset<1 else .32)*gasp*np.hanning(len(gasp))
    return out

def main():
    model = TTS(model="supertonic-3", auto_download=True, intra_op_num_threads=5)
    lines = {k: text for k, _, text in (s.split("|", 2) for s in
             (ROOT / "Story.txt").read_text("utf-8-sig").splitlines() if s.strip())}
    rendered = {}
    for key, name, speed, seed, beat in [
        ("plea0","M3",.88,82,.45), ("plea1","F2",.82,41,.5),
        ("plea2","M5",.83,71,.52), ("protest","M3",.95,91,.22),
        ("protest1","M5",.87,86,.22), ("protest2","F2",.92,51,.22),
        ("protest3","M3",.97,33,.25), ("protest4","M5",.94,72,.28)
    ]:
        tempo = 1.08 if key.startswith("protest") else 1.
        voice=model.get_voice_style(voice_name=name)
        text=lines[key].replace("…","...").replace("흐흑,", "흐흑...")
        text=text.replace("부수지마세요","부수지 마세요")
        clip=render(model,voice,text,speed,seed,beat,tempo)
        print(key,len(clip)/model.sample_rate)
        rendered[key] = clip
    rate = model.sample_rate
    breath = rendered["plea2"][int(rate*1.06):int(rate*1.47)]
    for key,clip in rendered.items():
        if key.startswith("plea"):
            clip = shaken(clip,rate,int(key[-1]),breath)
        sf.write(ROOT / "Story" / f"{key}.wav",clip,model.sample_rate,subtype="PCM_16")

if __name__ == "__main__":
    main()
