using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Collections;
using System.Collections.Generic;

public partial class Spring {
    AudioSource voice,ambience;
    Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    void InitSound(){
        voice=gameObject.AddComponent<AudioSource>();
        foreach(var clip in Resources.LoadAll<AudioClip>("SFX")){
            clip.LoadAudioData();
            sounds.Add(clip.name,clip);
        }
        ambience=gameObject.AddComponent<AudioSource>();ambience.loop=true;
        cinemaSound=gameObject.AddComponent<AudioSource>();
        partAudio=gameObject.AddComponent<AudioSource>();
        lockAudio=gameObject.AddComponent<AudioSource>();
    }
    void SetAmbience(string area){
        bool outside=area=="forest"||area=="lake";
        string id=outside?(r.phase=="forest"?"street":"forest"):"air";
        if(ambience.clip==sounds[id])return;
        ambience.clip=sounds[id];ambience.volume=cfg.bgm*.0016f;ambience.Play();
    }
    int shoeSide;
    string Footfall(string surface){
        // Keep left and right contacts alternating and vary the take for each foot.
        shoeSide^=1;
        if(shoeSide==0)return Random.value<.5f?surface:surface+"B";
        return surface+(Random.value<.5f?"Alt":"C");
    }
    // A single moving part and a single latch can sound at once, even on fast input.
    AudioSource partAudio,lockAudio;
    float lastPartAt=-1;
    static float PuzzleGain(string id)=>id switch {
        "dial" or "tick" or "glassTap" or "remote"=>.105f,
        "lift" or "cargo" or "door"=>.079f,
        "gearSeat" or "woodSlide" or "threadPull" or "waterPour"=>.135f,
        "weight" or "wood" or "match" or "key"=>.126f,
        "snap" or "clack"=>.19f,
        "reject"=>.115f,
        "pageTurn"=>.21f,
        // Keep the stage cues distinct and audible at similar perceived levels.
        "step"=>.126f, "clap"=>.225f, "stageRustle"=>.155f,
        _=>.15f
    };
    void PuzzleFx(string id,float pitch=1,bool latch=false){
        var channel=latch?lockAudio:partAudio;
        var clip=sounds[id];
        float now=Time.unscaledTime;
        if(!latch&&channel.clip==clip&&now-lastPartAt<.068f&&channel.isPlaying)return;
        if(!latch)lastPartAt=now;
        channel.Stop();
        channel.clip=clip;
        channel.pitch=pitch;
        channel.volume=cfg.fx*.01f*PuzzleGain(id);
        if(channel.volume<=0)return;
        if(latch&&now-lastPartAt<.13f)channel.PlayDelayed(.13f-(now-lastPartAt));
        else channel.Play();
    }
    void Fx(string id,Vector3 at=default){
        bool foot=id=="step"||id=="tile"||id=="road"||id=="carpet";
        float footLevel=id=="carpet"?.16f:id=="road"?.36f:.32f;
        if(foot)id=Footfall(id);
        var clip=sounds[id];
        var go=new GameObject(id);go.transform.position=at;
        var a=go.AddComponent<AudioSource>();a.spatialBlend=at==default?0:1;a.minDistance=1.7f;
        float gain=id=="breath"?.105f:foot?footLevel*(1-.53f*duck):id=="tick"?(IsDetail?.045f:.22f):id=="ui"?.32f:.7f;
        if(foot||id=="gulp"||id=="wood"||id=="bite")a.pitch=Random.Range(.965f,1.035f);
        a.ignoreListenerPause=id=="ui";
        a.volume=cfg.fx*.01f*gain;
        a.clip=clip;a.Play();Destroy(go,clip.length/a.pitch+.1f);
    }
    void PlayRadioMemo()=>Tell(RadioMemo,4.6f);
    bool tracked=true,xrMenu,xrUse,xrSwing,xrClick,xrBag,xrPut,xrSkip,lastGrip,lastTurn,lastMove;
    Vector3 origin,hand,off;
    Quaternion handRot,offRot;
    TextMesh xrLabel;
    Transform dot;
    LineRenderer aimLine;
    Material aimMaterial;
    void CreateXRPointer(){
        aimLine=new GameObject("Controller aim").AddComponent<LineRenderer>();
        aimLine.gameObject.layer=5;
        aimMaterial=new Material(Resources.Load<Shader>("Ink"));
        aimLine.sharedMaterial=aimMaterial;
        aimLine.useWorldSpace=true;
        aimLine.positionCount=2;
        aimLine.startWidth=.003f;aimLine.endWidth=.0017f;
        aimLine.startColor=new Color(.73f,.91f,1,.18f);
        aimLine.endColor=new Color(.86f,.97f,1,.69f);
        aimLine.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        aimLine.enabled=false;
    }
    float xrAimDistance=1.24f;
    IEnumerator InitXR(){
        usingLeft=cfg.left;
        var mgr=XRGeneralSettings.Instance.Manager;yield return mgr.InitializeLoader();
        if(!mgr.activeLoader){Debug.LogWarning("OpenXR unavailable");yield break;}
        mgr.StartSubsystems();
        for(int i=0;i<120&&!InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid;i++)yield return null;
        if(!InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid){mgr.StopSubsystems();mgr.DeinitializeLoader();yield break;}
        vr=true;Application.runInBackground=true;
        xrLabel=Ink(null,"",0,0,0,.043f);dot=Ball(null,0,0,0,.009f,.009f,.009f,White);
        CreateXRPointer();InitXRComfort();
    }
    void Recenter()=>AlignXR(true);
    void StickAxes(Vector2 main,Vector2 secondary,out Vector2 move,out float turn){
        if(SingleXR){
            // An occluded left controller must never convert right-stick strafing to yaw.
            if(!cfg.single&&cfg.moveRight!=usingLeft){move=main;turn=0;return;}
            // Keep forward movement when the stick crosses a diagonal.
            move=new Vector2(0,main.y);turn=main.x;
            return;
        }
        bool mainMoves=cfg.moveRight!=cfg.left;
        move=mainMoves?main:secondary;
        turn=(mainMoves?secondary:main).x;
    }
    void MoveXR(float dt){
        StickAxes(mainPad.stick,secondPad.stick,out var move,out var turn);
        var walkPad=SingleXR||cfg.moveRight!=cfg.left?mainPad:secondPad;
        if(HoloActive&&!walkPad.hasAxis)ResetXRMove();
        DriveXR(dt,move,turn,xrDuck);
        UpdateXRHands();
        PrepareGrip(dt);
    }
    void VRPointer(){
        var t=canvas.transform;
        if(pin||!Menu&&!filmMode){
            var facing=Menu||filmMode?LevelPanel(eye.forward):eye.rotation;
            t.SetPositionAndRotation(eye.position+facing*Vector3.forward*1.6f,facing);pin=false;
        }
        var plane=new Plane(t.forward,t.position);pointer=Vector2.one*-50;
        if(plane.Raycast(ray,out float len)){
            Vector3 q=t.InverseTransformPoint(ray.GetPoint(len));pointer=new Vector2(800+q.x,450-q.y);
        }
        bool show=controllersReady&&tracked&&Free&&!Menu&&!HoloActive&&!headBlocked&&blinkTime==0;
        dot.gameObject.SetActive(show);
        dot.position=ray.GetPoint(Mathf.Max(.04f,xrAimDistance-.015f));
        bool pointAtMenu=Menu&&!DirectBoard&&panel!="bathFilm"&&panel!="meal"&&panel!="screening";
        if(!controllersReady)pointer=Vector2.one*-50;
        // A short ray stays visible even when the cursor is off the edge of a panel.
        aimLine.enabled=controllersReady&&tracked&&(pointAtMenu||show&&swingAge>.45f);
        if(aimLine.enabled){
            aimLine.SetPosition(0,ray.GetPoint(.025f));
            float end=pointAtMenu?(len>0?Mathf.Min(2.6f,len-.012f):1.2f):xrAimDistance;
            aimLine.SetPosition(1,ray.GetPoint(Mathf.Max(.03f,end)));
        }
        xrLabel.text=show&&target&&target.label!=""?target.label+"\n"+(pointWithSecond?SupportHand+" 트리거":ActionKey+"  상호작용"):"";
        if(target){xrLabel.transform.position=Vector3.MoveTowards(focus,eye.position,.12f)+eye.up*.075f;xrLabel.transform.rotation=eye.rotation;}
    }
}
