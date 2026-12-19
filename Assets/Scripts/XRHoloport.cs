using UnityEngine;

public partial class Spring {
    // Only this capsule moves during preview. Player, HMD, hands, save position
    // and room triggers stay at the departure point until the blink commits.
    CharacterController scout;
    Actor scoutAvatar;
    LineRenderer landingRing;
    int scoutHero=-2;
    bool scouting,landing;
    float scoutStep,releaseTime;
    Quaternion scoutHeading;
    const float PreviewRange=4.5f;
    bool HoloActive=>scouting||landing;

    void PrepareHoloport(){
        if(!scout){
            var t=Node(world,Vector3.zero);
            t.name="VR movement preview";
            t.gameObject.layer=2;
            t.gameObject.SetActive(false);
            scout=t.gameObject.AddComponent<CharacterController>();
            scout.radius=player.radius;scout.skinWidth=player.skinWidth;
            scout.minMoveDistance=0;scout.stepOffset=player.stepOffset;
            scout.slopeLimit=player.slopeLimit;
            scout.excludeLayers=1<<2;
            if(aimMaterial){
                landingRing=t.gameObject.AddComponent<LineRenderer>();
                landingRing.sharedMaterial=aimMaterial;
                landingRing.useWorldSpace=false;
                landingRing.loop=true;landingRing.positionCount=48;
                landingRing.widthMultiplier=.014f;
                landingRing.startColor=landingRing.endColor=new Color(.64f,.89f,1,.93f);
                for(int i=0;i<48;i++){
                    float arc=i*Mathf.PI/24;
                    landingRing.SetPosition(i,V(.235f*Mathf.Cos(arc),.032f,.235f*Mathf.Sin(arc)));
                }
            }
        }
        if(scoutAvatar&&scoutHero==r.hero)return;
        if(scoutAvatar){scoutAvatar.gameObject.SetActive(false);Destroy(scoutAvatar.gameObject);}
        scoutHero=r.hero;
        scoutAvatar=Figure(scout.transform,Vector3.zero,r.hero<0?2:r.hero).GetComponent<Actor>();
        foreach(var part in scoutAvatar.GetComponentsInChildren<Renderer>(true)){
            part.gameObject.layer=2;
            if(scoutHero<0)part.sharedMaterial=Silhouette;
        }
    }
    void ClearHoloport(){
        if(scout)scout.gameObject.SetActive(false);
        scouting=landing=false;
        releaseTime=scoutStep=0;
    }
    void BeginPreview(Quaternion heading){
        PrepareHoloport();
        scout.transform.SetPositionAndRotation(body.position,Quaternion.identity);
        scout.height=player.height;scout.center=player.center;
        scoutAvatar.gameObject.SetActive(false);
        scout.gameObject.SetActive(true);
        Physics.IgnoreCollision(scout,player,true);
        scoutHeading=heading;
        scouting=true;target=null;batSample=false;
        releaseTime=scoutStep=0;
    }
    void PreviewStep(Vector2 input,float dt){
        if(input.sqrMagnitude<.21f*.21f){
            // A single missing axis sample must not teleport the player.
            releaseTime+=dt;
            if(releaseTime<.055f)return;
            if((scout.transform.position-body.position).sqrMagnitude<.075f*.075f){
                ClearHoloport();return;
            }
            scouting=false;landing=true;
            blinkDuck=blinkApplied=false;blinkYaw=0;blinkTime=.0001f;
            return;
        }
        releaseTime=0;
        var v=FilterStick(input);
        var direction=scoutHeading*V(v.x,0,v.y);
        var from=scout.transform.position;
        var offset=Vector3.ProjectOnPlane(from-body.position,Vector3.up);
        var step=direction*(cfg.WalkRate*dt*(crouched?.58f:1));
        step=Vector3.ClampMagnitude(offset+step,PreviewRange)-offset;
        if(step.sqrMagnitude>.00000001f)AdvanceCapsule(scout,step);
        var delta=scout.transform.position-from;
        float distance=delta.magnitude;
        float flatDistance=Vector3.ProjectOnPlane(scout.transform.position-eye.position,Vector3.up).magnitude;
        // Do not spawn a life-sized face directly in front of the lenses.
        bool visible=flatDistance>.72f;
        if(scoutAvatar.gameObject.activeSelf!=visible)scoutAvatar.gameObject.SetActive(visible);
        scoutStep+=distance/StepLength;
        if(!visible)return;
        var avatar=scoutAvatar;
        if(direction.sqrMagnitude>.0001f)avatar.transform.rotation=Quaternion.LookRotation(direction);
        BasePose(avatar,elapsed);
        WalkCycle(avatar,scoutStep,StepLength,Mathf.Clamp01(distance/Mathf.Max(.0001f,dt*.55f)),Vector2.up);
        float low=Mathf.Clamp01((1.59f-eye.localPosition.y)/.7f);
        avatar.bone[0].localPosition-=Vector3.up*(low*.60f);
        avatar.bone[1].localRotation*=Quaternion.Euler(low*25,0,0);
        for(int k=0;k<2;k++){
            avatar.bone[11+3*k].localRotation*=Quaternion.Euler(-low*62,0,0);
            avatar.bone[12+3*k].localRotation*=Quaternion.Euler(low*105,0,0);
        }
        if(avatar.easy)avatar.easy.Drape(avatar);
    }
    void LandPreview(){
        Vector3 dest=scout.transform.position;
        ClearHoloport();
        // Recheck headroom on release: a moving door or standing up during
        // preview may have changed clearance since the proxy walked there.
        float radius=player.radius-player.skinWidth-.003f;
        float top=Mathf.Max(radius+.025f,player.height-radius);
        if(Physics.CheckCapsule(dest+Vector3.up*(radius+.025f),dest+Vector3.up*top,
            radius,~(1<<2),QueryTriggerInteraction.Ignore))return;
        player.enabled=false;
        body.position=dest;
        player.enabled=true;
        // Rebase horizontal room-scale offset only while fully black. Do not
        // change head height, tracked orientation or the room's heading.
        var lean=Vector3.ProjectOnPlane(eye.localPosition,Vector3.up);
        origin+=lean;eye.localPosition-=lean;
        r.pos=dest;
        batSample=false;
    }
}
