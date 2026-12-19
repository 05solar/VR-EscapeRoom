using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    const float DemolitionLength=16.8f, BlastAt=2.45f;
    sealed class WreckPart {
        public Transform part;
        public Vector3 home,landing;
        public Quaternion initial,rest;
        public float delay,duration,arc;
    }
    readonly List<WreckPart> wreckParts=new List<WreckPart>();
    readonly List<Transform> plumes=new List<Transform>();
    Material blastCloud;
    Transform ruinCast;
    int blastBeat,roadStep;
    void ClearRuins(){
        if(blastCloud)Destroy(blastCloud);
        blastCloud=null;ruinCast=null;plumes.Clear();wreckParts.Clear();
        blastBeat=roadStep=0;
        Shader.SetGlobalVector("_BlastLight",Vector4.zero);
    }
    void BuildRuins(){
        Shader.SetGlobalVector("_VanRear",Vector4.zero);
        var rand=new System.Random(302);
        float R(float min,float max)=>Mathf.Lerp(min,max,(float)rand.NextDouble());
        B(world,0,-.16f,0,49,.25f,70,"414437");
        B(world,0,-.051f,-10,5.85f,.1f,33,Asphalt);
        for(int side=-1;side<=1;side+=2){
            B(world,side*2.57f,.003f,-10,.074f,.005f,32,"c6bda1");
            for(int j=0;j<17;j++){
                float z=14-j*2.45f,x=side*R(z>4?6:4,10);
                Art(world,j%3==1?"birch-tree-cluster":"tall-green-pine-tree",V(x,-.24f,z),V(0,R(6,12),0),j*73);
            }
            for(int j=0;j<4;j++){
                float z=4-j*8;
                Rod(world,side*3.14f,2.26f,z,.106f,4.52f,NightMetal);
                B(world,side*2.63f,4.41f,z,1.14f,.082f,.11f,Steel);
                B(world,side*2.16f,4.34f,z,.5f,.094f,.36f,Lamp);
                if(j<3)Cable(world,V(side*3.14f,4.36f,z),V(side*3.14f,4.36f,z-8),.46f);
            }
        }
        for(int k=0;k<10;k++)B(world,0,.003f,4-k*3,.092f,.006f,1.48f,"c79a44");
        for(int j=-5;j<=5;j++)Art(world,"old-oak-tree",V(j*3,-.17f,16+R(-2,3)),V(0,9,0),j*66);
        // Each section follows its own ballistic arc, then settles outside the three landing spots.
        void Part(Transform obj,bool chip=false){
            float side=obj.position.x<0?-1:1;
            var end=V(side*R(.3f,5.7f),R(.08f,chip?.23f:.7f),R(7.95f,11.3f));
            if(Mathf.Abs(end.x)>3.35f)end.z-=R(0,3.9f);
            if(!chip){
                // Keep roof beams behind the cast and lower the rubble in front.
                end.z=Mathf.Max(end.z,7.75f+obj.lossyScale.magnitude*.42f);
                end.y*=.56f;
            }
            if(chip&&rand.Next(3)==0)end=V(side*R(2.3f,5.5f),.08f,R(3.4f,6));
            wreckParts.Add(new WreckPart{part=obj,home=obj.position,initial=obj.rotation,landing=end,
                rest=Quaternion.Euler(90+R(-18,18),R(-180,180),R(-16,16)),
                delay=R(0,.38f),duration=R(.95f,2.08f),arc=chip?R(1.4f,6.5f):R(.3f,3.6f)});
        }
        for(int row=0;row<5;row++)for(int col=-3;col<=3;col++){
            float x=col*1.24f;
            if(col==0&&row<3)continue;
            var tile=Node(world,V(x,.426f+row*.85f,7.72f));
            B(tile,0,0,0,1.247f,.86f,.314f,"3b3a38b");
            if(Mathf.Abs(col)==2&&(row==1||row==2)){
                B(tile,0,0,-.198f,1.23f,.856f,.111f,Dark);
                foreach(int k in new[]{-1,1})B(tile,k*.278f,0,-.26f,.475f,.76f,.04f,"6e59645");
                B(tile,0,.06f,-.31f,1.5f,.147f,.08f,Wood).localEulerAngles=V(0,0,col*7);
            }
            Part(tile);
        }
        B(world,0,.16f,8,9.44f,.28f,1.31f,"464441");
        Part(B(world,0,1.27f,8.77f,1.42f,2.54f,.17f,Black));
        var entry=Node(world,V(.69f,1.25f,7.71f),-74);
        B(entry,-.63f,0,0,1.25f,2.47f,.114f,Wood);
        Disk(entry,-1.15f,0,-.11f,.127f,.136f,Gold);Part(entry);
        Part(B(world,0,2.74f,7.42f,1.94f,.18f,1.21f,Dark));
        Part(B(world,0,2.62f,7.12f,.73f,.089f,.21f,Lamp));
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<4;j++)Part(B(world,side*4.21f,2.1f,8.51f+j*1.52f,.26f,4.2f,1.56f,Brick));
            for(int j=0;j<7;j++){
                var roof=B(world,side*2.32f,4.96f,7.51f+j,5.23f,.25f,1.07f,"593534");
                roof.localEulerAngles=V(0,0,-side*21);Part(roof);
            }
            for(int j=0;j<6;j++){
                var truss=B(world,side*(2.06f-j*.34f),4.36f+j*.27f,7.64f,4.16f-j*.68f,.29f,.21f,Oak);
                Part(truss);
            }
        }
        for(int k=0;k<113;k++)
            Part(B(world,R(-4,4),R(.4f,4.2f),R(7.95f,8.94f),R(.09f,.66f),.12f,.17f,k%3==0?Brick:Wood),true);
        blastCloud=new Material(Resources.Load<Shader>("Blast"));
        for(int k=0;k<26;k++){
            var puff=Shape(world,V(R(-3.64f,3.64f),R(.63f,4.3f),R(5.62f,8.25f)),Vector3.zero,White,PrimitiveType.Quad,false);
            puff.GetComponent<Renderer>().sharedMaterial=blastCloud;plumes.Add(puff);
        }
        for(int k=0;k<60;k++){
            float x=R(-4.6f,4.6f),z=R(5,8.4f);
            if(Mathf.Abs(x)<2.88f)z=R(7.7f,8.51f);
            B(world,x,R(.04f,.27f),z,R(.17f,.76f),R(.06f,.37f),.29f,k%2==0?"29272a":Dark).localEulerAngles=V(k*12,k*43,21);
        }
    }
    void AshSurvivors(float t){
        if(!ruinCast){
            ruinCast=Node(world,Vector3.zero);
            var soot=new MaterialPropertyBlock();
            for(int j=0;j<3;j++){
                soot.SetFloat("_Soot",1+j*.37f);
                var a=robes[j].GetComponent<Actor>();
                var bed=Node(ruinCast,V((j-1)*1.61f,0,j==1?5.51f:5.94f),new[]{-141f,164f,121f}[j]);
                Shade(bed,1.18f,1.76f);
                a.transform.SetParent(bed,false);
                a.transform.SetLocalPositionAndRotation(V(0,.196f,.91f),Quaternion.Euler(-90,0,0));
                DressRecording(a,j);
                if(j<2)skirts[j].gameObject.SetActive(false);
                foreach(var rend in a.GetComponentsInChildren<Renderer>()){
                    if(rend.sharedMaterial==shade)rend.enabled=false;
                    else rend.SetPropertyBlock(soot);
                }
            }
        }
        for(int j=0;j<3;j++){
            var a=robes[j].GetComponent<Actor>();
            float u=t+j*.74f,moan=Ease(10+j*.5f,11+j*.5f,t)*(1-Ease(12+j*.5f,14+j*.5f,t));
            var b=a.bone;BasePose(a,u);
            b[2].localRotation=Quaternion.Euler(2+5*moan+1.8f*Mathf.Sin(u*3),0,0);
            b[4].localRotation=Quaternion.Euler(4+10*moan,(j-1)*21+7*Mathf.Sin(u*1.6f),0);
            for(int side=0;side<2;side++){
                int leg=11+side*3;float sign=side*2-1;
                b[leg].localRotation=Quaternion.Euler(-4,sign*14,sign*(j==side?25:9));
                b[leg+2].localRotation=Quaternion.Euler(18,0,0);
                var root=a.transform;
                var targetPos=V(sign*(side==j?.49f:.736f),1.04f+.18f*j+.16f*sign,-.126f+.08f*moan);
                ReachPoint(a,side,root.TransformPoint(targetPos),root.TransformDirection(V(sign,-1,-.38f)),1);
                var hand=recordedHands[j,side];
                hand.rotation=root.rotation*Quaternion.LookRotation(Vector3.forward,V(sign,-.54f,.02f));
                hand.position=b[7+side*3].position-hand.up*.043f;
            }
        }
    }
    void DemolitionShot(float t){
        float age=t-BlastAt;
        var actor=heroBody.GetComponent<Actor>();
        WalkingHero(actor,t,t/ExitStepSeconds,1.24f*ExitStepSeconds);
        float z=5.98f-1.24f*t;
        heroBody.SetPositionAndRotation(V(.84f,0,z),Quaternion.Euler(0,180,0));
        for(int j=0;j<3;j++)robes[j].gameObject.SetActive(age>=2.44f);
        if(age>=2.44f)AshSurvivors(t);
        if(roadStep<20&&t>ExitStepSeconds*roadStep&&t<10.1f){
            roadStep++;
            float distanceGain=1-.76f*Ease(7.55f,10.1f,t);
            cinemaSound.PlayOneShot(sounds[Footfall("road")],cfg.fx*.0035f*distanceGain);
        }
        if(age>=0&&blastBeat==0){blastBeat++;cinemaSound.PlayOneShot(sounds["blast"],cfg.fx*.0068f);}
        if(age>.42f&&blastBeat==1){blastBeat++;SoundCue("glass");SoundCue("break");}
        if(t>10.61f&&blastBeat==2){blastBeat++;SoundCue("groan");}
        Cue(0,3.6f,"powerWalk"+r.hero);Cue(1,10.61f,"ashes");
        foreach(var f in wreckParts){
            float k=Mathf.Clamp01((age-f.delay)/f.duration);
            var p=Vector3.Lerp(f.home,f.landing,k);
            p.y+=4*f.arc*k*(1-k);
            f.part.SetPositionAndRotation(p,Quaternion.Slerp(f.initial,f.rest,k)*Quaternion.Euler(k*360,k*360,0));
        }
        float flare=age<0?0:Mathf.Exp(-age*1.15f)+Ease(2,6,age)*(.076f+.012f*Mathf.Sin(t*5)+.007f*Mathf.Sin(t*11));
        Shader.SetGlobalVector("_BlastLight",new Vector4(0,2.9f,6.7f+2.1f*Ease(2,6,age),flare*6));
        if(t<7.55f){
            float pan=Ease(0,6.9f,t);
            Frame(V(.48f+pan*1.51f,1.24f-.26f*pan,z-4.22f),V(.38f,1.17f,z+.82f),38);
        }else if(t<10.1f){
            Frame(V(-4.05f,1.41f,-1.02f),V(1.32f,1.02f,z-.18f),40);
        }else{
            float zoom=Ease(10.1f,15.95f,t);
            Frame(V(1.2f-1.22f*zoom,4.21f-.97f*zoom,1.25f+1.13f*zoom),V(0,.31f,6.05f),42);
        }
        blastCloud.SetFloat("_Age",Mathf.Max(0,age));
        for(int j=0;j<plumes.Count;j++){
            var puff=plumes[j];float u=age-.044f*(j%9);
            puff.gameObject.SetActive(u>=0&&u<5.5f);
            if(!puff.gameObject.activeSelf)continue;
            float diameter=(3.7f+j%5*.83f)*(1-Mathf.Exp(-u*5))+.48f*u;
            puff.localScale=Vector3.one*diameter;
            var p=puff.localPosition;p.y=.66f+.85f*(j%5)+u*(.69f+.31f*(j%4));
            puff.localPosition=p;puff.rotation=ShotCamera.transform.rotation*Quaternion.Euler(0,0,j*89+u*9);
        }
        fade=.4f*(1-Ease(0,.56f,t)+Ease(16,DemolitionLength,t));
    }
}
