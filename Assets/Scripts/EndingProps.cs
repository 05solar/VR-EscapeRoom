using UnityEngine;

public partial class Spring {
    Transform precinct,transport,reportWindow;
    readonly Transform[] tailDoors=new Transform[2],beacons=new Transform[2];
    readonly Actor[] suspects=new Actor[3],officers=new Actor[2];
    bool reporting;
    int escortStep=-1;
    void BuildArrest(){
        precinct=Node(world,V(96,0,0));
        B(precinct,0,-.06f,0,43,.12f,23,Asphalt);
        for(int i=-6;i<=7;i++){
            B(precinct,1.65f*i,.006f,3.25f,.94f,.01f,.09f,"d6cdac");
            Art(precinct,"tall-green-pine-tree",V(1.7f*i,-.34f,-5.4f+.66f*Mathf.Cos(i)),V(0,6+i%4*.42f,0),151*i);
            B(precinct,1.65f*i,.21f,-3.48f,.09f,1.13f,.09f,Steel);
        }
        for(int i=-7;i<8;i++){
            Art(precinct,"old-oak-tree",V(i*2.19f,-.62f,-9.44f),V(0,8.8f+i%4,0),i*34);
            Art(precinct,"sword-fern-plant",V(i*1.91f,-.27f,-4.3f),V(0,1.13f,0),i*70);
        }
        B(precinct,0,.52f,-3.48f,25,.22f,.084f,"69747a");
        for(int j=0;j<2;j++){
            var a=officers[j]=Figure(precinct,Vector3.zero,2+j).GetComponent<Actor>();
            var block=new MaterialPropertyBlock();block.SetFloat("_Role",6.5f);
            foreach(var skin in a.GetComponentsInChildren<SkinnedMeshRenderer>())skin.SetPropertyBlock(block);
            var hat=Node(a.bone[4],V(0,.185f,.01f));
            Ball(hat,0,0,0,.277f,.165f,.29f,"101e32");
            Ball(hat,0,-.043f,.132f,.26f,.024f,.22f,"182430");
            Disk(hat,0,.012f,.143f,.042f,.013f,Gold);
            var vest=Node(a.bone[2],Vector3.zero);
            B(vest,0,.035f,-.159f,.274f,.119f,.02f,"142139");
            var patch=Node(vest,V(0,.035f,-.171f),180);Ink(patch,"경 찰",0,0,0,.067f,White);
            Shade(a.transform,.46f,.59f);
        }
        for(int i=0;i<3;i++){
            var a=suspects[i]=Figure(precinct,Vector3.zero,-1-i).GetComponent<Actor>();
            Shade(a.transform,.5f,.6f);
            for(int j=0;j<2;j++)Rod(a.bone[7+3*j],0,0,0,.117f,.045f,"a1b6bd");
        }
        transport=Node(precinct,V(2.31f,0,0),90);
        var van=Art(transport,"compact-cargo-van",Vector3.zero,V(2.25f,2.12f,4.62f));
        var paint=new MaterialPropertyBlock();paint.SetColor("_Color",new Color(1.21f,1.29f,1.37f));
        van.GetComponent<Renderer>().SetPropertyBlock(paint);
        Shade(transport,2.09f,4.55f);
        B(transport,0,2.127f,.98f,1.36f,.084f,.373f,Black);
        B(transport,0,.24f,-2.501f,1.69f,.091f,.44f,Steel);
        B(transport,0,1.13f,-2.329f,1.76f,1.646f,.041f,"0c1218");
        B(transport,0,1.88f,-2.37f,.72f,.031f,.024f,Lamp);
        for(int j=0;j<2;j++){
            int k=j*2-1;
            beacons[j]=B(transport,k*.33f,2.233f,.982f,.632f,.154f,.313f,j==0?"6fc2123":"62662ff");
            var side=Node(transport,V(k*1.102f,1.116f,-.556f),k*90);
            B(side,0,0,0,2.92f,.637f,.053f,"173972");
            B(side,0,-.269f,.036f,2.92f,.054f,.028f,"eed12f");
            Ink(side,"경 찰     POLICE    112",0,.031f,.047f,.229f,White);
            var door=tailDoors[j]=Node(transport,V(k*.907f,1.151f,-2.386f));
            B(door,-k*.453f,0,0,.902f,1.644f,.086f,"e0e6eb");
            B(door,-k*.453f,.333f,-.054f,.748f,.687f,.062f,"152434");
            B(door,-k*.453f,-.35f,-.054f,.905f,.387f,.044f,"164591");
            var badge=Node(door,V(-k*.453f,-.351f,-.086f),180);
            Ink(badge,j==0?"112":"경찰",0,0,0,.214f,White);
            B(door,-k*.453f,-.326f,.054f,.762f,.78f,.049f,"667681");
            B(door,-k*.453f,.33f,.054f,.737f,.641f,.052f,"203344");
        }
    }
    void ArrestShot(float t,Camera lens,bool onTV){
        float drive=Mathf.Max(0,t-5.65f);
        transport.localPosition=V(2.31f+drive*drive*1.52f,0,0);
        Shader.SetGlobalVector("_Siren",new Vector4(transport.position.x+.85f,2.25f,transport.position.z,Mathf.Sin(t*18.85f)));
        for(int i=0;i<3;i++){
            var a=suspects[i];
            float x=-2.14f-i*1.085f+t*1.088f;
            a.gameObject.SetActive(x<.055f);
            if(!a.gameObject.activeSelf)continue;
            a.transform.localPosition=V(x,.26f*Ease(-.74f,-.16f,x),-.08f);
            a.transform.localRotation=Quaternion.Euler(0,90,0);
            WalkingHero(a,t,t*1.96f+i*.69f,.555f);
            a.bone[2].localRotation*=Quaternion.Euler(9+27*Ease(-1.42f,-.24f,x),0,0);
            a.bone[4].localRotation*=Quaternion.Euler(23,4*Mathf.Sin(t*2+i),0);
            for(int j=0;j<2;j++)ReachPoint(a,j,a.transform.TransformPoint(V((j*2-1)*.065f,1.014f,.298f)),Vector3.down,1);
        }
        for(int j=0;j<2;j++){
            float close=Ease(4.08f+.31f*j,4.99f+.31f*j,t);
            tailDoors[j].localEulerAngles=V(0,(1-j*2)*153*(1-close),0);
            bool lit=(int)(t*6)%2==j;
            beacons[j].GetComponent<Renderer>().sharedMaterial=Mat(j==0?lit?"6ff2521":"6501014":lit?"62383ff":"6101856");
            var a=officers[j];
            float travel=j==0?Mathf.Min(t,3.32f):0;
            a.transform.localPosition=V(j==0?-4.37f+1.088f*travel:-.64f,0,(j==0?1:-1)*(1.05f+.48f*Ease(3.23f,4.12f,t)));
            a.transform.localRotation=Quaternion.Euler(0,j==0?90+41*Ease(3,4,t):41,0);
            WalkingHero(a,t,travel*1.96f,.555f,j==0?1-Ease(3,3.4f,t):0);
            a.bone[4].localRotation*=Quaternion.Euler(6,(j==0?24:0)-drive*13,0);
            var side=j==0?1:0;
            Vector3 target=tailDoors[j].TransformPoint(V((j==0?1:-1)*.46f,0,0));
            if(j==0&&t<3.64f)target=suspects[2].bone[8].position;
            ReachPoint(a,side,target,Vector3.down,(1-Ease(4.82f+j*.3f,5.26f+j*.3f,t))*(j==0?1:Ease(3.77f,4.46f,t)));
        }
        if(!onTV){
            int step=t<4?(int)(t*2.42f):t<5.07f?10:t<5.35f?11:12;
            if(step>escortStep){
                escortStep=step;
                if(step<10)cinemaSound.PlayOneShot(sounds[Footfall("road")],.19f);
                if(step==11||step==12)SoundCue("door");
            }
        }
        var origin=precinct.position;
        float slide=Ease(0,4.3f,t);
        var at=V(-1.39f+slide*2.44f+drive*drive*.89f,1.19f,0);
        var from=onTV?V(-5.41f+slide*2.28f,1.78f,5.87f):t<4.02f?V(-.51f-3.43f*slide,1.53f,5.74f):V(-3.65f,1.25f,3.97f);
        lens.transform.SetPositionAndRotation(origin+from,Quaternion.LookRotation(at-from));
        lens.fieldOfView=onTV?34:t<4.02f?35:39;
    }
    void ClosingReport(float time){
        if(!reporting){
            LeaveBooth();ClearRuins();ClearFeed();
            BuildWorld("home");reporting=true;
            BuildArrest();
            bedroomPanel.gameObject.SetActive(true);
            NewsStudio(true);headline.text="밀실 납치범 3명 검거";
            reportWindow=LivePanel(newsSet,V(0,1.554f,.281f),1.526f);
            reportWindow.gameObject.layer=StudioLayer;
            articulation=0;SoundCue("remote");
        }
        float at=r.Demolition?DemolitionLength:ArrestEnd;
        Cue(6,at+.42f,"arrestNews");Cue(7,at+5.07f,r.Demolition?"blastReport":"arrestReport");
        bool footage=time>=4.13f;
        reportWindow.gameObject.SetActive(footage);
        if(footage){
            ArrestShot((time-4.13f)*1.085f,relay,true);relay.Render();newsCamera.Render();
        }else AnimateNews(time);
        var center=bedroomPanel.position;
        float zoom=Ease(.08f,5.18f,time);
        Frame(center+V(-1.81f+.609f*zoom,.156f-.111f*zoom,-.39f+.39f*zoom),center-Vector3.up*.04f,44);
        fade=.39f*(1-Ease(0,.48f,time)+Ease(ReportTime-.72f,ReportTime,time));
    }
}
