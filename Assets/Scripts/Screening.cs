using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    readonly Dictionary<string,AudioSource> speakers=new Dictionary<string,AudioSource>();
    AudioSource wallVoice;
    int breaksToCall;
    float lastCall;
    void InstallSpeakers(){
        speakers.Clear();breaksToCall=1;lastCall=-30;
        void Speaker(string room,float x,float y,float z,float angle=0){
            var t=Node(world,V(x,y,z),angle);t.name="구내 방송 / "+room;
            B(t,0,0,0,.38f,.255f,.113f,"485052");
            B(t,0,0,.061f,.34f,.214f,.021f,Black);
            for(int i=-4;i<=4;i++)B(t,-.022f,i*.021f,.08f,.251f,.008f,.021f,Steel);
            Disk(t,.136f,.068f,.077f,.018f,.012f,"685dab2");
            var source=t.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;source.spatialBlend=.61f;source.minDistance=3.5f;source.dopplerLevel=0;
            source.rolloffMode=AudioRolloffMode.Linear;source.maxDistance=13;
            speakers[room]=source;
        }
        Speaker("거실",.13f,2.26f,2.58f,90);Speaker("복도",7.4f,2.27f,5.13f);
        Speaker("욕실",2.61f,2.24f,7.13f);Speaker("주방",4.88f,2.26f,7.13f);
        Speaker("다용도실",9.75f,2.25f,7.13f);Speaker("침실",8.67f,2.28f,4.87f,180);
        Speaker("옷방",13.71f,2.26f,.13f);Speaker("다락",8.17f,5.32f,4.87f,180);
        Speaker("지하",9.48f,-.59f,7.13f);
    }
    static readonly string[] protests={"protest","protest1","protest2","protest3","protest4"};
    readonly string[] protestOrder=new string[protests.Length];
    int protestIndex=protests.Length;
    string NextProtest(){
        if(protestIndex==protests.Length){
            string previous=protestOrder[protestIndex-1];
            protests.CopyTo(protestOrder,0);
            for(int i=protestIndex-1;i>0;i--){
                int k=Random.Range(0,i+1);
                (protestOrder[i],protestOrder[k])=(protestOrder[k],protestOrder[i]);
            }
            if(protestOrder[0]==previous){
                int k=Random.Range(1,protestIndex);
                (protestOrder[0],protestOrder[k])=(protestOrder[k],protestOrder[0]);
            }
            protestIndex=0;
        }
        return protestOrder[protestIndex++];
    }
    void Protest(){
        if(r.phase!="play"||Time.unscaledTime-lastCall<3f||voice.isPlaying||(wallVoice&&wallVoice.isPlaying)||!speakers.TryGetValue(Room(),out var speaker))return;
        if(--breaksToCall>0)return;
        breaksToCall=Random.Range(1,3);lastCall=Time.unscaledTime;
        var line=script[NextProtest()];
        wallVoice=speaker;wallVoice.clip=line.clip;wallVoice.volume=cfg.dialog*.0095f;
        wallVoice.PlayDelayed(.28f);
        if(cfg.caption)Tell(line.line,line.clip.length+.52f,true);
    }

    const int RecordingLayer=22;
    const string TapeName="녹음테이프";
    Camera archiveCamera;
    RenderTexture footage,tapeOutput;
    Material tracking;
    Transform archive;
    readonly Actor[] students=new Actor[3];
    readonly Transform[,] recordedHands=new Transform[3,2];
    readonly Transform[] skirts=new Transform[3];
    float tapeTime,tapeNext,tapeSkip;
    int take;
    void InstallVideoDeck(){
        // The wall bracket is independent of the destructible desk underneath.
        var t=PropAt("video","비디오 재생기",8.43f,-1.226f,7.256f,0,84,Steel).transform;
        B(t,0,-.32f,0,1.014f,.049f,.42f,Steel);
        foreach(float x in new[]{-.323f,.323f})B(t,x,-.429f,-.141f,.057f,.22f,.064f,Steel);
        B(t,0,.04f,0,.901f,.569f,.313f,"343638");
        B(t,-.01f,.096f,.158f,.808f,.41f,.036f,Black);
        B(t,-.01f,.096f,.182f,.779f,.384f,.014f,"6345860");
        B(t,-.047f,-.195f,.162f,.477f,.066f,.021f,Black);
        B(t,-.047f,-.205f,.18f,.435f,.011f,.026f,Steel);
        Disk(t,.302f,-.195f,.17f,.063f,.028f,"668d9b4");
        Ink(t,"VIDEO    03",0,.1f,.194f,.081f,"b2e8da");
        for(int k=-3;k<=3;k++)B(t,-.342f,.019f*k-.189f,.176f,.111f,.008f,.011f,Steel);
        Volume(t,Vector3.zero,V(.923f,.63f,.41f));
    }
    void DeckDetail(){
        var t=caseBody;
        Plate(t,0,.435f,0,3.64f,1.84f,.56f,Iron);
        Plate(t,0,.824f,-.307f,3.31f,.75f,.081f,Carbon);
        Stamp(t,"VIDEO   /   03",0,.824f,-.364f,.205f,Enamel);
        Plate(t,-.15f,-.035f,-.318f,2.29f,.362f,.114f,Carbon);
        Plate(t,-.15f,-.035f,-.386f,2.146f,.236f,.035f,"050706");
        Pin(t,1.353f,-.026f,-.36f,.202f,.093f,Jade);
        bool available=r.bag.Contains(TapeName);
        Transform tape=null;
        void Insert(){
            if(!available){Reject();return;}
            inserting=tape;fittedAt=Time.unscaledTime;PuzzleFx("gearSeat");
        }
        Touch(Node(t,V(-.15f,-.035f,-.45f)),2.23f,.42f,0,_=>Insert());
        if(!available){Stamp(t,"녹음테이프",0,-.97f,-.33f,.194f,Enamel);return;}
        tape=DetailItem(t,TapeName,-.15f,-1.09f,6.25f,Insert);
        tape.localEulerAngles=V(-22,0,0);
    }
    void SlideTape(float age){
        float align=Ease(0,.52f,age),slide=Ease(.45f,.83f,age);
        inserting.localPosition=V(-.15f,Mathf.Lerp(-1.09f,-.035f,align),-.58f-.59f*align+1.45f*slide);
        inserting.localEulerAngles=V(-22-68*align,0,0);
    }
    void BeginScreening(){
        Show("screening");PuzzleFx("clack");
        if(wallVoice)wallVoice.Stop();
        tapeTime=tapeSkip=0;tapeNext=.65f;take=-1;
        subtitle="";subTime=pickupTime=0;
        CreateRecording();
    }
    void CreateRecording(){
        archive=Node(null,V(110,0,0));archive.name="연구실 녹화본";
        footage=new RenderTexture(1280,720,24){antiAliasing=2};
        tapeOutput=new RenderTexture(1280,720,0);
        tracking=new Material(Resources.Load<Shader>("CCTV"));
        var mount=V(2.85f,4.05f,4.5f);
        archiveCamera=Node(archive,mount).gameObject.AddComponent<Camera>();
        archiveCamera.transform.localRotation=Quaternion.LookRotation(V(0,.53f,0)-mount);
        archiveCamera.stereoTargetEye=StereoTargetEyeMask.None;archiveCamera.enabled=false;
        archiveCamera.targetTexture=footage;archiveCamera.cullingMask=1<<RecordingLayer;
        archiveCamera.fieldOfView=35;archiveCamera.farClipPlane=14;archiveCamera.aspect=16f/9;
        cam.cullingMask&=~(1<<RecordingLayer);
        B(archive,0,-.07f,0,10,.14f,10,"85857b");
        for(int k=-6;k<=6;k++){
            B(archive,k*.61f,.001f,0,.009f,.002f,9,"57584d");
            B(archive,0,.001f,k*.61f,9,.002f,.009f,"57584d");
        }
        B(archive,0,2.29f,-1.69f,9,4.6f,.15f,"3829080");
        B(archive,-3.065f,2.29f,1.6f,.13f,4.6f,7,"3929c9b");
        B(archive,0,.093f,-1.58f,9,.186f,.045f,Dark);
        B(archive,-2.97f,.093f,1.6f,.045f,.186f,7,Dark);
        var door=Node(archive,V(-2.91f,0,1.41f),90);
        B(door,0,1.08f,0,1.3f,2.16f,.09f,Dark);
        B(door,0,1.04f,.058f,1.19f,2.08f,.056f,Wood);
        B(door,0,1.58f,.103f,.67f,.44f,.025f,Black);
        B(door,-.436f,.93f,.14f,.154f,.039f,.11f,Steel);
        for(int i=0;i<3;i++){
            var box=Node(archive,V(-2.47f,i*.361f,-.91f),6-i*8);
            B(box,0,.18f,0,.76f,.36f,.57f,"947954");
            B(box,0,.181f,0,.097f,.364f,.574f,"bea980");
            B(box,.211f,.17f,.29f,.217f,.114f,.009f,Cream);
        }
        Dial(Node(archive,V(-2.55f,1.97f,-1.5f)),.51f,false);
        B(archive,0,1.653f,-1.536f,4.32f,1.707f,.082f,Dark);
        B(archive,0,1.653f,-1.48f,4.236f,1.633f,.04f,"1d3b36");
        Ink(archive,"302호   /   졸업 작품    방탈출",0,1.916f,-1.431f,.135f,Cream);
        for(int j=-3;j<=3;j++){
            var slip=Node(archive,V(j*.532f,1.506f+.097f*Mathf.Sin(j*4),-1.441f));
            slip.localEulerAngles=V(0,0,8*Mathf.Sin(j*6.81f));
            B(slip,0,0,0,.316f,.407f,.013f,j%2==0?Cream:"b5c2b8");
            for(int k=0;k<6;k++)B(slip,0,.121f-.043f*k,.008f,k%3==0?.192f:.244f,.008f,.004f,"5c5750");
            Disk(slip,0,.164f,.018f,.023f,.012f,Red);
        }
        for(int j=0;j<3;j++){
            var center=j==0?V(1.51f,0,-.49f):j==1?V(-.225f,0,-.65f):V(-.99f,0,1.17f);
            float yaw=j==0?-2:j==1?48:53;
            var mat=Node(archive,center,yaw);
            Shade(mat,j==2?1.46f:.87f,j==2?1.88f:1.09f);
            var actor=students[j]=Figure(mat,Vector3.zero,-1-j).GetComponent<Actor>();
            if(j==2)actor.transform.SetLocalPositionAndRotation(V(0,.187f,.946f),Quaternion.Euler(-90,0,0));
            DressRecording(actor,j);
        }
        foreach(var part in archive.GetComponentsInChildren<Transform>(true))part.gameObject.layer=RecordingLayer;
    }
    void DressRecording(Actor a,int j){
        // Hide the street coat beneath the robe to keep it from pulling through bent knees.
        foreach(var skin in a.GetComponentsInChildren<SkinnedMeshRenderer>())
            if(skin.sharedMesh==skinned[villains[-a.role-1]])skin.enabled=false;
        for(int i=0;i<2;i++){
            a.hands[i].gameObject.SetActive(false);
            var hand=Art(a.transform,"human-hand-model",Vector3.zero,V(.11f,.205f,.09f));
            FitPalm(hand);hand.GetComponent<Renderer>().sharedMaterial=Costume(0);
            if(i==0)hand.localScale=Vector3.Scale(hand.localScale,V(-1,1,1));
            recordedHands[j,i]=hand;
            if(j!=0){
                var lower=a.bone[12+i*3];
                var ankle=a.bone[13+i*3];
                var shin=Ball(lower,0,ankle.localPosition.y*.48f,0,.163f,.51f,.16f,Black);
                shin.GetComponent<Renderer>().sharedMaterial=Costume(0);
                Ball(ankle,0,-.047f,.048f,.143f,.148f,.285f,"191c20");
            }
        }
        if(j==2)return;
        var hem=skirts[j]=Node(a.transform,Vector3.zero);
        var fold=Tailor("Kneeling hem",72,16,(u,v)=>{
            float angle=u*2*Mathf.PI,rad=.34f+.047f*Mathf.Sin(3.14f*v)-.129f*v+.016f*Mathf.Cos(angle*17);
            return V(rad*Mathf.Sin(angle),v*.454f,rad*Mathf.Cos(angle)+.129f*(1-v)-.1f);
        });
        hem.gameObject.AddComponent<MeshFilter>().sharedMesh=fold;
        hem.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Costume(0);
    }
    void StopScreening(){
        if(!archive)return;
        voice.Stop();subTime=0;subtitle="";
        archive.gameObject.SetActive(false);Destroy(archive.gameObject);archive=null;
        if(RenderTexture.active==footage||RenderTexture.active==tapeOutput)RenderTexture.active=null;
        archiveCamera.targetTexture=null;footage.Release();Destroy(footage);
        tapeOutput.Release();Destroy(tapeOutput);Destroy(tracking);
    }
    void AdvanceScreening(float dt){
        tapeTime+=dt;
        tapeSkip=xrSkip||Input.GetKey(KeyCode.Space)?tapeSkip+dt:0;
        if(tapeSkip>=1||tapeTime>=tapeNext&&take==2){
            Show("");r.Mark("watchedTape");Tell("뭐지..?",2.65f,true);Save();return;
        }
        if(tapeTime>=tapeNext)tapeNext=tapeTime+Say("plea"+(++take))+.18f;
    }
    void Sob(Actor a,int j,float time){
        float t=time+j*.63f;
        float plea=take==j?Ease(.15f,.56f,tapeTime+script["plea"+j].clip.length-tapeNext):0;
        float tremor=Mathf.Sin(15*t)*(.5f+.5f*Mathf.Sin(4.75f*t));
        float sway=Mathf.Sin(t*2.1f);
        BasePose(a,t);
        var root=a.transform;var b=a.bone;
        bool lying=j==2,seated=j==1;
        if(lying){
            b[1].localRotation=Quaternion.Euler(1.8f*tremor-1,0,0);
            b[2].localRotation=Quaternion.Euler(2.7f*plea+1.6f*tremor,0,0);
            b[4].localRotation=Quaternion.Euler(4+8*plea+3*tremor,19*sway,2);
        }else{
            if(seated)skirts[j].localScale=V(1.19f,.62f,1.82f);
            else {
                skirts[j].localScale=V(1.09f,.96f,1.22f);
                skirts[j].localPosition=V(0,0,.053f);
            }
            b[0].localPosition=V(.03f*sway,(seated?.206f:a.height*.199f)+.013f*tremor,-.135f);
            b[1].localRotation=Quaternion.Euler((seated?-21:18)+4*sway-9*plea,0,0);
            b[2].localRotation=Quaternion.Euler(18+3.8f*tremor-8*plea,4*sway,2.5f*sway);
            b[4].localRotation=Quaternion.Euler(21+4*tremor-42*plea,8*sway,6*Mathf.Sin(1.5f*t));
        }
        for(int side=0;side<2;side++){
            float sign=side*2-1;
            int leg=11+3*side;
            float bend=seated?(side==0?7:37):0;
            b[leg].localRotation=lying?Quaternion.Euler(0,sign*10,sign*19):
                Quaternion.Euler(seated?-90-bend:-54,sign*(seated?18:8),sign*9);
            b[leg+1].localRotation=Quaternion.Euler(lying?0:seated?2*bend+10:134,0,0);
            b[leg+2].localRotation=Quaternion.Euler(lying?12:seated?4:32,0,0);
            Vector3 target,finger,normal;
            var pole=V(sign*.39f,-1,.27f);
            if(lying){
                target=root.TransformPoint(V(sign*.89f,1.35f+.04f*sway,-.147f+.055f*tremor));
                pole=V(0,-1,-.38f);
                finger=V(sign,.06f,.11f+.14f*sway);
                normal=Vector3.forward;
            }else if(seated&&side==1){
                target=root.TransformPoint(V(.361f,.083f,-.355f));
                finger=V(.66f,-.14f,-.72f);normal=Vector3.down;
            }else{
                var face=b[4].TransformPoint(V(sign*.106f,-.049f+.032f*sway,.115f));
                var begging=root.TransformPoint(V(sign*.133f,.754f+.082f*sway,.643f));
                float lift=plea*(.81f+.19f*Mathf.Sin(1.9f*t+side));
                target=Vector3.Lerp(face,begging,lift);
                finger=Vector3.Slerp(V(-sign*.36f,.93f,-.08f),V(-sign*.52f,.37f,.86f),lift);
                normal=Vector3.Lerp(V(-sign,.02f,-.75f),V(-sign,.94f,-.08f),lift);
            }
            ReachPoint(a,side,target,root.TransformDirection(pole),1);
            var hand=recordedHands[j,side];
            hand.rotation=root.rotation*Quaternion.LookRotation(Vector3.ProjectOnPlane(normal,finger),finger);
            hand.position=b[7+side*3].position-hand.up*.043f;
        }
    }
    void ScreeningView(){
        for(int j=0;j<3;j++)Sob(students[j],j,tapeTime);
        archiveCamera.Render();
        tracking.SetFloat("_Playback",tapeTime);
        Graphics.Blit(footage,tapeOutput,tracking);
        Box(-800,-500,3200,1900,"020304",.96f);
        Box(90,49,1420,799,"ffffff",1,tapeOutput);
        Label("CAM 03     302호    |    02:14:"+((int)tapeTime+32).ToString("00"),131,654,606,48,22,"ffffff",outline:true);
        SkipHint(tapeSkip);
        if(cfg.caption&&take>=0)Label(script["plea"+take].line,142,715,1316,73,30,"ffffff",true,outline:true);
    }
}
