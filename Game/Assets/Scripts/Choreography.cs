using UnityEngine;
public partial class Spring {
    const float AmbushLead=1.72f;
    Transform filmProp;
    bool filmCue,bodyCue,swingCue;
    int rushSteps;
    float entryX;
    readonly Quaternion[] walkingPose=new Quaternion[17];
    static Vector3 StreetPoint(float x,float y,float z)=>V(x,y,z+AmbushOffset);
    // Rotate the joint toward the road without stretching the limb.
    static void RestAt(Transform joint,Transform tip,float height,float weight){
        var delta=tip.position-joint.position;
        float dy=Mathf.Clamp(height-joint.position.y,-delta.magnitude,delta.magnitude);
        var flat=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;
        var target=flat*Mathf.Sqrt(Mathf.Max(0,delta.sqrMagnitude-dy*dy))+Vector3.up*dy;
        joint.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(delta,target),weight)*joint.rotation;
    }
    void BeginAmbush(){
        filmCue=bodyCue=swingCue=false; rushSteps=0;
        entryX=Mathf.Clamp(r.pos.x,-1.28f,1.28f);
        filmProp=Node(world,Vector3.zero);Bat(filmProp);
    }
    void Abduction(float time){
        float t=Mathf.Max(0,time-AmbushLead);
        float arrive=Ease(.16f,1.45f,time),recoil=Ease(.01f,.28f,t);
        float lower=Ease(.14f,1.26f,t),follow=Ease(2.53f,6.55f,t);
        var close=Vector3.Lerp(StreetPoint(-2.46f,1.36f,.43f),StreetPoint(-.87f,1.37f,.22f),arrive);
        var wide=Vector3.Lerp(close,StreetPoint(-3.18f,1.06f,3.42f),lower);
        var aim=Vector3.Lerp(StreetPoint(.99f+entryX*.38f,1.23f,2.5f),StreetPoint(.48f,1.23f,3.65f),arrive);
        aim=Vector3.Lerp(aim,StreetPoint(-.1f,.69f,4.67f),lower);
        Frame(Vector3.Lerp(wide,forestVan.position+V(-3.33f,1.72f,-4.72f),follow),
            Vector3.Lerp(aim,forestVan.position+V(.61f,1.05f,-.42f),follow),54-7*arrive+12*lower-8*follow);
        if(rushSteps<6&&time>.37f+.206f*rushSteps){
            Fx("road",StreetPoint(3.62f-.55f*rushSteps,0,2.7f));rushSteps++;
        }
        if(!swingCue&&time>=AmbushLead-.29f){swingCue=true;Fx("wind");}
        if(!filmCue&&time>=AmbushLead-.018f){
            filmCue=true;Fx("strike");
        }
        if(!bodyCue&&t>1.03f){bodyCue=true;Fx("fall",heroBody.position);}
        var hero=heroBody.GetComponent<Actor>();
        var b=hero.bone;
        float stride=1-Ease(.88f,1.57f,time);
        Vector3 walkHip=Vector3.zero;
        if(stride>0){
            WalkingHero(hero,time,time*2.04f,.608f);
            walkHip=b[0].localPosition;
            for(int i=0;i<17;i++)walkingPose[i]=b[i].localRotation;
        }
        BasePose(hero,t);
        float stumble=Ease(.015f,.47f,t),fall=Ease(.18f,1.09f,t),settle=Ease(1.05f,1.48f,t);
        float reach=Ease(1.45f,2.38f,t),lift=Ease(2.34f,3.08f,t);
        float drag=Mathf.Max(0,t-2.78f);
        float distance=drag*1.19f*Ease(0,1.1f,drag);
        float sway=Mathf.Sin(6.8f*t);
        float height=Mathf.Lerp(hero.height*.52f-.034f*stumble,.16f,fall)+.06f*lift;
        height+=.041f*Mathf.Sin(Mathf.PI*settle)+.017f*lift*sway;
        float shift=-.32f*Ease(0,.72f,t)-1.18f*Ease(0,4.43f,distance);
        float walkIn=Mathf.Clamp01(time/1.48f);
        float advance=1.75f*walkIn*(1.42f-.42f*walkIn);
        float turn=Ease(.92f,1.76f,time);
        var origin=StreetPoint(entryX*(1-arrive)+shift+.046f*lift*sway,0,1.9f+advance+.43f*fall+distance);
        heroBody.SetPositionAndRotation(origin,Quaternion.Euler(0,83*turn+97*Ease(.03f,1.04f,t),0));
        b[0].localPosition=V(0,height,0);
        float bend=stumble*21-fall*102-6*settle+27*lift;
        b[0].localEulerAngles=V(-76*fall,0,0);
        b[1].localEulerAngles=V(76*fall+bend*.58f,1.4f*sway,3*stumble);
        b[2].localEulerAngles=V(bend*.42f,0,5*(stumble-settle));
        b[4].localEulerAngles=V(stumble*23-30*fall+10*settle-7*lift,fall*18,fall*-7);
        for(int j=0;j<2;j++){
            int offset=j*3;float sign=j==0?-1:1;
            float flex=stumble*31+fall*11-settle*25+lift*5;
            b[11+offset].localEulerAngles=V(-flex+3*fall,sign*3,sign*4*fall);
            b[12+offset].localEulerAngles=V(flex*1.92f,0,0);
            b[13+offset].localEulerAngles=V(18*fall,sign*9,0);
            var arm=b[5+offset];
            arm.localRotation=Quaternion.Euler(-33*(stumble-settle)+12*reach,0,sign*(6*fall+7*reach))*arm.localRotation;
            b[6+offset].localRotation=Quaternion.Euler(-22*(stumble-settle)-10*reach,0,0)*b[6+offset].localRotation;
        }
        float flinch=recoil*(1-Ease(.32f,.92f,t));
        float brace=Ease(1.38f,1.72f,time)*(1-recoil);
        float glance=Ease(.75f,1.21f,time)*(1-recoil);
        b[2].localRotation*=Quaternion.Euler(-10*flinch-6*brace,14*glance,13*flinch);
        b[4].localRotation*=Quaternion.Euler(-13*flinch+9*brace,31*glance-14*flinch,6*flinch);
        for(int i=0;i<2;i++){
            int j=i*3;
            b[5+j].localRotation*=Quaternion.Euler(-18*flinch-21*brace,0,(i==0?-1:1)*(28*flinch+9*brace));
            b[6+j].localRotation*=Quaternion.Euler(-23*flinch-(i==0?47:33)*brace,0,0);
            b[12+j].localRotation*=Quaternion.Euler((i==0?24:9)*flinch,0,0);
        }
        if(stride>0){
            b[0].localPosition=Vector3.Lerp(b[0].localPosition,walkHip,stride);
            for(int i=0;i<17;i++)b[i].localRotation=Quaternion.Slerp(b[i].localRotation,walkingPose[i],stride);
        }
        // The shoulder reaches the road first, then the hips settle before the lift.
        float roll=Ease(.73f,1.33f,t)*(1-Ease(1.64f,2.53f,t));
        if(roll>0){
            b[0].localRotation=Quaternion.Slerp(b[0].localRotation,Quaternion.Euler(-87,0,0)*Quaternion.Euler(0,73,0),roll);
            b[1].localRotation=Quaternion.Slerp(b[1].localRotation,Quaternion.Euler(-4,0,0),roll);
            b[2].localRotation=Quaternion.Slerp(b[2].localRotation,Quaternion.Euler(-5,0,0),roll);
            b[4].localRotation=Quaternion.Slerp(b[4].localRotation,Quaternion.Euler(8,-12,11),roll);
            for(int j=0;j<2;j++){
                int k=5+3*j;
                b[11+3*j].localRotation=Quaternion.Slerp(b[11+3*j].localRotation,Quaternion.Euler(j==0?-24:-9,0,j==0?8:-5),roll);
                b[12+3*j].localRotation=Quaternion.Slerp(b[12+3*j].localRotation,Quaternion.Euler(j==0?39:18,0,0),roll);
                b[k].localRotation=Quaternion.Slerp(b[k].localRotation,Quaternion.Euler(j==0?-61:-21,0,j==0?13:-18),roll);
                b[k+1].localRotation=Quaternion.Slerp(b[k+1].localRotation,Quaternion.Euler(-44,0,0),roll);
            }
        }
        if(hero.easy)b[0].localPosition+=Vector3.up*(.087f*roll+.089f*(1-fall)*(1-stride));
        float heel=Mathf.Min(b[13].position.y,b[16].position.y);
        b[0].position+=Vector3.up*Mathf.Lerp(Mathf.Clamp(.089f-heel,-.16f,.15f),(hero.easy?.215f:.176f)-b[0].position.y,roll);
        if(roll>0){
            RestAt(b[2],b[4],hero.easy?.153f:.135f,roll);
            RestAt(b[11],b[13],.155f,roll);
            RestAt(b[14],b[16],.083f,roll);
            var top=b[5].position;
            ReachPoint(hero,0,V(top.x-.235f,.054f,top.z-.12f),Vector3.back,roll);
            b[7].rotation=Quaternion.Slerp(b[7].rotation,Quaternion.LookRotation(Vector3.up,Vector3.right),roll);
            var bottom=b[8].position;
            ReachPoint(hero,1,V(bottom.x-.35f,.07f,bottom.z+.18f),Vector3.back+Vector3.up*.35f,roll);
        }
        if(hero.easy)hero.easy.Drape(hero);
        for(int i=0;i<3;i++){
            var tform=robes[i];var actor=tform.GetComponent<Actor>();var bones=actor.bone;
            bool striker=i==2;
            float side=i==0?-1:1;
            float charge=Ease(striker?.08f:i==0?.82f:.91f,striker?1.52f:i==0?2.69f:2.63f,time);
            float running=4*charge*(1-charge);
            BasePose(actor,time*1.16f+charge*1.37f+i*.442f,1);
            bones[0].localPosition+=Vector3.up*(.106f*Ease(2.26f,2.75f,Mathf.Lerp(5.6f,striker?.94f:i==0?-1.28f:1.89f,charge))+.035f*running*Mathf.Abs(Mathf.Sin(15*time)));
            bones[1].localRotation*=Quaternion.Euler(17*running,0,0);
            for(int j=0;j<2;j++){
                float pump=running*Mathf.Sin(15*time+j*Mathf.PI);
                bones[11+3*j].localRotation*=Quaternion.Euler(29*pump,0,0);
                bones[12+3*j].localRotation*=Quaternion.Euler(42*Mathf.Max(0,-pump),0,0);
                bones[5+3*j].localRotation*=Quaternion.Euler(-30*pump,0,0);
                bones[6+3*j].localRotation*=Quaternion.Euler(-44*running,0,0);
            }
            if(striker){
                float retreat=Ease(.61f,2.07f,t);
                float exitTurn=Ease(2.31f,3.79f,t);
                float z3=Mathf.Lerp(2.46f,3.82f,charge)+retreat*2.31f+distance*.79f;
                var pos=StreetPoint(Mathf.Lerp(5.66f,1.02f,charge)+.48f*retreat+shift,0,z3);
                tform.SetPositionAndRotation(pos,Quaternion.Euler(0,284-34*charge-236*exitTurn,0));
                bones[4].localEulerAngles=V(8+16*retreat*(1-exitTurn),68*Ease(4.75f,5.74f,t),0);
                float windUp=Ease(.67f,1.36f,time),swing=Ease(1.37f,AmbushLead,time);
                float release=Ease(.01f,.45f,t);
                bones[2].localRotation*=Quaternion.Euler(15*swing-12*release,29*windUp-52*swing+23*release,-8*windUp+8*swing);
                var target=b[4].position+Vector3.up*.044f;
                var raised=pos+V(-.12f,1.94f,.28f);
                var grip=Vector3.Lerp(Vector3.Lerp(pos+V(-.16f,1.02f,.31f),raised,windUp),
                    target+V(.61f,.048f,.08f),swing);
                grip=Vector3.Lerp(grip,pos+tform.TransformVector(V(-.31f,1.01f,.31f)),release);
                ReachPoint(actor,0,grip,Vector3.back+Vector3.down,1);
                var pivot=bones[7].position;
                var axis=Vector3.Slerp(V(.43f,.61f,.62f),V(.51f,.85f,.16f),windUp);
                axis=Vector3.Slerp(axis.normalized,(target-pivot).normalized,swing);
                axis=Vector3.Slerp(axis,tform.TransformDirection(V(-.32f,-.82f,.49f)),release);
                filmProp.SetPositionAndRotation(pivot+axis*.305f,Quaternion.FromToRotation(Vector3.up,axis));
                continue;
            }
            float approach=Ease(i==0?.86f:1,2.11f,t);
            float bendOver=reach-.44f*lift;
            // Split around the fallen player without crossing the strike or the camera.
            float z=i==0?Mathf.Lerp(3.66f,5.86f,Ease(.34f,.79f,charge)):Mathf.Lerp(1.16f,2.39f,charge);
            z=Mathf.Lerp(z,4.65f,approach)+distance;
            float x=Mathf.Lerp(i==0?6.01f:6.59f,i==0?-1.28f:1.89f,charge);
            x=Mathf.Lerp(x,shift+side*.51f,approach)+.024f*sway;
            float yaw=i==0?Mathf.Lerp(270,150,Ease(.32f,1.25f,t)):
                Mathf.Lerp(270,317,charge)-116*Ease(.47f,1,approach);
            tform.SetPositionAndRotation(StreetPoint(x,0,z),Quaternion.Euler(0,yaw,0));
            bones[0].localPosition-=Vector3.up*(.235f*bendOver+.038f*lift);
            bones[1].localEulerAngles=V(bendOver*40+17*running,0,0);
            bones[2].localEulerAngles=V(18*bendOver,4*sway,0);
            bones[4].localEulerAngles=V(11+17*bendOver,9*side,0);
            for(int j=0;j<2;j++){
                int link=i==0?3:0;
                Vector3 grasp=Vector3.Lerp(b[5+link].position,b[6+link].position,j==i?.26f:.91f);
                ReachPoint(actor,j,grasp+Vector3.up*.065f,Vector3.down+tform.right*(j==0?-.73f:.73f),reach);
            }
        }
        if(t>5.96f)fade=.36f*Ease(5.96f,6.68f,t);
    }
}
