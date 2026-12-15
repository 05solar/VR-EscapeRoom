using UnityEngine;
public partial class Spring {
    const float AmbushLead=1.72f;
    Transform filmProp;
    bool filmCue,bodyCue;
    Vector3 wideShot=V(-3.18f,1.62f,3.42f);
    void BeginAmbush(){
        filmCue=bodyCue=false;
        filmProp=Node(world,Vector3.zero);Bat(filmProp);
    }
    void Abduction(float time){
        float t=Mathf.Max(0,time-AmbushLead);
        var camera=vr?filmCam:cam;
        bool opening=time<AmbushLead;
        if(camera){
            float follow=Ease(2.53f,6.55f,t);
            var endView=forestVan.position+V(-4.92f,1.62f,-3.99f);
            var endFocus=forestVan.position+V(-.23f,1.05f,-.42f);
            camera.transform.position=opening?V(-3.16f,1.49f,3.38f):Vector3.Lerp(wideShot,endView,follow);
            float vertical=opening?46:Mathf.Lerp(59,51,follow);
            float fit=Mathf.Max(1,(16f/9f)/camera.aspect);
            camera.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(vertical*.5f*Mathf.Deg2Rad)*fit);
            camera.transform.LookAt(opening?V(.15f,1.19f,4.26f):Vector3.Lerp(V(0,.82f,5.24f),endFocus,follow));
        }
        if(!filmCue&&time>=AmbushLead-.07f){
            filmCue=true;Fx("wood");Fx("soft");
        }
        if(!bodyCue&&t>1.03f){bodyCue=true;Fx("soft",heroBody.position);}
        // A cut and a short sound bridge separate the approach and the collapse.
        if(time>1.50f&&t<.19f)fade=.4f*Ease(1.50f,1.65f,time)*(1-Ease(.03f,.19f,t));
        filmProp.gameObject.SetActive(opening);
        var hero=heroBody.GetComponent<Actor>();
        var b=hero.bone;
        BasePose(hero,t);
        float stumble=Ease(.04f,.56f,t),fall=Ease(.27f,1.12f,t),settle=Ease(1.05f,1.48f,t);
        float reach=Ease(1.45f,2.38f,t),lift=Ease(2.34f,3.08f,t);
        float drag=Mathf.Max(0,t-2.78f);
        float distance=drag*1.19f*Ease(0,1.1f,drag);
        float sway=Mathf.Sin(6.8f*t);
        float height=Mathf.Lerp(hero.height*.52f-.034f*stumble,.16f,fall)+.06f*lift;
        height+=.041f*Mathf.Sin(Mathf.PI*settle)+.017f*lift*sway;
        heroBody.SetPositionAndRotation(V(.046f*lift*sway,0,3.65f+.43f*fall+distance),Quaternion.Euler(0,180,0));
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
        float roll=0;
        if(hero.easy){
            // Roll briefly onto the shoulder before the others stand the torso up.
            roll=Ease(.73f,1.33f,t)*(1-Ease(1.64f,2.53f,t));
            b[0].localRotation=Quaternion.Slerp(b[0].localRotation,Quaternion.Euler(-81,0,0)*Quaternion.Euler(0,73,0),roll);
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
            b[0].localPosition+=Vector3.up*(.087f*roll+.089f*(1-fall));
            hero.easy.Drape(hero);
        }
        float heel=Mathf.Min(b[13].position.y,b[16].position.y);
        b[0].position+=Vector3.up*Mathf.Lerp(Mathf.Clamp(.089f-heel,-.16f,.15f),.293f-b[0].position.y,roll);
        if(roll>0){
            var top=b[5].position;
            ReachPoint(hero,0,V(top.x-.235f,.1f,top.z-.12f),Vector3.back,roll);
            b[7].rotation=Quaternion.Slerp(b[7].rotation,Quaternion.LookRotation(Vector3.up,Vector3.right),roll);
        }
        for(int i=0;i<3;i++){
            var tform=robes[i];var actor=tform.GetComponent<Actor>();var bones=actor.bone;
            bool rear=i==2;
            float side=i==0?-1:1,approach=Ease(.18f+i*.16f,1.91f+i*.14f,t);
            BasePose(actor,time-AmbushLead+i*.442f,1);
            if(rear){
                float stepIn=Ease(0,1.26f,time);
                float retreat=Ease(.18f,2.16f,t);
                float turn=Ease(2.31f,3.79f,t);
                float z3=Mathf.Lerp(5.72f,4.51f,stepIn)+retreat*1.56f+distance*.79f;
                tform.SetPositionAndRotation(V(.32f+.66f*retreat,0,z3),Quaternion.Euler(0,207-193*turn,0));
                bones[4].localEulerAngles=V(8+16*retreat*(1-turn),68*Ease(4.75f,5.74f,t),0);
                if(opening){
                    float cue=Ease(.63f,1.44f,time);
                    var arm=bones[5];var elbow=bones[6];
                    arm.localRotation=Quaternion.Euler(-18-73*cue,0,-29)*arm.localRotation;
                    elbow.localRotation=Quaternion.Euler(-31-30*cue,0,0)*elbow.localRotation;
                    var hand=bones[7];
                    var grip=hand.position+(hand.position-elbow.position).normalized*.073f;
                    Quaternion propRotation=Quaternion.Euler(18,19,33-66*cue);
                    filmProp.SetPositionAndRotation(grip+propRotation*Vector3.up*.30f,propRotation);
                }
                continue;
            }
            float bendOver=reach-.44f*lift;
            float z=Mathf.Lerp(6.69f+.21f*i,4.65f,approach)+distance;
            float x=side*(.65f-.14f*approach)+.024f*sway;
            tform.SetPositionAndRotation(V(x,0,z),Quaternion.Euler(0,180+side*30,0));
            bones[0].localPosition-=Vector3.up*(.235f*bendOver+.038f*lift);
            bones[1].localEulerAngles=V(bendOver*40,0,0);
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
