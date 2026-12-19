using UnityEngine;

public partial class Spring {
    // The 89 cm model is centred 25.9 cm above the dominant grip.
    const float BatEnd=.704f;
    bool batSample,batWasTwo,buttonArc;
    Vector3 lastHandle,lastBatAxis,buttonDirection;
    float windLock;
    bool motionWind;
    Quaternion lastWrist=Quaternion.identity;
    void ResetBatMotion(){
        batSample=buttonArc=liveStroke=motionWind=windPlayed=false;
        sampleTime=windLock=0;sampleCount=nextSample=0;
        if(vr){pendingPower=0;pendingHit=null;swingAge=1;}
    }
    // OpenXR grip -Z runs from pinky to thumb (Unity +Z). The mesh instead
    // runs up local Y. Correct it once at the wrist, never on the aiming ray.
    static Quaternion BatFrame(Quaternion grip,int tilt)=>
        grip*Quaternion.Euler(90+Mathf.Clamp(tilt,-60,60),0,0);
    Quaternion GripRotation(float blend){
        if(r.held!="야구방망이")return handRot;
        var rotation=BatFrame(handRot,cfg.batTilt);
        if(SingleXR||blend<=0)return rotation;
        var line=hand-off;
        var up=rotation*Vector3.up;
        if(line.sqrMagnitude<.0036f||Vector3.Dot(line,up)<.025f)return rotation;
        var axis=Vector3.RotateTowards(up,line.normalized,Mathf.Deg2Rad*60,0);
        return Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(up,axis),blend)*rotation;
    }
    void PoseXRBat(){
        float blend=Ease(0,1,joinGrip);
        var rotation=Menu||!Free?handRot:batPose;
        var pos=hand;
        if(buttonArc&&swingAge<.51f&&r.held=="야구방망이"){
            // Keep the real wrist as the pivot. The barrel winds back, meets the
            // selected point at the impact frame, follows through and recovers.
            float t=swingAge;
            Vector3 dir=body.rotation*buttonDirection;
            var side=Vector3.Cross(Vector3.up,dir);
            if(side.sqrMagnitude<.001f)side=body.right;
            side=side.normalized*(usingLeft?-1:1);
            Vector3 back=(side*.85f+Vector3.up*.63f-dir*.16f).normalized;
            Vector3 follow=(dir*.46f-side*.82f-Vector3.up*.30f).normalized;
            var axis=Vector3.Slerp(rotation*Vector3.up,back,Ease(0,.082f,t));
            axis=Vector3.Slerp(axis,dir,Ease(.082f,.205f,t));
            axis=Vector3.Slerp(axis,follow,Ease(.205f,.313f,t));
            axis=Vector3.Slerp(axis,rotation*Vector3.up,Ease(.313f,.51f,t));
            rotation=Quaternion.FromToRotation(rotation*Vector3.up,axis)*rotation;
            pos+=dir*(.08f*Ease(.07f,.21f,t)*(1-Ease(.21f,.48f,t)));
        }
        handRig.SetPositionAndRotation(pos,rotation);
        offHand.SetPositionAndRotation(Vector3.Lerp(off,pos-rotation*Vector3.up*HandGap(),blend),
            Quaternion.Slerp(offRot,rotation,blend));
    }
    Prop StrikeOwner(Prop item){
        if(item is Leaf leaf)return leaf.owner;
        if(item is MealProp serving)return serving.compartment.owner;
        if(item&&(IsShelfBook(item)||item.id.StartsWith("memo")||item.id=="flush"||item.id=="tap"))
            return item.transform.parent.GetComponentInParent<Prop>();
        return item;
    }
    // Keep controller motion in tracking space. Stick travel, avatar turns and
    // the headset's position must not supply impact energy.
    struct BarrelSample {
        public Vector3 handle,axis;
        public float time;
        public Vector3 Tip=>handle+axis*BatEnd;
    }
    readonly BarrelSample[] stroke=new BarrelSample[24];
    int sampleCount,nextSample;
    float sampleTime;
    bool liveStroke,windPlayed,strokeHit;
    void StoreBarrel(BarrelSample sample){
        stroke[nextSample]=sample;
        nextSample=(nextSample+1)%stroke.Length;
        sampleCount=Mathf.Min(sampleCount+1,stroke.Length);
    }
    bool BatMotion(Vector3 handle,Vector3 axis,float dt,out Vector3 previous,out Vector3 previousAxis){
        previous=lastHandle;previousAxis=lastBatAxis;
        bool valid=batSample&&batWasTwo==two&&dt>0&&dt<.084f;
        batSample=true;batWasTwo=two;lastHandle=handle;lastBatAxis=axis;
        var step=handle-previous;
        var tipStep=step+(axis-previousAxis)*BatEnd;
        sampleTime+=dt;
        var current=new BarrelSample{handle=handle,axis=axis,time=sampleTime};
        if(!valid||step.sqrMagnitude>.09f||Vector3.Dot(previousAxis,axis)<.58f||tipStep.sqrMagnitude>.65f*.65f){
            sampleCount=0;liveStroke=windPlayed=strokeHit=false;
            StoreBarrel(current);
            return false;
        }
        // Find a coherent displacement over a short time window. A stalled or
        // repeated sample doesn't cancel an otherwise continuous stroke.
        var originSample=current;
        float travel=0,elapsed=0;
        for(int i=1;i<=sampleCount;i++){
            var older=stroke[(nextSample+stroke.Length-i)%stroke.Length];
            float age=current.time-older.time;
            if(age>.145f)break;
            float distance=Mathf.Max((current.Tip-older.Tip).magnitude,(handle-older.handle).magnitude);
            if(distance<.045f||distance<age*.60f)continue;
            if(distance>travel){travel=distance;elapsed=age;originSample=older;}
        }
        StoreBarrel(current);
        if(travel==0){liveStroke=windPlayed=strokeHit=false;return false;}
        if(Mathf.Max(step.sqrMagnitude,tipStep.sqrMagnitude)<.000001f)return false;
        if(!liveStroke){
            previous=originSample.handle;previousAxis=originSample.axis;
            liveStroke=true;
        }
        if(!windPlayed&&travel>=.093f&&travel>=elapsed*.77f){
            windPlayed=true;
            if(windLock<=0){
                motionWind=true;windLock=.31f;
                Fx("wind");
            }
        }
        return true;
    }
    // Use the same grip solution for drawing and collision. The virtual hand
    // sliding into place is not part of the user's real swing.
    Quaternion batPose=Quaternion.identity;
    void PrepareGrip(float dt){
        bool both=r.held=="야구방망이"&&(swingAge<.48f?strongSwing:two);
        joinGrip=Mathf.MoveTowards(joinGrip,both?1:0,dt*9);
        batPose=GripRotation(Ease(0,1,joinGrip));
    }
    Prop SweepBat(float dt,out Vector3 point){
        point=default;
        windLock=Mathf.Max(0,windLock-dt);
        if(windLock==0)motionWind=false;
        if(!controllersReady||xrPut||r.held!="야구방망이"){
            batSample=false;return null;
        }
        var axis=Quaternion.Inverse(body.rotation)*batPose*Vector3.up;
        // Use the actual controller motion for recognition while grip blending.
        bool joining=joinGrip>0&&joinGrip<1&&!SingleXR;
        if(joining&&(rawHand-lastHandle).sqrMagnitude<.000004f&&Quaternion.Angle(rawHandRot,lastWrist)<.32f){
            batSample=false;lastHandle=rawHand;lastWrist=rawHandRot;return null;
        }
        lastWrist=rawHandRot;
        if(!BatMotion(rawHand,axis,dt,out var prior,out var oldAxis))return null;
        // A real swing takes over visually even in the recovery of a button swing.
        if(motionWind&&buttonArc&&pendingPower==0)buttonArc=false;
        if(strokeHit||r.cool>0||xrSwing||xrUse||Physics.Linecast(eye.position,hand,1,QueryTriggerInteraction.Ignore))return null;
        // Split long rotation arcs: a straight chord misses the barrel's outer edge.
        int pieces=Mathf.Clamp(Mathf.CeilToInt(Vector3.Angle(oldAxis,axis)/12f),1,5);
        Vector3 start=body.TransformPoint(prior-TrackingOffset);
        Vector3 oldUp=body.rotation*oldAxis,newUp=body.rotation*axis;
        Vector3 a=start,upA=oldUp;
        for(int j=1;j<=pieces;j++){
            float f=(float)j/pieces;
            Vector3 b=Vector3.Lerp(start,hand,f),upB=Vector3.Slerp(oldUp,newUp,f);
            var result=BarrelContact(a,upA,b,upB,out point);
            if(result)return result;
            a=b;upA=upB;
        }
        return null;
    }
    Prop BarrelContact(Vector3 a,Vector3 upA,Vector3 b,Vector3 upB,out Vector3 point){
        point=default;
        float earliest=2;
        Prop best=null;
        for(int i=0;i<=8;i++){
            float distance=Mathf.Lerp(.14f,BatEnd,i/8f);
            Vector3 from=a+upA*distance;
            Vector3 travel=b+upB*distance-from;
            float len=travel.magnitude;
            if(len<.0001f||!Physics.SphereCast(from,.049f,travel/len,out var hit,len,~(1<<2),QueryTriggerInteraction.Ignore))continue;
            float time=hit.distance/len;
            if(time>=earliest)continue;
            var candidate=StrikeOwner(hit.collider.GetComponentInParent<Prop>());
            if(!candidate||candidate.hp<=0&&candidate.id!=CustomDrawer)continue;
            if(Physics.Linecast(Vector3.Lerp(a,b,time),hit.point,out var block,~(1<<2),QueryTriggerInteraction.Ignore)&&
               StrikeOwner(block.collider.GetComponentInParent<Prop>())!=candidate)continue;
            earliest=time;best=candidate;point=hit.point;
        }
        // A sweep cannot see a collider already overlapping its starting sphere.
        // Check along the shaft too, stopping at the first solid surface. Only
        // approaching and lateral strokes count, never pulling the bat out.
        if(!best&&Physics.SphereCast(b,.041f,upB,out var shaft,BatEnd,~(1<<2),QueryTriggerInteraction.Ignore)){
            var candidate=StrikeOwner(shaft.collider.GetComponentInParent<Prop>());
            Vector3 motion=b-a+(upB-upA)*shaft.distance;
            if(candidate&&(candidate.hp>0||candidate.id==CustomDrawer)&&shaft.distance>=.10f&&
               motion.sqrMagnitude>.000001f&&Vector3.Dot(motion.normalized,shaft.normal)<.20f){
                point=shaft.point;best=candidate;
            }
        }
        return best;
    }
}
