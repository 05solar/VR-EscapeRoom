using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    Transform haze,lakeRoot;
    Material fogMaterial,lakeMaterial;
    AudioSource cinemaSound;
    bool shoreBuilt,impact;
    int dockStep;
    const float ReleaseTime=11.52f,HitWater=12.36f;
    readonly Transform[] spray=new Transform[76];
    Mesh cord;
    void FilmSounds(){
        cinemaSound=gameObject.AddComponent<AudioSource>();
        var rng=new System.Random(946);
        void Render(string name,float seconds){
            int n=(int)(24000*seconds);var samples=new float[n];
            float slow=0,fast=0;
            for(int i=0;i<n;i++){
                float t=i/24000f,rnd=(float)rng.NextDouble()*2-1;
                slow=Mathf.Lerp(slow,rnd,.046f);fast=Mathf.Lerp(fast,rnd,.62f);
                float a;
                if(name=="mist")a=(fast*.24f+slow*.9f)*Ease(0,.62f,t)*(1-Ease(3.2f,4.8f,t))*(.85f+.12f*Mathf.Sin(4*t));
                else if(name=="lake"){
                    a=Ease(0,.033f,t)*(.44f*Mathf.Sin(6.28f*t*(89-62*t))*Mathf.Exp(-9*t)
                        +slow*3.7f*Mathf.Exp(-2.2f*t)+fast*.32f*Mathf.Exp(-1.72f*t));
                    a+=fast*.18f*Ease(.15f,.39f,t)*Mathf.Exp(-2*t)*(1+Mathf.Sin(36*t));
                }else{
                    a=0;
                    foreach(float when in KnockTimes){
                        float u=t-when;if(u<0||u>.29f)continue;
                        a+=(.42f*Mathf.Sin(779*u)+.17f*Mathf.Sin(1351*u)+.24f*fast)*Mathf.Exp(-29*u);
                    }
                }
                samples[i]=Mathf.Clamp(a,-.94f,.94f);
            }
            var clip=AudioClip.Create(name,n,1,24000,false);clip.SetData(samples,0);sounds[name]=clip;
        }
        Render("mist",5);Render("lake",2.8f);Render("knocks",1.7f);
    }
    static readonly float[] KnockTimes={.08f,.89f,1.15f};
    void SoundCue(string id){cinemaSound.PlayOneShot(sounds[id],cfg.fx*.008f);}
    void BeginMist(){
        haze=Shape(eye,V(0,0,.16f),V(1.8f,1.4f,1),White,PrimitiveType.Quad,false);
        haze.name="Room mist";haze.gameObject.layer=2;
        if(!fogMaterial)fogMaterial=new Material(Resources.Load<Shader>("RoomMist"));
        haze.GetComponent<Renderer>().sharedMaterial=fogMaterial;fogMaterial.SetFloat("_Age",0);
        SoundCue("mist");Fx("bell");Cue(0,0,"zero");
    }
    void TimeoutFilm(float t){
        if(t<5.25f){
            fogMaterial.SetFloat("_Age",t);
            fade=.378f*Ease(3.2f,4.82f,t);
            return;
        }
        if(!shoreBuilt){
            shoreBuilt=true;haze.gameObject.SetActive(false);Destroy(haze.gameObject);
            BuildWorld("lake");EnableScreen();
            ShotCamera.backgroundColor=C("192936");
        }
        if(t<15.85f){
            Cue(1,5.52f,"pier");Cue(2,8.24f,"reply");
            PierShot(t);
            fade=.38f*(1-Ease(5.25f,5.99f,t)+Ease(14.78f,15.79f,t));
        }else{
            lakeRoot.gameObject.SetActive(false);
            Cue(3,15.98f,"answer");Recording(t-15.85f,true);
            fade=.38f*(1-Ease(15.85f,16.33f,t)+Ease(19.35f,FailureLength,t));
        }
    }
    void Lake(){
        lakeRoot=Node(world,Vector3.zero);lakeRoot.name="Midnight jetty";
        var surface=Shape(lakeRoot,V(0,-.49f,6),V(84,84,1),Black,PrimitiveType.Quad,false);
        surface.localEulerAngles=V(90,0,0);
        if(!lakeMaterial)lakeMaterial=new Material(Resources.Load<Shader>("Lake"));
        surface.GetComponent<Renderer>().sharedMaterial=lakeMaterial;
        B(lakeRoot,0,-.51f,-4,36,.93f,10,"536747");
        var random=new System.Random(2110);
        for(int i=0;i<52;i++){
            float a=i*2*Mathf.PI/52;
            float radius=18+(float)random.NextDouble()*5;
            float x=Mathf.Cos(a)*radius,z=6+Mathf.Sin(a)*radius;
            Ball(lakeRoot,x,-1.14f,z,9,2.6f,8,"293e43");
            Art(lakeRoot,i%4==0?"birch-tree-cluster":"tall-green-pine-tree",V(x,-.7f,z),V(0,5+(float)random.NextDouble()*6,0),i*57);
        }
        for(int i=0;i<9;i++)Art(lakeRoot,"tall-green-pine-tree",V(i*2.6f-10,-.26f,-1.82f),V(0,6+i%4,0),i*48);
        for(int j=0;j<32;j++)B(lakeRoot,0,-.062f,.09f+j*.222f,2.89f,.124f,.216f,j%4==1?Wood:Oak);
        foreach(int k in new[]{-1,1}){
            B(lakeRoot,k*1.09f,-.23f,3.46f,.186f,.28f,7.23f,Dark);
            for(int j=0;j<4;j++){
                float z=.41f+j*2.17f;
                Rod(lakeRoot,k*1.41f,-.22f,z,.163f,1.45f,Dark);
                Rod(lakeRoot,k*1.41f,.516f,z,.181f,.048f,Steel);
                for(int i=0;i<4;i++)Rod(lakeRoot,k*1.41f,.36f+i*.023f,z,.179f,.02f,"ae9163");
                if(j%2==0){
                    Rod(lakeRoot,k*1.41f,.617f,z,.119f,.174f,Lamp);
                    Rod(lakeRoot,k*1.41f,.71f,z,.18f,.036f,Black);
                }
            }
        }
        heroBody=Figure(lakeRoot,Vector3.zero,r.hero);
        var aHero=heroBody.GetComponent<Actor>();
        var torso=aHero.bone[2];
        // Costume detail follows the chest through the entire shot.
        float width=r.hero==0?.32f:r.hero==1?.266f:.239f;
        for(int i=0;i<4;i++){
            var band=Cord(torso,V(0,.018f-i*.036f,aHero.easy?.038f:0),width,aHero.easy?.229f:.179f,.016f);
            band.localEulerAngles=V(i%2*3,0,i==3?11:-3);
        }
        cuffs=Node(heroBody,Vector3.zero);
        for(int i=0;i<3;i++)Cord(cuffs,V(0,.022f*(i-1),0),.11f,.065f,.012f);
        for(int i=0;i<3;i++){
            robes[i]=Figure(lakeRoot,Vector3.zero,-1-i);Shade(robes[i],.45f,.5f);
        }
        for(int i=0;i<spray.Length;i++){
            spray[i]=Ball(lakeRoot,0,0,0,1,1,1,i%3==0?"6c6ecfa":"688b8d1");
            spray[i].gameObject.SetActive(false);
        }
        impact=false;dockStep=-1;
    }
    Transform cuffs;
    Transform Cord(Transform parent,Vector3 at,float w,float d,float thickness){
        const int count=128,sides=8;
        if(!cord){
            var v=new Vector3[count*sides];var tris=new List<int>();
            for(int i=0;i<count;i++)for(int j=0;j<sides;j++){
                float angle=i*Mathf.PI*2/count;
                float edge=j*Mathf.PI*2/sides;
                var outward=V(Mathf.Cos(angle),0,Mathf.Sin(angle));
                int a=i*sides+j,b=((i+1)%count)*sides+j;
                int c=i*sides+(j+1)%sides,e=(b/sides)*sides+(j+1)%sides;
                v[a]=outward+(outward*Mathf.Cos(edge)+Vector3.up*Mathf.Sin(edge))*(.072f+.012f*Mathf.Sin(2*edge+i*1.57f));
                tris.AddRange(new[]{a,c,b,b,c,e});
            }
            cord=new Mesh{name="Braided costume cord",vertices=v,triangles=tris.ToArray()};cord.RecalculateNormals();
        }
        var go=Node(parent,at);go.localScale=V(w,thickness/.072f,d);
        go.gameObject.AddComponent<MeshFilter>().sharedMesh=cord;
        go.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat("e4bd7b");
        return go;
    }
    void PierShot(float t){
        lakeMaterial.SetFloat("_Age",t);
        float walkTime=Mathf.Clamp(t-5.25f,0,5.13f);
        float progress=walkTime/5.13f;
        float sway=Mathf.Sin(walkTime*6.32f);
        float dip=Ease(10.25f,10.9f,t),rise=Ease(10.88f,ReleaseTime,t);
        float air=Mathf.Max(0,t-ReleaseTime);
        float z=2.19f+3.85f*progress-.24f*dip+.79f*rise;
        int beat=(int)(walkTime*2);
        if(beat>dockStep){dockStep=beat;Fx("step");}
        var hero=heroBody.GetComponent<Actor>();var b=hero.bone;
        BasePose(hero,t);
        heroBody.SetPositionAndRotation(V(.032f*sway,0,z+air*3.17f),Quaternion.Euler(0,180+air*34,0));
        b[0].localPosition=V(0,.51f+.026f*sway-.18f*dip+.74f*rise+2.3f*air-4.905f*air*air,0);
        b[0].localEulerAngles=V(-47+15*dip-23*rise-air*68,0,4*sway+38*air);
        b[1].localEulerAngles=V(8,0,2*sway);b[2].localEulerAngles=V(4,0,0);
        b[4].localEulerAngles=V(24-19*rise,-13,7*sway);
        for(int j=0;j<2;j++){
            int k=11+3*j;float side=j*2-1;
            b[k].localEulerAngles=V(-24+6*sway*side+rise*24,side*4,side*3);
            b[k+1].localEulerAngles=V(23+6*side*sway,0,0);
            if(!hero.easy)b[k+2].localEulerAngles=V(12,0,0);
            // Keep the trailing feet on the planks until the lift.
            float ground=1-Ease(10.82f,11.46f,t);
            float footY=b[k+2].position.y;
            float leg=Vector3.Distance(b[k].position,b[k+2].position);
            float offset=Mathf.Asin(Mathf.Clamp((b[k].position.y-.089f)/leg,-1,1))
                -Mathf.Asin(Mathf.Clamp((b[k].position.y-footY)/leg,-1,1));
            b[k].localRotation*=Quaternion.Euler(ground*offset*Mathf.Rad2Deg,0,0);
            var wrist=b[2].TransformPoint(V(side*.051f,-.124f,hero.easy?.286f:.218f));
            ReachPoint(hero,j,wrist,b[2].right*side-b[2].up,1);
            if(hero.easy)hero.easy.Curl(j,.36f);
        }
        if(hero.easy)hero.easy.Drape(hero);
        cuffs.SetPositionAndRotation((b[7].position+b[10].position)*.5f,b[2].rotation*Quaternion.Euler(90,0,0));
        for(int i=0;i<3;i++){
            var rigger=robes[i].GetComponent<Actor>();var bones=rigger.bone;
            float side=i==0?-1:1;
            BasePose(rigger,6-walkTime+i*.48f,1);
            if(i==2){
                robes[i].SetPositionAndRotation(V(-.976f,0,.61f+progress*3.97f),Quaternion.Euler(0,31,0));
                bones[4].localEulerAngles=V(12+Mathf.Sin(t*3)*4,-12,0);
                continue;
            }
            float follow=Ease(ReleaseTime,12.35f,t);
            robes[i].SetPositionAndRotation(V(side*(.646f+.127f*follow),0,2.48f+progress*3.85f+.35f*rise),
                Quaternion.Euler(0,-side*(115-63*rise+25*follow),0));
            float bend=.54f+.35f*dip-.74f*rise+.25f*follow;
            bones[0].localPosition-=Vector3.up*(.129f*bend);
            bones[1].localEulerAngles=V(32*bend,0,0);
            bones[2].localEulerAngles=V(17*bend,0,0);
            bones[4].localEulerAngles=V(12+15*follow,side*13,0);
            for(int j=0;j<2;j++){
                int arm=i==0?8:5;
                var shoulder=Vector3.Lerp(b[arm].position,b[arm+1].position,j==i?.18f:.74f);
                var release=robes[i].position+V(-side*.34f,1.27f-.4f*follow,.4f);
                ReachPoint(rigger,j,Vector3.Lerp(shoulder,release,Ease(11.49f,11.73f,t)),Vector3.down+side*Vector3.right*.48f,1-follow);
            }
        }
        float s=t-HitWater;
        if(s>=0&&!impact){impact=true;SoundCue("lake");}
        heroBody.gameObject.SetActive(s<.32f);
        for(int i=0;i<spray.Length;i++){
            float u=s-(i%8)*.016f,vy=1.01f+(i*37%23)*.155f;
            float y=u*(vy-5.1f*u);
            var p=spray[i];p.gameObject.SetActive(u>=0&&y>0);
            if(!p.gameObject.activeSelf)continue;
            float angle=i*2.4f,radius=.16f+u*(1.1f+i%7*.22f);
            p.position=V(radius*Mathf.Cos(angle),y-.474f,9.24f+radius*Mathf.Sin(angle));
            p.localScale=Vector3.one*(.026f+.096f*(1-Ease(0,.41f,u)))+Vector3.up*(.33f*(1-Ease(.075f,.26f,u)));
            p.localEulerAngles=V(0,90-angle*Mathf.Rad2Deg,-28);
        }
        if(t<10.32f){
            Frame(V(1.65f,1.38f,z-3.76f),V(-.35f,.89f,z+.07f),43);
        }else{
            float pan=Ease(11.21f,13.66f,t);
            Frame(V(5.06f,1.65f+.54f*pan,5.1f+pan*1.85f),V(0,.76f-.88f*pan,6.54f+pan*2.57f),45);
        }
    }
}
