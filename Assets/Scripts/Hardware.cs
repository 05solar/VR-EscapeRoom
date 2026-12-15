using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Collections;
using System.Collections.Generic;

public partial class Spring {
    AudioClip[] voices=new AudioClip[6];
    AudioSource voice,ambience;
    Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    void InitSound(){
        voice=gameObject.AddComponent<AudioSource>();voice.pitch=.87f;
        bathSpeech=gameObject.AddComponent<AudioSource>();
        bathShout=Resources.Load<AudioClip>("bathReaction");
        bathSigh=Resources.Load<AudioClip>("bathRelief");
        for(int i=0;i<6;i++)voices[i]=Resources.Load<AudioClip>("voice"+i);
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
    void Speak(int i){
        voice.transform.position=i<=4&&screen?screen.position:eye.position;
        voice.minDistance=4;voice.spatialBlend=i<4?.69f:0;voice.volume=cfg.dialog*.01f;
        voice.clip=voices[i];voice.Play();
        if(cfg.caption||i==5)Tell(Lines[i],voice.clip.length/voice.pitch);
    }
    bool VoiceDone()=>!voice.isPlaying;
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
    }
    void Recenter(){
        InputDevices.GetDeviceAtXRNode(XRNode.Head).TryGetFeatureValue(CommonUsages.devicePosition,out origin);
        origin.y-=1.59f;pin=true;
    }
    bool Press(InputDevice d,InputFeatureUsage<bool> key)=>d.TryGetFeatureValue(key,out bool b)&&b;
    Vector2 Stick(InputDevice d){d.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 v);return v;}
    void ReadXR(){
        var h=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        tracked=h.isValid&&(!h.TryGetFeatureValue(CommonUsages.isTracked,out bool ok)||ok);
        primary=InputDevices.GetDeviceAtXRNode(cfg.left?XRNode.LeftHand:XRNode.RightHand);
        other=InputDevices.GetDeviceAtXRNode(cfg.left?XRNode.RightHand:XRNode.LeftHand);
        h.TryGetFeatureValue(CommonUsages.devicePosition,out var head);
        h.TryGetFeatureValue(CommonUsages.deviceRotation,out var rot);
        Vector3 baseOffset=V(0,1.59f,0);
        var delta=head-origin-baseOffset;var planar=Vector3.ClampMagnitude(V(delta.x,0,delta.z),.19f);
        eye.localPosition=planar+V(0,Mathf.Clamp(baseOffset.y+delta.y-.7f*Mathf.SmoothStep(0,1,duck),.63f,1.8f),0);eye.localRotation=rot;
        primary.TryGetFeatureValue(CommonUsages.devicePosition,out hand);
        primary.TryGetFeatureValue(CommonUsages.deviceRotation,out handRot);
        other.TryGetFeatureValue(CommonUsages.devicePosition,out off);
        other.TryGetFeatureValue(CommonUsages.deviceRotation,out offRot);
        hand=body.TransformPoint(hand-head+eye.localPosition);off=body.TransformPoint(off-head+eye.localPosition);
        handRot=body.rotation*handRot;offRot=body.rotation*offRot;
        ray=new Ray(hand,handRot*Vector3.forward);
        if(Physics.Linecast(eye.position,hand,~(1<<2)))ray=new Ray(eye.position,eye.forward);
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
        float turn=Stick(primary).x;bool turning=Mathf.Abs(turn)>.65f;
        if(cfg.turn==2)r.yaw+=turn*85*dt;
        else if(turning&&!lastTurn)r.yaw+=Mathf.Sign(turn)*(cfg.turn==0?30:45);
        lastTurn=turning;body.eulerAngles=V(0,r.yaw,0);
        var axis=Stick(other);if(cfg.single)axis=new Vector2(0,Stick(primary).y);
        Vector3 dir=Quaternion.Euler(0,eye.eulerAngles.y,0)*V(axis.x,0,axis.y);
        if(!cfg.teleport)Move(dir*dt*(1.93f-duck*.89f));
        else if(axis.magnitude>.68f&&!lastMove){for(int i=0;i<16;i++)Move(dir*.1f);fade=.27f;}
        lastMove=axis.magnitude>.68f;
    }
    void HandXR(){
        handRig.SetPositionAndRotation(hand,handRot);offHand.SetPositionAndRotation(off,offRot);
    }
    void VRPointer(){
        var t=canvas.transform;
        if(pin||!Menu&&!filmMode){t.SetPositionAndRotation(eye.position+eye.forward*1.6f,eye.rotation);pin=false;}
        var plane=new Plane(t.forward,t.position);pointer=Vector2.one*-50;
        if(plane.Raycast(ray,out float len)){
            Vector3 q=t.InverseTransformPoint(ray.GetPoint(len));pointer=new Vector2(800+q.x,450-q.y);
        }
        dot.gameObject.SetActive(!Menu&&Free);dot.position=ray.GetPoint(1.24f);
        xrLabel.text=target&&target.label!=""&&!Menu?target.label+"\n"+(cfg.left?"왼손":"오른손")+(r.held=="야구방망이"?" 그립":" 트리거"):"";
        if(target){xrLabel.transform.position=Vector3.MoveTowards(focus,eye.position,.24f);xrLabel.transform.rotation=eye.rotation;}
    }
}
