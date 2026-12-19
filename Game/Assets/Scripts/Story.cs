using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    const float FailureLength=15.85f;
    readonly Dictionary<string,(string line,float seconds,AudioClip clip)> script=new Dictionary<string,(string,float,AudioClip)>();
    float nextLine;
    Camera ShotCamera=>vr?filmCam:cam;
    void LoadStory(){
        foreach(string source in new[]{"Story","Endings"})
        foreach(string line in Resources.Load<TextAsset>(source).text.Split('\n')){
            if(string.IsNullOrWhiteSpace(line))continue;
            var parts=line.Trim().TrimStart('\uFEFF').Split('|');
            float duration=float.Parse(parts[1],System.Globalization.CultureInfo.InvariantCulture);
            bool voiced=EndingVoice(parts[0])||parts[0].StartsWith("powerWalk")||parts[0].StartsWith("news")||parts[0].StartsWith("tv")||parts[0]=="pier"||parts[0].StartsWith("plea")||parts[0].StartsWith("protest");
            string key=parts[0];
            if(key=="callHelp"||key=="callWhere"){
                for(int h=0;h<Run.Jobs.Length;h++){
                    var call=Resources.Load<AudioClip>("Story/"+key+h);
                    if(call)call.LoadAudioData();
                    script[key+h]=(parts[2],duration,call);
                }
                continue;
            }
            var clip=voiced?Resources.Load<AudioClip>("Story/"+key):null;
            if(clip)clip.LoadAudioData();
            script[key]=(parts[2],duration,clip);
        }
    }
    float Say(string id){
        var cue=script[id];
        voice.Stop();voice.clip=cue.clip;
        if(!cue.clip){
            float seconds=cue.seconds>0?cue.seconds:4;
            Tell(cue.line,seconds,true);
            return seconds;
        }
        voice.volume=cfg.dialog*.01f;voice.Play();
        if(cfg.caption)Tell(cue.line,id.StartsWith("powerWalk")?Mathf.Max(cue.seconds,cue.clip.length):cue.clip.length,true);
        return cue.clip.length;
    }
    void Cue(int index,float at,string id){
        if(elapsed<at||subIndex>=index)return;
        subIndex=index;Say(id);
    }
    void EnableScreen(){
        if(!vr)return;
        filmMode=true;pin=true;
        if(!filmRT){
            filmRT=new RenderTexture(1280,720,24);
            filmCam=Node(null,Vector3.zero).gameObject.AddComponent<Camera>();
            filmCam.stereoTargetEye=StereoTargetEyeMask.None;filmCam.targetTexture=filmRT;
            filmCam.nearClipPlane=.023f;filmCam.farClipPlane=60;
            filmCam.cullingMask&=~((1<<5)|(1<<ComfortLayer)|(1<<StudioLayer)|(1<<ReflectionLayer));
        }
        filmCam.clearFlags=CameraClearFlags.SolidColor;filmCam.backgroundColor=cam.backgroundColor;
        filmCam.enabled=true;
    }
    void StopCinema(){
        ClearRuins();ClearFinale();
        filmMode=false;nextLine=0;
        if(wallVoice)wallVoice.Stop();
        if(filmCam)filmCam.enabled=false;
        if(voice)voice.Stop();
        if(haze){haze.gameObject.SetActive(false);Destroy(haze.gameObject);haze=null;}
        if(lakeRoot)lakeRoot.gameObject.SetActive(false);
        if(cinemaSound)cinemaSound.Stop();
        if(cam)cam.backgroundColor=C("182938");
        shoreBuilt=false;
    }
    void Frame(Vector3 from,Vector3 focus,float fov){
        var c=ShotCamera;c.transform.SetPositionAndRotation(from,Quaternion.LookRotation(focus-from));
        c.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(fov*.5f*Mathf.Deg2Rad)*Mathf.Max(1,1.7778f/c.aspect));
    }
}
