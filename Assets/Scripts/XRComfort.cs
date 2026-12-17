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
    Material comfortMat;
    Renderer comfortScreen;
    bool isolatedView;
    int savedMask;

    void InitXRComfort(){
        CreateComfortScreen();
        Application.onBeforeRender+=BeforeXRRender;
        Camera.onPreCull+=IsolateScreen;
        Camera.onPostRender+=RestoreScene;
    }
    void DisposeXRComfort(){
        Application.onBeforeRender-=BeforeXRRender;
        Camera.onPreCull-=IsolateScreen;
        Camera.onPostRender-=RestoreScene;
        if(comfortMat)Destroy(comfortMat);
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
        c.cullingMask=(1<<5)|(1<<ComfortLayer);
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
    static bool ReadHead(out Vector3 pos,out Quaternion rotation){
        var headset=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        pos=Vector3.zero;rotation=Quaternion.identity;
        return headset.isValid&&(!headset.TryGetFeatureValue(CommonUsages.isTracked,out bool ok)||ok)
            &&headset.TryGetFeatureValue(CommonUsages.devicePosition,out pos)
            &&headset.TryGetFeatureValue(CommonUsages.deviceRotation,out rotation);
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
    void BeforeXRRender(){
        if(tracked&&originReady&&ReadHead(out var pos,out var rotation))SetHeadPose(pos,rotation);
    }
    void UpdateXRHands(){
        hand=body.TransformPoint(rawHand-TrackingOffset);
        off=body.TransformPoint(rawOff-TrackingOffset);
        handRot=body.rotation*rawHandRot;offRot=body.rotation*rawOffRot;
        ray=new Ray(hand,handRot*Vector3.forward);
        if(Physics.Linecast(eye.position,hand,~(1<<2)))ray=new Ray(eye.position,eye.forward);
    }
    void ResetXRMove(){
        blinkStep=Vector3.zero;blinkTime=blinkYaw=edgeGoal=edgeShade=0;
        blinkDuck=blinkApplied=lastMove=lastTurn=false;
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
                if(blinkDuck){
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
            var direction=Quaternion.Euler(0,eye.eulerAngles.y,0)*V(input.x,0,input.y).normalized;
            bool snap=cfg.turn!=2&&Mathf.Abs(turn)>.69f&&!lastTurn;
            bool stepNow=cfg.teleport&&input.magnitude>.69f&&!lastMove;
            if(toggleDuck||snap||stepNow){
                blinkApplied=false;blinkTime=.0001f;
                blinkDuck=toggleDuck;
                blinkYaw=!toggleDuck&&snap?Mathf.Sign(turn)*(cfg.turn==0?30:45):0;
                blinkStep=!toggleDuck&&!snap?XRStep(direction):Vector3.zero;
                lastMove|=stepNow;lastTurn|=snap;
            }else{
                if(cfg.turn==2){
                    float amount=FilterStick(new Vector2(turn,0)).x;
                    if(amount!=0)TurnXR(amount*54*delta);
                    edgeGoal=Mathf.Abs(amount);
                }
                if(!cfg.teleport){
                    float amount=FilterStick(input).magnitude;
                    float speed=cfg.vrSpeed==0?.85f:cfg.vrSpeed==1?1.25f:1.7f;
                    if(body.position.y<-.01f&&body.position.y> -2.79f)speed=Mathf.Min(speed,.83f);
                    var start=body.position;
                    if(amount>0)Move(direction*(speed*(crouched?.58f:1)*amount*delta));
                    if((body.position-start).sqrMagnitude>.0000001f)edgeGoal=Mathf.Max(edgeGoal,amount);
                }
            }
        }
        float h=Mathf.Clamp(eye.localPosition.y+.09f,.79f,1.9f);
        if(Mathf.Abs(player.height-h)>.001f)SetHeight(h);
    }
    void UpdateXRVisibility(float dt){
        // Do not clamp the tracked head to the capsule. Obscure only a view
        // that has crossed solid geometry, and let the user lean back out.
        var centre=body.position+Vector3.up*eye.localPosition.y;
        headBlocked=Free&&!Menu&&Physics.Linecast(centre,eye.position,1,QueryTriggerInteraction.Ignore);
        float goal=Free&&!Menu&&tracked?edgeGoal:0;
        edgeShade=Mathf.MoveTowards(edgeShade,goal,dt*(goal>edgeShade?6:3.5f));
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
