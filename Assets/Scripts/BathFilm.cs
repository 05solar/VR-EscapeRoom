using UnityEngine;

public partial class Spring {
    const int BathLayer=30;
    const float BathImpact=1.42f, BathReturn=2.22f;
    const string BathLine="뭘 봐?!", ReliefLine="휴 개운하다";
    string bathFixture;
    bool washing=>bathFixture=="spray";
    bool atSink=>bathFixture=="tap";
    bool rinsing=>panel=="bathFilm"&&atSink;
    bool bathSpoke,bathWind,bathHit;
    float bathTime;
    int bathPromptFrame;
    Camera bathCam;
    Actor bathActor;
    Transform fist;
    AudioSource bathSpeech;
    AudioClip bathShout,bathSigh;
    Vector3 bathAnchor,sideView;
    Quaternion bathFacing;
    float startYaw;

    void BathChoice(){
        string use=atSink?"손 씻기":washing?"씻기":"변기 사용하기";
        int width=atSink?254:washing?180:330;
        int left=800-(width+8+286)/2;
        Btn(use,left,682,width,76,BeginBathFilm,size:30,textOnly:true);
        Btn(atSink||washing?"물 잠그기":"뚜껑 닫기",left+width+8,682,286,76,CloseFixture,size:30,textOnly:true);
        // Don't let the click that opened the menu choose an action, particularly in VR.
        if(bathPromptFrame==Time.frameCount)pending=null;
        else if(!vr&&Input.GetKeyDown(cfg.use))pending=BeginBathFilm;
    }
    void CloseFixture(){
        if(atSink)tapOn=false;
        else if(washing)running=false;
        else {raised=false;Fx("soft");}
        Show("");
    }
    void PrepareCutaway(){
        bathTime=0;bathHit=bathWind=bathSpoke=false;
        subTime=pickupTime=0;fade=0;
        bathSpeech.Stop();
        if(!bathCam){
            bathCam=Node(null,Vector3.zero).gameObject.AddComponent<Camera>();
            bathCam.enabled=false;bathCam.nearClipPlane=.024f;
            bathCam.stereoTargetEye=StereoTargetEyeMask.None;
            bathCam.clearFlags=CameraClearFlags.SolidColor;bathCam.backgroundColor=cam.backgroundColor;
            cam.cullingMask&=~(1<<BathLayer);
        }
        if(!bathCam.targetTexture)
            bathCam.targetTexture=new RenderTexture(1600,900,24){antiAliasing=2,name="Bathroom cutaway"};
        bathCam.cullingMask=1|(1<<GlassLayer)|(1<<(atSink?2:BathLayer));
    }
    void BeginBathFilm(){
        if(panel!="bath")return;
        Show("bathFilm");
        PrepareCutaway();
        if(atSink){StartHandWash();return;}
        bool home=r.phase=="home";
        Transform prop=(washing?shower:toilet).transform;
        bathAnchor=prop.TransformPoint(V(0,0,washing?.452f:.647f));
        sideView=home?V(2.02f,1.07f,-.49f):washing?V(1.12f,1.08f,11.48f):V(1.99f,1.09f,10.55f);
        bathFacing=Quaternion.LookRotation(Vector3.ProjectOnPlane(sideView-bathAnchor,Vector3.up));
        startYaw=home?(washing?86:-84):washing?77:90;
        var root=Figure(world,bathAnchor,r.hero<0?2:r.hero);
        bathActor=root.GetComponent<Actor>();
        if(!bathActor.easy){
            var wrist=bathActor.bone[10];
            bathActor.hands[1].gameObject.SetActive(false);
            fist=Art(wrist,"closed-fist-hand",Vector3.zero,V(.114f,.143f,.098f));
        }
        foreach(var mesh in root.GetComponentsInChildren<Renderer>(true)){
            mesh.gameObject.layer=BathLayer;
            if(r.hero<0)mesh.sharedMaterial=Silhouette;
        }
        PoseBath(0);
    }
    void SayBath(AudioClip clip){
        bathSpeech.pitch=r.hero==0?.77f:r.hero==1?.84f:r.hero==3?.93f:.89f;
        bathSpeech.volume=cfg.dialog*.01f;
        bathSpeech.clip=clip;bathSpeech.Play();
    }
    void AdvanceBathFilm(float dt){
        bathTime+=dt;
        if(atSink){
            if(bathTime>=WashDuration)FinishBathFilm();
            return;
        }
        if(!bathSpoke&&bathTime>=.62f){bathSpoke=true;SayBath(bathShout);}
        if(!bathWind&&bathTime>=1.13f){bathWind=true;Fx("wind");}
        if(!bathHit&&bathTime>=BathImpact){
            bathHit=true;Fx("soft");Fx("wood");
            if(washing)running=false;
            else {flushAge=0;Fx("flush");raised=false;}
        }
        if(bathTime>=BathReturn){FinishBathFilm();return;}
        if(!bathHit)PoseBath(bathTime);
    }
    void ClearBathFilm(){
        if(atSink)ClearHandWash();
        bathSpeech.Stop();
        if(bathActor){bathActor.gameObject.SetActive(false);Destroy(bathActor.gameObject);bathActor=null;}
        if(bathCam&&bathCam.targetTexture){
            var rt=bathCam.targetTexture;bathCam.targetTexture=null;rt.Release();Destroy(rt);
        }
    }
    void FinishBathFilm(){
        if(!bathHit){CloseFixture();return;}
        Show("");fade=.36f;
        SayBath(bathSigh);Tell(ReliefLine,2.32f);
    }
    void BathScreen(){
        // A fixed cinema screen also keeps the VR user's head tracking independent of the shot.
        Box(-900,-650,3400,2200,"000000");
        if(!atSink&&bathTime>=BathImpact)return;
        Box(0,0,1600,900,"ffffff",1,bathCam.targetTexture);
        if(bathSpoke){
            Label(BathLine,657,744,286,72,37,"ffffff",true,outline:true);
        }
    }
    void RenderBathFilm(){
        bool visible=canvas.enabled;
        if(vr)canvas.enabled=false;
        try{
            if(atSink||r.phase=="home"||panel=="meal"&&mealTime>5)ReflectBathShot(bathCam.transform.position);
            bathCam.Render();
        }
        finally{if(vr)canvas.enabled=visible;}
    }
    Vector3 BathKnuckles()=>bathActor.easy?bathActor.easy.Knuckles(1):fist.TransformPoint(V(0,1.38f,.2f));
    void PoseBath(float t){
        var a=bathActor;var bones=a.bone;
        float glance=Ease(.23f,.61f,t),turn=Ease(.39f,.93f,t);
        float coil=Ease(.70f,1.105f,t),punch=Ease(1.08f,1.395f,t);
        float step=Ease(.65f,1.34f,t),push=Ease(.69f,1.408f,t);
        var forward=bathFacing*Vector3.forward;
        var right=bathFacing*Vector3.right;
        var root=a.transform;
        root.SetPositionAndRotation(bathAnchor+forward*(.197f*step),
            bathFacing*Quaternion.Euler(0,startYaw*(1-turn)+12*turn-16*punch,0));
        BasePose(a,t);
        bones[0].localPosition-=Vector3.up*(.055f*coil+.022f*Mathf.Sin(Mathf.PI*step));
        float twist=14*coil-37*punch;
        bones[1].localRotation*=Quaternion.Euler(5*turn+6*punch,.52f*twist,0);
        bones[2].localRotation*=Quaternion.Euler(3*turn,.48f*twist,-4*punch);
        bones[4].localRotation*=Quaternion.Euler(9*turn-13*punch+4*Mathf.Sin(12*t)*coil,
            Mathf.Clamp(-startYaw*(glance-turn)-12*turn+16*punch-twist,-62,62),-6*glance);
        float stride=Mathf.Sin(Mathf.PI*step);
        bones[11].localRotation*=Quaternion.Euler(-22*stride-12*turn,0,-5*turn);
        bones[12].localRotation*=Quaternion.Euler(34*stride+15*turn,0,0);
        bones[14].localRotation*=Quaternion.Euler(-7*turn,0,7*turn);
        bones[15].localRotation*=Quaternion.Euler(17*turn,0,0);
        var shoulder=bones[8];var elbow=bones[9];var wrist=bones[10];
        float length=Vector3.Distance(shoulder.position,elbow.position)+Vector3.Distance(elbow.position,wrist.position);
        var guard=shoulder.position+forward*.249f+Vector3.down*.122f-right*.031f;
        var draw=shoulder.position+forward*.125f+Vector3.down*.151f+right*.057f;
        var trajectory=(forward+Vector3.up*.092f).normalized;
        var end=shoulder.position+trajectory*(length-.004f);
        var aim=Vector3.Lerp(Vector3.Lerp(guard,draw,coil),end,punch);
        ReachPoint(a,1,aim,right*.84f-Vector3.up,Ease(.32f,.83f,t));
        ReachPoint(a,0,bones[5].position+forward*.194f+right*.14f-Vector3.up*(.237f+.14f*punch),
            -right-Vector3.up,Ease(.46f,.91f,t));
        var axis=(wrist.position-elbow.position).normalized;
        if(a.easy){
            a.easy.Curl(1,Ease(.35f,.84f,t));a.easy.Curl(0,.61f*turn);a.easy.Drape(a);
            wrist.rotation=Quaternion.Slerp(wrist.rotation,Quaternion.FromToRotation(Vector3.right,trajectory),Ease(.92f,1.33f,t));
        }else{
            // The cuff extends up the wrist toward the elbow. Only the knuckles go forward.
            var up=Vector3.Slerp(root.forward,-Vector3.up,Ease(.38f,.87f,t)*.84f);
            wrist.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(up,axis).normalized,-axis);
            var closed=Quaternion.Slerp(Quaternion.LookRotation(root.forward,axis),Quaternion.LookRotation(-Vector3.up,trajectory),Ease(.62f,1.255f,t));
            fist.SetPositionAndRotation(wrist.position+closed*V(-.003f,-.009f,.026f),closed);
        }
        float head=a.height*.88f;
        var mid=root.position+Vector3.up*Mathf.Lerp(a.height*.51f,head,Ease(.48f,1.08f,t));
        var knuckles=BathKnuckles();
        var lens=end+(knuckles-wrist.position)+trajectory*(a.easy?.155f:.119f);
        var cameraPos=Vector3.Lerp(sideView,lens,push);
        var target=Vector3.Lerp(mid,knuckles,Ease(1.03f,1.333f,t));
        bathCam.transform.SetPositionAndRotation(cameraPos,Quaternion.LookRotation(target-cameraPos));
        float wide=2*Mathf.Atan(a.height*.617f/Vector3.Distance(sideView,bathAnchor+Vector3.up*(a.height*.51f)))*Mathf.Rad2Deg;
        bathCam.fieldOfView=Mathf.Lerp(wide,48,Ease(.42f,1.205f,t));
    }
}

