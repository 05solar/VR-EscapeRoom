using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.OpenXR;

public partial class Spring {
    // Grip and pointer are different OpenXR spaces on Touch controllers.
    sealed class XRPad {
        static readonly InputFeatureUsage<Vector3> aimPosition=new("PointerPosition");
        static readonly InputFeatureUsage<Quaternion> aimRotation=new("PointerRotation");
        static readonly InputFeatureUsage<bool> aimTracked=new("PointerIsTracked");
        readonly List<InputDevice> candidates=new();
        public InputDevice device;
        public bool live,aim,trigger,grip,fire,squeeze,face,back,menu,duck,skip;
        public Vector3 pos,pointerPos;
        public Quaternion rot,pointerRot;
        public Vector2 stick;
        public bool hasAxis;
        bool oldFace,oldBack,oldMenu,oldStick;
        bool Button(InputFeatureUsage<bool> usage)=>device.TryGetFeatureValue(usage,out bool value)&&value;
        bool Pressure(InputFeatureUsage<float> axis,InputFeatureUsage<bool> button,bool held){
            if(device.TryGetFeatureValue(axis,out float value)&&value>0)
                return value>=(held?.26f:.54f);
            return Button(button);
        }
        bool Sample(InputDevice d){
            if(!d.isValid||d.TryGetFeatureValue(CommonUsages.isTracked,out bool ok)&&!ok)return false;
            if(!d.TryGetFeatureValue(CommonUsages.devicePosition,out pos)||
               !d.TryGetFeatureValue(CommonUsages.deviceRotation,out rot)||!ValidXRPose(pos,rot))return false;
            device=d;
            return true;
        }
        public void Reset(){
            live=trigger=grip=skip=aim=fire=squeeze=face=back=menu=duck=false;
            stick=Vector2.zero;hasAxis=false;
        }
        public void Read(bool left){
            bool ready=live;
            var previous=device;
            var side=left?InputDeviceCharacteristics.Left:InputDeviceCharacteristics.Right;
            // Some runtimes expose both a tracked hand and a controller at one node.
            // A generic hand profile can remain valid after Touch wakes up.
            // Prefer the tracked thumbstick device when the runtime lists both.
            if(!Sample(device)){
                var atNode=InputDevices.GetDeviceAtXRNode(left?XRNode.LeftHand:XRNode.RightHand);
                if((atNode.characteristics&InputDeviceCharacteristics.Controller)==0||!Sample(atNode)){
                    InputDevices.GetDevicesWithCharacteristics(side|InputDeviceCharacteristics.Controller,candidates);
                    bool found=false;
                    foreach(var d in candidates)if(Sample(d)){found=true;break;}
                    if(!found){Reset();return;}
                }
            }
            if(!device.TryGetFeatureValue(CommonUsages.primary2DAxis,out _)&&Time.frameCount%12==0){
                InputDevices.GetDevicesWithCharacteristics(side|InputDeviceCharacteristics.Controller,candidates);
                foreach(var candidate in candidates)
                    if(candidate.TryGetFeatureValue(CommonUsages.primary2DAxis,out _)&&Sample(candidate))break;
                if(!Sample(device)){Reset();return;}
            }
            if(previous!=device)Reset();
            ready&=previous==device;
            live=true;
            aim=(!device.TryGetFeatureValue(aimTracked,out bool ok)||ok)&&
                device.TryGetFeatureValue(aimPosition,out pointerPos)&&
                device.TryGetFeatureValue(aimRotation,out pointerRot)&&ValidXRPose(pointerPos,pointerRot)&&
                (pointerPos-pos).sqrMagnitude<.0625f;
            hasAxis=device.TryGetFeatureValue(CommonUsages.primary2DAxis,out stick);
            bool t=Pressure(CommonUsages.trigger,CommonUsages.triggerButton,trigger);
            bool g=Pressure(CommonUsages.grip,CommonUsages.gripButton,grip);
            bool a=Button(CommonUsages.primaryButton),b=Button(CommonUsages.secondaryButton);
            bool m=Button(CommonUsages.menuButton),s=Button(CommonUsages.primary2DAxisClick);
            // Seed edges after reconnection so a held button cannot confirm a dialog.
            fire=ready&&t&&!trigger;squeeze=ready&&g&&!grip;
            face=ready&&a&&!oldFace;back=ready&&b&&!oldBack;
            menu=ready&&m&&!oldMenu;duck=ready&&s&&!oldStick;
            trigger=t;grip=g;oldFace=a;oldBack=b;oldMenu=m;oldStick=s;skip=b;
        }
        public void Pulse(float strength,float duration){
            if(live&&device.isValid&&device.TryGetHapticCapabilities(out var caps)&&caps.supportsImpulse)
                device.SendHapticImpulse(0,strength,duration);
        }
    }
    readonly XRPad leftPad=new(),rightPad=new();
    XRPad mainPad,secondPad;
    bool usingLeft,pointWithSecond,xrReverse,xrHeldClick,controllersReady;
    // Touch labels follow the currently tracked hand, including automatic fallback.
    string ActionKey=>usingLeft?"X":"A";
    string BackKey=>usingLeft?"Y":"B";
    string ToolKey=>usingLeft?"A":"X";
    string BagKey=>SingleXR?BackKey:usingLeft?"B":"Y";
    string PlayHand=>usingLeft?"왼손":"오른손";
    string SupportHand=>usingLeft?"오른손":"왼손";
    bool autoSingle;
    bool SingleXR=>cfg.single||vr&&autoSingle;
    float secondMissing;
    int lastXRStatus=-1;
    InputDevice priorMainDevice;
    float missingTime,headGap;
    void ReadXR(float dt){
        xrMenu=xrBag=xrClick=xrSkip=xrUse=xrPut=xrSwing=xrDuck=xrReverse=xrHeldClick=false;
        bool wasTracked=tracked;
        bool focused=OpenXRUtility.IsSessionFocused;
        if(active!=focused){
            active=focused;
            if(!focused)Save();
            Debug.Log("[VR] OpenXR focus "+focused);
        }
        bool gotHead=ReadHead(out var head,out var rot,out bool sampleMissing);
        // A single incomplete sample while still tracked is not a recenter.
        // Freeze input until a fresh pose arrives. Explicit loss still blacks out immediately.
        headGap=gotHead?0:headGap+dt;
        if(active&&wasTracked&&originReady&&sampleMissing&&headGap<=.025f){
            controllersReady=false;batSample=false;return;
        }
        tracked=gotHead&&active;
        if(tracked&&wasTracked&&originReady&&JumpedXR(head,rot))tracked=false;
        if(!tracked){
            leftPad.Reset();rightPad.Reset();controllersReady=false;lastXRStatus=-1;
            ResetXRMove();return;
        }
        if(!originReady){
            SetOrigin(head,true);SetHeadPose(head,rot);pin=true;
        }else if(!wasTracked){ResumeXR(head,rot);pin=true;}
        else SetHeadPose(head,rot);
        leftPad.Read(true);rightPad.Read(false);
        int status=(leftPad.live?1:0)|(rightPad.live?2:0);
        if(status!=lastXRStatus){
            Debug.Log($"[VR] Left {(leftPad.live?leftPad.device.name:"untracked")} aim={leftPad.aim}, Right {(rightPad.live?rightPad.device.name:"untracked")} aim={rightPad.aim}");
            // A momentary loss of the support hand must not stop a held walking stick.
            if(HoloActive||lastXRStatus<0||status==0||mainPad==null||!mainPad.live)ResetXRMove();
            else batSample=false;
            lastXRStatus=status;
            pointWithSecond=false;two=false;
        }
        var preferred=cfg.left?leftPad:rightPad;
        // Give the selected hand a short occlusion grace period before switching sides.
        missingTime=preferred.live?0:missingTime+dt;
        bool left=preferred.live||missingTime<.25f?cfg.left:!cfg.left;
        mainPad=left?leftPad:rightPad;secondPad=left?rightPad:leftPad;
        controllersReady=mainPad.live;
        secondMissing=secondPad.live?0:secondMissing+dt;
        // Do not turn a strafe into a rotation while the stick is held.
        if(!controllersReady||mainPad.stick.sqrMagnitude<.04f||usingLeft!=left)
            autoSingle=!secondPad.live&&(autoSingle||secondMissing>=.25f||usingLeft!=left);
        if(!controllersReady){
            ray=new Ray(eye.position,eye.forward);target=null;lastGrip=false;return;
        }
        if(priorMainDevice!=mainPad.device){
            priorMainDevice=mainPad.device;ResetXRMove();
        }
        if(usingLeft!=left){
            usingLeft=left;pointWithSecond=two=false;ResetXRMove();
            if(handRig)Hands();
        }
        rawHand=mainPad.pos;rawHandRot=mainPad.rot;
        rawOff=secondPad.live?secondPad.pos:head+rot*V(left?.26f:-.26f,-.58f,.22f);
        rawOffRot=secondPad.live?secondPad.rot:rot;
        if(!secondPad.live||SingleXR||mainPad.face||mainPad.fire||mainPad.squeeze||!Menu&&!secondPad.trigger)pointWithSecond=false;
        else if(secondPad.fire||Menu&&secondPad.squeeze)pointWithSecond=true;
        UpdateXRHands();
        if(HoloActive){
            if(mainPad.back||mainPad.menu||secondPad.menu)ResetXRMove();
            return;
        }
        bool aux=!SingleXR&&secondPad.fire;
        bool movie=!Free&&!Menu||panel=="screening"||panel=="meal"||panel=="bathFilm";
        xrSkip=movie&&mainPad.skip;
        xrBag=!movie&&r.phase=="play"&&(SingleXR?mainPad.back&&!mainPad.grip:secondPad.back)&&(panel==""||panel=="bag"||ShowPickupNotice);
        xrMenu=mainPad.menu||secondPad.menu||!movie&&mainPad.back&&!xrBag;
        xrClick=Menu&&(mainPad.face||mainPad.fire||aux);
        xrHeldClick=Menu&&(mainPad.face||(pointWithSecond?secondPad.trigger:mainPad.trigger));
        xrReverse=Menu&&(mainPad.squeeze||!SingleXR&&(secondPad.squeeze||secondPad.face));
        lastGrip=mainPad.grip;
        if(!Free||Menu||xrBag||xrMenu)return;
        bool armed=r.held=="야구방망이";
        xrDuck=mainPad.duck;
        xrSwing=armed&&cfg.button&&mainPad.fire;
        bool changeGrip=SingleXR&&armed&&mainPad.grip&&mainPad.face;
        xrUse=(mainPad.face&&!changeGrip)||(mainPad.squeeze&&(!SingleXR||!armed))||
              aux||(mainPad.fire&&!xrSwing);
        xrPut=!SingleXR&&secondPad.face&&!xrUse&&!xrSwing;
        if(!armed)two=false;
        else if(SingleXR){if(changeGrip)two=!two;}
        else two=secondPad.grip&&(hand-off).sqrMagnitude<(two?.46f*.46f:.32f*.32f);
    }
    void UpdateXRHands(){
        hand=body.TransformPoint(rawHand-TrackingOffset);
        off=body.TransformPoint(rawOff-TrackingOffset);
        handRot=body.rotation*rawHandRot;offRot=body.rotation*rawOffRot;
        var pad=pointWithSecond?secondPad:mainPad;
        Vector3 start=body.TransformPoint((pad.aim?pad.pointerPos:pad.pos)-TrackingOffset);
        Vector3 forward=body.rotation*(pad.aim?pad.pointerRot:pad.rot)*Vector3.forward;
        ray=new Ray(start,forward);
        if(!Menu&&Physics.Linecast(eye.position,start,1,QueryTriggerInteraction.Ignore))
            ray=new Ray(eye.position,forward);
    }
}
