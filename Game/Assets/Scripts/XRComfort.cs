using UnityEngine;
using UnityEngine.XR;

public partial class Spring {
    const int ComfortLayer=24;
    const float BlinkClose=.075f, BlinkOpen=.14f;
    Vector3 rawHand,rawOff;
    Quaternion rawHandRot,rawOffRot;
    bool originReady,headBlocked,waitNeutral,blinkApplied,blinkDuck;
    float blinkTime,blinkYaw,edgeShade,edgeGoal;
    Vector3 blinkStep;
    Vector2 walkInput;
    Quaternion walkHeading;
    float turnInput;
    Material comfortMat;
    Renderer comfortScreen;
    bool isolatedView;
    int savedMask;

    XRDisplaySubsystem xrDisplay;
    float viewport=1f,busyTime,spareTime,scaleCooldown;
    // Compare GPU seconds against the actual display interval. Short spikes
    // must not cause visible changes of resolution on every turn of the head.
    float NextViewport(float dt,float load){
        dt=Mathf.Min(.04f,dt);
        if(scaleCooldown>0){scaleCooldown-=dt;return viewport;}
        busyTime=load>.90f?busyTime+dt:0;
        spareTime=load<.68f?spareTime+dt:0;
        if(busyTime>=.18f||spareTime>=2.5f){
            viewport=Mathf.Clamp(viewport+(busyTime>=.18f?-.05f:.025f),.8f,1);
            busyTime=spareTime=0;scaleCooldown=.6f;
        }
        return viewport;
    }
    // Report frame pacing during actual head movement separately from tracking
    // or transport latency. Avoid per-frame allocations and disk writes.
    float sampleSeconds,peakFrame,peakGPU;
    int pacingFrames,overBudget,turnFrames,slowTurns;
    Quaternion previousLook;
    void RecordPacing(float dt,float hz,float gpu){
        if(testing)return;
        if(pacingFrames>0){
            bool slow=dt*hz>1.45f;
            if(slow)overBudget++;
            if(Quaternion.Angle(eye.localRotation,previousLook)>35*dt){
                turnFrames++;
                if(slow)slowTurns++;
            }
            peakFrame=Mathf.Max(peakFrame,dt);
            peakGPU=Mathf.Max(peakGPU,gpu);
            sampleSeconds+=dt;
        }
        previousLook=eye.localRotation;
        pacingFrames++;
        if(sampleSeconds<15)return;
        var gpuText=peakGPU>0?(1000*peakGPU).ToString("F1")+"ms":"unavailable";
        Debug.Log($"[VR] {hz:F0}Hz slow frames {overBudget}/{pacingFrames-1}, during turns {slowTurns}/{turnFrames}, max interval {peakFrame*1000:F1}ms, max GPU {gpuText}, viewport {viewport:F2}");
        sampleSeconds=peakFrame=peakGPU=0;
        pacingFrames=overBudget=turnFrames=slowTurns=0;
    }
    void BalanceViewport(float dt){
        if(xrDisplay==null||!xrDisplay.running||!active||!tracked||!Free||Menu)return;
        if(!xrDisplay.TryGetDisplayRefreshRate(out var hz)||!(hz>=50&&hz<=240))return;
        if(!xrDisplay.TryGetAppGPUTimeLastFrame(out var seconds)||!(seconds>0&&seconds<1))seconds=0;
        RecordPacing(dt,hz,seconds);
        if(seconds==0)return;
        float before=viewport;
        if(NextViewport(dt,seconds*hz)!=before)xrDisplay.scaleOfAllViewports=viewport;
    }
    void InitXRComfort(){
        // Let OpenXR pace the game. Keep GPU headroom for the compositor
        // and Link encoder at the headset's higher stereo resolution.
        Application.targetFrameRate=-1;
        player.minMoveDistance=0;
        QualitySettings.antiAliasing=Mathf.Min(QualitySettings.antiAliasing,2);
        XRSettings.eyeTextureResolutionScale=cfg.quality==0?.8f:cfg.quality==1?.9f:1f;
        var displays=new System.Collections.Generic.List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        xrDisplay=displays.Find(d=>d.running);
        CreateComfortScreen();
        Application.onBeforeRender+=BeforeXRRender;
        Camera.onPreCull+=IsolateScreen;
        Camera.onPostRender+=RestoreScene;
    }
    void DisposeXRComfort(){
        if(xrDisplay!=null&&xrDisplay.running&&viewport!=1)xrDisplay.scaleOfAllViewports=1;
        Application.onBeforeRender-=BeforeXRRender;
        Camera.onPreCull-=IsolateScreen;
        Camera.onPostRender-=RestoreScene;
        if(comfortMat)Destroy(comfortMat);
        if(aimMaterial)Destroy(aimMaterial);
        if(aimLine)Destroy(aimLine.gameObject);
    }
    void CreateComfortScreen(){
        var surface=Shape(eye,Vector3.forward*.15f,Vector3.one*2,Black,PrimitiveType.Quad,false);
        surface.name="VR comfort";surface.gameObject.layer=ComfortLayer;
        comfortScreen=surface.GetComponent<Renderer>();
        comfortScreen.enabled=false;
        comfortMat=new Material(Resources.Load<Shader>("XRComfort"));
        comfortScreen.sharedMaterial=comfortMat;
    }
    // A world-space cinema screen stays still as the viewer turns. Keep scenery
    // and the player's hands out of both the screen and the surrounding area.
    bool ScreenOnly=>filmMode||panel!=""||r.phase=="result";
    void IsolateScreen(Camera c){
        if(c!=cam||isolatedView||!ScreenOnly)return;
        savedMask=c.cullingMask;isolatedView=true;
        c.cullingMask=(1<<5)|(1<<ComfortLayer)|(DirectBoard?1<<DetailLayer:0);
    }
    void RestoreScene(Camera c){
        if(c!=cam||!isolatedView)return;
        c.cullingMask=savedMask;isolatedView=false;
    }
    static Quaternion LevelPanel(Vector3 forward){
        var flat=Vector3.ProjectOnPlane(forward,Vector3.up);
        if(flat.sqrMagnitude<.00001f)flat=Vector3.forward;
        return Quaternion.LookRotation(flat)*Quaternion.Euler(Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(forward.y,-1,1))*Mathf.Rad2Deg,-12,18),0,0);
    }
    static bool ValidXRPose(Vector3 pos,Quaternion rot){
        float norm=Quaternion.Dot(rot,rot);
        return norm>.95f&&norm<1.05f&&pos.sqrMagnitude<10000f;
    }
    static bool ReadHead(out Vector3 pos,out Quaternion rotation)=>ReadHead(out pos,out rotation,out _);
    static bool ReadHead(out Vector3 pos,out Quaternion rotation,out bool sampleMissing){
        sampleMissing=false;
        var h=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        pos=Vector3.zero;rotation=Quaternion.identity;
        if(!h.isValid||h.TryGetFeatureValue(CommonUsages.isTracked,out bool ok)&&!ok)return false;
        // Take a complete centre-eye sample. Do not splice position from
        // one tracking space together with orientation from another.
        if(h.TryGetFeatureValue(CommonUsages.centerEyePosition,out pos)&&
           h.TryGetFeatureValue(CommonUsages.centerEyeRotation,out rotation))
            return ValidXRPose(pos,rotation);
        if(h.TryGetFeatureValue(CommonUsages.devicePosition,out pos)&&
           h.TryGetFeatureValue(CommonUsages.deviceRotation,out rotation))return ValidXRPose(pos,rotation);
        sampleMissing=true;
        return false;
    }
    bool JumpedXR(Vector3 pos,Quaternion rotation){
        return (pos-TrackingOffset-eye.localPosition).sqrMagnitude>.35f*.35f||
               Quaternion.Angle(eye.localRotation,rotation)>65f;
    }
    void ResumeXR(Vector3 pos,Quaternion rotation){
        // A re-established session can report a new tracking-space origin.
        // Retain the player's in-room position while the blackout is up.
        if((pos-TrackingOffset-eye.localPosition).sqrMagnitude>.35f*.35f)
            origin=pos-eye.localPosition-Vector3.up*(.7f*duck);
        SetHeadPose(pos,rotation);
        ResetXRMove();fade=.38f;
    }
    void AlignXR(bool height){
        pin=true;ResetXRMove();
        if(!ReadHead(out var pos,out var rotation))return;
        SetOrigin(pos,height||!originReady);
        SetHeadPose(pos,rotation);
    }
    void SetOrigin(Vector3 pos,bool height){
        origin=V(pos.x,height?pos.y-1.59f:origin.y,pos.z);
        originReady=true;
    }
    Vector3 TrackingOffset=>origin+Vector3.up*(.7f*duck);
    void SetHeadPose(Vector3 pos,Quaternion rotation){
        eye.SetLocalPositionAndRotation(pos-TrackingOffset,rotation);
    }
    // Run after the XR input refresh, with no filtering delay on real head movement.
    [BeforeRenderOrder(10000)]
    void BeforeXRRender(){
        if(!tracked||!originReady||!ReadHead(out var pos,out var rotation)||JumpedXR(pos,rotation))return;
        SetHeadPose(pos,rotation);
        // Only the live HUD follows the last pose. Menus and films stay in the room.
        if(canvas&&!pin&&!Menu&&!filmMode)canvas.transform.SetPositionAndRotation(eye.position+eye.forward*1.6f,eye.rotation);
    }
    void ResetXRMove(){
        ResetBatMotion();ClearHoloport();
        blinkStep=Vector3.zero;blinkTime=blinkYaw=edgeGoal=edgeShade=0;
        blinkDuck=blinkApplied=lastMove=lastTurn=false;
        walkInput=Vector2.zero;turnInput=0;
        waitNeutral=true;
    }
    void TurnXR(float degrees){
        // Preserve the actual head pivot even when the user is leaning to one side.
        var prior=eye.localPosition;
        r.yaw=Mathf.DeltaAngle(0,r.yaw+degrees);
        body.rotation=Quaternion.Euler(0,r.yaw,0);
        var next=Quaternion.Euler(0,-degrees,0)*prior;
        origin+=prior-next;
        eye.localPosition=next;
    }
    static Vector2 FilterStick(Vector2 input){
        float length=input.magnitude;
        if(length<=.21f)return Vector2.zero;
        return input.normalized*Mathf.InverseLerp(.21f,1,length);
    }
    Vector3 XRStep(Vector3 direction){
        Vector3 p=body.position;
        float stepLength=crouched?.67f:1.18f;
        if(r.phase=="play"&&p.y<.1f&&p.z>8.2f&&p.z<11.9f&&Mathf.Abs(direction.x)>.84f){
            bool upper=p.z<Divider;
            float start=upper?Top:Foot;
            // Stop at the flat landing instead of leaving the view halfway up a flight.
            if(direction.x>0&&p.x<Landing&&p.x+stepLength*direction.x>=start)
                return Vector3.right*(15.26f-p.x);
            if(direction.x<0&&p.x>start&&p.x<15.98f)
                return Vector3.right*((upper?12.81f:12.21f)-p.x);
        }
        return direction*stepLength;
    }
    bool StairTransfer(Vector3 step,out Vector3 offset){
        offset=Vector3.zero;
        var p=body.position;
        if(!cfg.vrComfort||r.phase!="play"||p.y>.05f||p.z<8.65f||p.z>11.75f||
           Mathf.Abs(step.x)<.0001f||Mathf.Abs(step.x)<Mathf.Abs(step.z))return false;
        bool upper=p.z<Divider;
        float edge=upper?Top:Foot;
        // Only start a flight on crossing its actual edge. The same collision
        // checks used for walking still run during the fully obscured frame.
        if(step.x>0&&p.x<Landing&&p.x+step.x>=edge)
            offset=Vector3.right*(15.26f-p.x);
        else if(step.x<0&&p.x>edge&&p.x+step.x<=Landing)
            offset=Vector3.right*((upper?12.81f:12.21f)-p.x);
        return offset!=Vector3.zero;
    }
    float BlinkAlpha=>blinkTime<=0?0:blinkApplied?1-Ease(BlinkClose,BlinkClose+BlinkOpen,blinkTime):Ease(0,BlinkClose,blinkTime);
    void DriveXR(float dt,Vector2 input,float turn,bool toggleDuck){
        edgeGoal=0;
        float delta=Mathf.Min(dt,.05f);
        if(waitNeutral){
            if(input.magnitude>.24f||Mathf.Abs(turn)>.24f)return;
            waitNeutral=false;
        }
        if(input.magnitude<.31f)lastMove=false;
        if(Mathf.Abs(turn)<.31f)lastTurn=false;
        if(blinkTime>0){
            blinkTime+=delta;
            if(!blinkApplied&&blinkTime>=BlinkClose){
                // Commit the whole displacement during a fully black frame.
                blinkApplied=true;blinkTime=BlinkClose;
                if(landing)LandPreview();
                else if(blinkDuck){
                    // Preserve the user's measured height and any physical crouch.
                    if(!crouched||!StandBlocked()){
                        crouched=!crouched;
                        duck=crouched?1:0;
                        eye.localPosition+=Vector3.up*(crouched?-.7f:.7f);
                    }
                }else if(blinkYaw!=0)TurnXR(blinkYaw);
                else{
                    int n=Mathf.Max(1,Mathf.CeilToInt(blinkStep.magnitude/.1f));
                    for(int i=0;i<n;i++)Move(blinkStep/n);
                }
            }else if(blinkTime>=BlinkClose+BlinkOpen)blinkTime=0;
        }else{
            var flat=Vector3.ProjectOnPlane(eye.forward,Vector3.up);
            if(flat.sqrMagnitude<.04f)flat=body.forward;
            var direction=Quaternion.LookRotation(flat)*V(input.x,0,input.y).normalized;
            bool snap=cfg.SnapAngle>0&&Mathf.Abs(turn)>.69f&&!lastTurn;
            bool stepNow=cfg.teleport&&input.magnitude>.69f&&!lastMove;
            bool launch=cfg.PreviewMove&&input.sqrMagnitude>.32f*.32f&&
                !headBlocked&&!toggleDuck&&!snap&&!xrMenu&&!xrBag;
            if(scouting||launch){
                if(!scouting)BeginPreview(Quaternion.LookRotation(flat));
                PreviewStep(input,delta);
                walkInput=Vector2.zero;turnInput=0;
                lastTurn|=Mathf.Abs(turn)>.31f;
            }else if(toggleDuck||snap||stepNow){
                walkInput=Vector2.zero;turnInput=0;
                blinkApplied=false;blinkTime=.0001f;
                blinkDuck=toggleDuck;
                blinkYaw=!toggleDuck&&snap?Mathf.Sign(turn)*cfg.SnapAngle:0;
                blinkStep=!toggleDuck&&!snap?XRStep(direction):Vector3.zero;
                lastMove|=stepNow;lastTurn|=snap;
            }else{
                if(cfg.SnapAngle==0&&cfg.turn!=6){
                    float goal=FilterStick(new Vector2(turn,0)).x;
                    turnInput=goal==0?0:Mathf.MoveTowards(turnInput,goal,delta/.075f);
                    if(turnInput!=0)TurnXR(turnInput*cfg.TurnRate*delta);
                    edgeGoal=Mathf.Abs(turnInput);
                }
                if(!cfg.teleport&&!cfg.PreviewMove){
                    // Ramp the stick, never the tracked head. Centre stops
                    // immediately, even when a menu interrupts locomotion.
                    var goal=FilterStick(input);
                    // Lock only the walking bearing for this stick stroke. Looking
                    // sideways must never drag the player into a wall.
                    if(walkInput==Vector2.zero||!cfg.vrComfort)
                        walkHeading=Quaternion.Inverse(body.rotation)*Quaternion.LookRotation(flat);
                    if(cfg.vrComfort){
                        goal.x*=.68f;
                        if(goal.y<0)goal.y*=.72f;
                    }
                    walkInput=goal==Vector2.zero?Vector2.zero:Vector2.MoveTowards(walkInput,goal,delta/.07f);
                    float amount=walkInput.magnitude;
                    direction=body.rotation*walkHeading*V(walkInput.x,0,walkInput.y);
                    float speed=cfg.WalkRate;
                    if(body.position.y<-.01f&&body.position.y> -2.79f)speed=Mathf.Min(speed,.83f);
                    var start=body.position;
                    var step=direction*(speed*(crouched?.58f:1)*delta);
                    if(amount>0&&StairTransfer(step,out var offset)){
                        blinkApplied=blinkDuck=false;blinkTime=.0001f;blinkYaw=0;
                        blinkStep=offset;walkInput=Vector2.zero;turnInput=0;
                    }else if(amount>0)Move(step);
                    if((body.position-start).sqrMagnitude>.0000001f)edgeGoal=Mathf.Max(edgeGoal,amount);
                }
            }
        }
        float h=Mathf.Clamp(eye.localPosition.y+.09f,.79f,1.9f);
        if(Mathf.Abs(player.height-h)>.001f)SetHeight(h);
    }
    void UpdateXRVisibility(float dt){
        BalanceViewport(dt);
        // Do not clamp the tracked head to the capsule. Obscure only a view
        // that has crossed solid geometry, and let the user lean back out.
        var centre=body.position+Vector3.up*eye.localPosition.y;
        headBlocked=Free&&!Menu&&Physics.Linecast(centre,eye.position,1,QueryTriggerInteraction.Ignore);
        float goal=Free&&!Menu&&tracked&&!HoloActive&&blinkTime==0?edgeGoal:0;
        if(HoloActive||blinkTime>0)edgeShade=0;
        if(cfg.vrComfort&&goal>0)goal=Mathf.Sqrt(goal);
        edgeShade=Mathf.MoveTowards(edgeShade,goal,dt*(goal>edgeShade?8:2.6f));
        float blackout=!active||!tracked||headBlocked?1:Mathf.Max(BlinkAlpha,Mathf.Clamp01(fade*2.8f));
        SetXRMask(blackout,cfg.vrShade==0?0:edgeShade*(cfg.vrShade==1?.60f:1f));
    }
    void SetXRMask(float blackout,float shade){
        comfortScreen.enabled=blackout>0||shade>0;
        if(!comfortScreen.enabled)return;
        comfortMat.SetFloat("_Blackout",blackout);
        comfortMat.SetFloat("_Shade",shade);
    }
}
