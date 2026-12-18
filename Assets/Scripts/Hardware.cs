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
    void Fx(string id,Vector3 at=default){
        bool foot=id=="step"||id=="tile"||id=="road"||id=="carpet";
        float footLevel=id=="carpet"?.16f:id=="road"?.36f:.32f;
        if(foot)id=Footfall(id);
        var clip=sounds[id];
        var go=new GameObject(id);go.transform.position=at;
        var a=go.AddComponent<AudioSource>();a.spatialBlend=at==default?0:1;a.minDistance=1.7f;
        float gain=id=="breath"?.105f:foot?footLevel*(1-.53f*duck):id=="tick"?.22f:id=="ui"?.32f:.7f;
        if(foot||id=="gulp"||id=="wood"||id=="bite")a.pitch=Random.Range(.965f,1.035f);
        a.ignoreListenerPause=id=="ui";
        a.volume=cfg.fx*.01f*gain;
        a.clip=clip;a.Play();Destroy(go,clip.length/a.pitch+.1f);
    }
    void PlayRadioMemo()=>Tell(RadioMemo,4.6f);
    bool stowGrip,tracked=true,xrMenu,xrUse,xrSwing,xrClick,xrBag,xrPut,xrSkip,lastTrig,lastBag,lastMenu,lastAux,lastGrip,lastTurn,lastMove,lastFast;
    InputDevice primary,other;
    Vector3 origin,hand,off;
    Quaternion handRot,offRot;
    TextMesh xrLabel;
    Transform dot;
    IEnumerator InitXR(){
        var mgr=XRGeneralSettings.Instance.Manager;yield return mgr.InitializeLoader();
        if(!mgr.activeLoader){Debug.LogWarning("OpenXR unavailable");yield break;}
        mgr.StartSubsystems();
        for(int i=0;i<120&&!InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid;i++)yield return null;
        if(!InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid){mgr.StopSubsystems();mgr.DeinitializeLoader();yield break;}
        vr=true;
        xrLabel=Ink(null,"",0,0,0,.043f);dot=Ball(null,0,0,0,.009f,.009f,.009f,White);
        InitXRComfort();
    }
    void Recenter()=>AlignXR(true);
    bool Press(InputDevice d,InputFeatureUsage<bool> key)=>d.TryGetFeatureValue(key,out bool b)&&b;
    Vector2 Stick(InputDevice d){d.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 v);return v;}
    void ReadXR(){
        bool wasTracked=tracked;
        tracked=ReadHead(out var head,out var rot);
        if(!tracked){
            xrMenu=xrBag=xrClick=xrSkip=xrUse=xrPut=xrSwing=xrDuck=false;
            ResetXRMove();return;
        }
        if(!originReady)SetOrigin(head,true);
        if(!wasTracked){pin=true;fade=.38f;}
        SetHeadPose(head,rot);
        primary=InputDevices.GetDeviceAtXRNode(cfg.left?XRNode.LeftHand:XRNode.RightHand);
        other=InputDevices.GetDeviceAtXRNode(cfg.left?XRNode.RightHand:XRNode.LeftHand);
        primary.TryGetFeatureValue(CommonUsages.devicePosition,out rawHand);
        primary.TryGetFeatureValue(CommonUsages.deviceRotation,out rawHandRot);
        other.TryGetFeatureValue(CommonUsages.devicePosition,out rawOff);
        other.TryGetFeatureValue(CommonUsages.deviceRotation,out rawOffRot);
        UpdateXRHands();
        bool trigger=Press(primary,CommonUsages.triggerButton),aux=Press(other,CommonUsages.triggerButton),grip=Press(primary,CommonUsages.gripButton);
        bool menu=Press(primary,CommonUsages.menuButton)||Press(other,CommonUsages.menuButton),bag=Press(other,CommonUsages.secondaryButton)||(cfg.single&&Press(primary,CommonUsages.secondaryButton));
        xrMenu=menu&&!lastMenu;xrBag=bag&&!lastBag;xrClick=trigger&&!lastTrig;xrSkip=Press(primary,CommonUsages.secondaryButton);
        bool armed=r.held=="야구방망이";
        primary.TryGetFeatureValue(CommonUsages.deviceVelocity,out var velocity);bool fast=velocity.magnitude>1.65f;
        xrSwing=armed&&(cfg.button?xrClick:fast&&!lastFast);
        bool stickPress=Press(primary,CommonUsages.primary2DAxisClick);
        xrDuck=stickPress&&!lastDuck;lastDuck=stickPress;
        xrUse=(xrClick&&!xrSwing)||(grip&&!lastGrip)||!cfg.single&&aux&&!lastAux;
        xrPut=armed&&lastGrip&&!grip&&stowGrip;
        if(grip&&!lastGrip)stowGrip=armed&&!target;
        if(cfg.single){if(Press(primary,CommonUsages.primaryButton)&&!lastAux)two=!two;}
        else two=Press(other,CommonUsages.gripButton)&&Vector3.Distance(hand,off)<.26f;
        lastTrig=trigger;lastBag=bag;lastMenu=menu;lastAux=cfg.single?Press(primary,CommonUsages.primaryButton):aux;lastGrip=grip;lastFast=fast;
    }
    void MoveXR(float dt){
        var stick=Stick(primary);
        float turn=stick.x;
        var axis=Stick(other);
        if(cfg.single){
            bool rotate=Mathf.Abs(turn)>Mathf.Abs(stick.y);
            axis=rotate?Vector2.zero:new Vector2(0,stick.y);
            if(!rotate)turn=0;
        }
        DriveXR(dt,axis,turn,xrDuck);
        UpdateXRHands();
    }
    void HandXR(){
        handRig.SetPositionAndRotation(hand,handRot);offHand.SetPositionAndRotation(off,offRot);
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
        dot.gameObject.SetActive(!Menu&&Free);dot.position=ray.GetPoint(1.24f);
        xrLabel.text=target&&target.label!=""&&!Menu?target.label+"\n"+(cfg.left?"왼손":"오른손")+(r.held=="야구방망이"?" 그립":" 트리거"):"";
        if(target){xrLabel.transform.position=Vector3.MoveTowards(focus,eye.position,.24f);xrLabel.transform.rotation=eye.rotation;}
    }
}
