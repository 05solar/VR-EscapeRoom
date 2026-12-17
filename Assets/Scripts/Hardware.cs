using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Collections;
using System.Collections.Generic;

public partial class Spring {
    AudioClip radioVoice;
    AudioSource voice,ambience;
    Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    void InitSound(){
        voice=gameObject.AddComponent<AudioSource>();voice.pitch=.87f;
        bathSpeech=gameObject.AddComponent<AudioSource>();
        bathShout=Resources.Load<AudioClip>("bathReaction");
        bathSigh=Resources.Load<AudioClip>("bathRelief");
        radioVoice=Resources.Load<AudioClip>("voice5");
        var rand=new System.Random(12);
        void Synth(string id,float hz,float duration,float noise){
            int n=(int)(24000*duration);float[] data=new float[n];
            float low=0;
            for(int i=0;i<n;i++){
                float t=i/24000f,k=t/duration,ang=t*hz*6.2831853f;
                low=Mathf.Lerp(low,(float)rand.NextDouble()*2-1,hz>500?.84f:.084f);
                float env=id=="air"?1:id=="wind"||id=="breath"?Mathf.Sin(k*Mathf.PI):Mathf.Exp(-6*k);
                data[i]=env*((1-noise)*(.54f*Mathf.Sin(ang)+.23f*Mathf.Sin(ang*2.43f)) + noise*low);
            }
            var clip=AudioClip.Create(id,n,1,24000,false);clip.SetData(data,0);sounds[id]=clip;
        }
        var gulp=AudioClip.Create("gulp",7200,1,24000,false);
        var bubbles=new float[7200];
        for(int i=0;i<bubbles.Length;i++){
            float t=i/24000f;
            for(int j=0;j<3;j++){
                float s=t-.073f*j;
                if(s<0)continue;
                bubbles[i]+=.54f*Mathf.Sin(6.283f*s*(165+72*j+950*s))*Mathf.Exp(-27*s)*Ease(0,.008f,s);
            }
        }
        gulp.SetData(bubbles,0);sounds["gulp"]=gulp;
        Synth("flush",77,2.32f,.96f);Synth("snap",1380,.095f,.51f);Synth("clack",510,.21f,.48f);
        Synth("tick",1320,.083f,.62f);Synth("bell",693,2,.025f);Synth("wind",180,.28f,1);Synth("wood",154,.31f,.47f);
        Synth("soft",64,.28f,.63f);Synth("metal",824,.57f,.22f);Synth("break",920,.47f,.97f);Synth("step",105,.18f,.61f);
        Synth("door",247,.26f,.58f);Synth("breath",220,.8f,.99f);Synth("tile",388,.14f,.46f);Synth("glass",1821,.64f,.41f);Synth("air",44,4,.8f);
        ambience=gameObject.AddComponent<AudioSource>();ambience.loop=true;ambience.clip=sounds["air"];ambience.volume=cfg.bgm*.00096f;ambience.Play();
    }
    void Fx(string id,Vector3 at=default){
        if(testing&&id=="wood")return;
        var go=new GameObject(id);go.transform.position=at;
        var a=go.AddComponent<AudioSource>();a.spatialBlend=at==default?0:1;a.minDistance=1.7f;
        a.pitch=Random.Range(.91f,1.09f);a.volume=cfg.fx*(id=="step"||id=="tick"?.0021f:.006f);
        a.clip=sounds[id];a.Play();Destroy(go,3);
    }
    void PlayRadioMemo(){
        voice.pitch=.87f;voice.spatialBlend=0;voice.volume=cfg.dialog*.01f;
        voice.clip=radioVoice;voice.Play();
        Tell(RadioMemo,radioVoice.length/voice.pitch);
    }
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
