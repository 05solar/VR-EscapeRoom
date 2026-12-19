using UnityEngine;

public partial class Spring {
    const float PowerOn=2.7f,NewsLead=3.25f/1.1f; // Match the pitch-preserving tempo edit of newsIntro.wav.
    static readonly string[] Bulletin={"news0","news1","news2","news3","news4","news5"};
    static readonly string[] Headlines={"시민 무작위 납치 잇따라","경찰, 실종 피해자 수색 중","늦은 밤 외출 자제 당부"};
    Transform bedroomPanel,remote,newsSet;
    Actor viewer;
    Camera newsCamera;
    RenderTexture newsFeed;
    TextMesh headline;
    Mesh anchorMesh;
    Vector3[] anchorRest,anchorPose;
    Material newsMonitor,newsBackground;
    bool replayNews;
    float reactionAt;
    string HomeObjective=>r.hero<0?"화장실로 가서 거울을 확인하기":"편의점 가서 컵라면 사오기";

    void BedroomTV(){
        var tv=PropAt("bedroomTV","TV 켜기",3.19f,.78f,2.56f,-90);
        var t=tv.transform;
        Volume(t,V(0,.48f,0),V(1.34f,.8f,.106f));
        B(t,0,.48f,0,1.344f,.779f,.07f,"171d21");
        B(t,0,.48f,.036f,1.293f,.727f,.006f,"081017");
        B(t,0,.103f,.038f,.081f,.006f,.005f,"a4adb3");
        B(t,.592f,.102f,.04f,.012f,.005f,.004f,"6e95236");
        foreach(int s in new[]{-1,1}){
            B(t,.46f*s,.067f,0,.028f,.116f,.044f,Black);
            B(t,.46f*s,.012f,0,.048f,.024f,.253f,Black);
        }
        bedroomPanel=Shape(t,V(0,.48f,.041f),V(1.292f,.727f,1),Black,PrimitiveType.Quad,false);
        bedroomPanel.localEulerAngles=V(0,180,0);
        bedroomPanel.gameObject.SetActive(false);
    }
    void BeginNews(bool replay=false){
        replayNews=replay;
        if(!replay)r=new Run();
        r.phase="news";ResetView();
        if(!replay){BuildStage();r.pos=activeLevel.entry.position;r.yaw=activeLevel.entry.eulerAngles.y;}
        player.enabled=false;EnableScreen();
        if(!replay){
            viewer=Figure(world,V(1.47f,0,2.62f),2).GetComponent<Actor>();
            foreach(var part in viewer.GetComponentsInChildren<Renderer>(true))part.sharedMaterial=Silhouette;
            remote=Node(viewer.transform,Vector3.zero);
            B(remote,0,0,.055f,.051f,.021f,.183f,Black);
            B(remote,.012f,.012f,.126f,.013f,.006f,.014f,Red);
            for(int j=0;j<4;j++)B(remote,0,.012f,.093f-j*.02f,.034f,.005f,.008f,Steel);
        }
        NewsStudio();
        reactionAt=-1;nextLine=PowerOn+NewsLead;articulation=0;
        if(replay)elapsed=PowerOn;
        NewsFilm(elapsed);
    }
    void FinishNews(){
        bedroomPanel.gameObject.SetActive(false);
        if(viewer){viewer.gameObject.SetActive(false);Destroy(viewer.gameObject);viewer=null;}
        newsSet.gameObject.SetActive(false);Destroy(newsSet.gameObject);
        r.phase="home";ResetView();Place(r.pos,r.yaw,r.pitch);
        if(!replayNews)Say("bathroom");
    }
    void NewsFilm(float time){
        if(!replayNews)ViewerPose(time);
        if(time>=PowerOn&&reactionAt<0&&!bedroomPanel.gameObject.activeSelf){
            Fx("remote");bedroomPanel.gameObject.SetActive(true);
            // Start the report on the jingle's quiet tail, even if power-on was a frame late.
            if(cfg.bgm>0)cinemaSound.PlayOneShot(sounds["newsIntro"],cfg.bgm*.0056f);
            nextLine=time+NewsLead;
        }
        if(time>=nextLine){
            if(subIndex+1<Bulletin.Length){
                int index=++subIndex;
                nextLine=time+Say(Bulletin[index])+(index%2==1?.1f:0);
                headline.text=Headlines[index/2];
            }else if(replayNews||reactionAt>=0){FinishNews();return;}
            else{
                reactionAt=time;
                nextLine=time+Say("reaction")+.75f;
            }
        }
        if(bedroomPanel.gameObject.activeSelf)AnimateNews(time);
        if(time<3.04f&&!replayNews){
            float k=Ease(.2f,2.95f,time);
            Frame(V(2.28f+.14f*k,1.39f,.31f),V(1.32f+.39f*k,.83f+.27f*k,2.52f),49);
        }else if(reactionAt<0){
            float zoom=Ease(3.03f,PowerOn+NewsLead,time);
            // Frame the actual television, leaving room below its bezel for dialogue.
            var panel=bedroomPanel.position;
            var from=panel+Vector3.left*Mathf.Lerp(1.55f,1.29f,zoom)+Vector3.up*Mathf.Lerp(.09f,.025f,zoom);
            Frame(from,panel-Vector3.up*.058f,43.5f);
        }else{
            float k=Ease(0,2.8f,time-reactionAt);
            Frame(V(2.82f,1.32f,.98f+.21f*k),V(1.52f,1.124f,2.62f),43);
            fade=.388f*Ease(nextLine-.58f,nextLine,time);
        }
    }
    void ViewerPose(float time){
        var a=viewer;var b=a.bone;BasePose(a,time);
        float sit=Ease(.38f,1.99f,time);
        float reach=Ease(1.84f,2.56f,time)*(1-Ease(2.83f,3.66f,time));
        float sigh=reactionAt<0?0:Ease(0,1.9f,time-reactionAt);
        a.transform.localEulerAngles=V(0,90,0);
        b[0].localPosition=V(0,.668f,0);
        float angle=-82+81*sit;
        b[0].localEulerAngles=V(angle,0,0);
        b[1].localEulerAngles=V(5+10*Mathf.Sin(sit*Mathf.PI)+sigh*6,0,0);
        b[2].localEulerAngles=V(2+Mathf.Sin(time*1.74f)*1.25f,-5*reach,0);
        b[4].localEulerAngles=V(9-6*sit+sigh*9,3*Mathf.Sin(time*.95f)+10*sigh*Mathf.Sin(time*5),-4*sigh);
        for(int i=0;i<2;i++){
            float side=i==0?-1:1;int k=11+3*i;
            b[k].localEulerAngles=V(-88-angle,side*6,0);
            b[k+1].localEulerAngles=V(88,0,0);
            var wrist=Vector3.Lerp(V(side*.292f,.651f,-.25f),V(side*.184f,.779f,.245f),sit);
            if(i==1)wrist+=V(-.035f,.41f,.22f)*reach;
            ReachPoint(a,i,a.transform.TransformPoint(wrist),Vector3.down+side*a.transform.right,1);
        }
        // The remote and the palm follow the same wrist, even at full extension.
        var hold=a.transform.rotation*Quaternion.Euler(-5-8*reach,-12+11*reach,8);
        var forward=hold*Vector3.forward;
        var palm=a.hands[1];
        palm.SetPositionAndRotation(b[10].position-forward*.04f,Quaternion.LookRotation(hold*Vector3.up,forward));
        remote.SetPositionAndRotation(b[10].position+hold*V(0,.022f,.071f),hold*Quaternion.Euler(4-4*reach,0,0));
        a.hands[0].SetPositionAndRotation(b[7].position-a.transform.forward*.04f,
            Quaternion.LookRotation(Vector3.down,a.transform.forward));
    }
    void NewsStudio(bool closing=false){
        if(!newsFeed){
            newsFeed=new RenderTexture(1920,1080,24){antiAliasing=2,name="Evening bulletin"};
            newsMonitor=new Material(Resources.Load<Shader>("CRT")){mainTexture=newsFeed};
            newsBackground=new Material(Resources.Load<Shader>("NewsWall"));
        }
        cam.cullingMask&=~(1<<StudioLayer);
        bedroomPanel.GetComponent<Renderer>().sharedMaterial=newsMonitor;
        newsSet=Node(world,V(51,0,0));newsSet.name="Evening news";
        newsCamera=Node(newsSet,V(0,1.554f,2),180).gameObject.AddComponent<Camera>();
        newsCamera.enabled=false;newsCamera.stereoTargetEye=StereoTargetEyeMask.None;
        newsCamera.orthographic=true;newsCamera.orthographicSize=.427f;
        newsCamera.targetTexture=newsFeed;newsCamera.cullingMask=1<<StudioLayer;
        newsCamera.nearClipPlane=.1f;newsCamera.farClipPlane=4;
        var set=Shape(newsSet,V(0,1.58f,-.42f),V(5.8f,3.28f,1),Black,PrimitiveType.Quad,false);
        set.localEulerAngles=V(0,180,0);set.GetComponent<Renderer>().sharedMaterial=newsBackground;
        var anchor=Art(newsSet,"woman-in-business-suit",V(-.205f,0,0),V(0,1.906f,0));
        var filter=anchor.GetComponent<MeshFilter>();
        if(!anchorMesh){
            anchorMesh=Instantiate(filter.sharedMesh);anchorMesh.MarkDynamic();
            anchorRest=anchorMesh.vertices;anchorPose=(Vector3[])anchorRest.Clone();
        }
        filter.sharedMesh=anchorMesh;
        B(newsSet,.503f,1.885f,.32f,.217f,.067f,.01f,"6d11a36");
        Ink(newsSet,closing?"NEWS 24":"●  LIVE",.503f,1.885f,.34f,.04f,White);
        if(!closing)Ink(newsSet,"NEWS  24",.371f,1.602f,.33f,.071f,White);
        if(!closing)B(newsSet,.37f,1.55f,.322f,.328f,.005f,.006f,"669dfff");
        B(newsSet,0,1.312f,.32f,1.314f,.138f,.01f,"6eef4fd");
        B(newsSet,.565f,1.312f,.333f,.184f,.138f,.01f,"6b6122f");
        Ink(newsSet,"속보",.565f,1.312f,.35f,.061f,White);
        headline=Ink(newsSet,Headlines[0],-.082f,1.312f,.35f,.062f,"0f213b");
        B(newsSet,0,1.231f,.323f,1.314f,.024f,.01f,"62276bf");
        foreach(var tr in newsSet.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=StudioLayer;
    }
    void AnimateNews(float time){
        FollowSpeech();
        var nod=Quaternion.Euler(1.9f*Mathf.Sin(2.26f*time)+1.4f*articulation,3.7f*Mathf.Sin(.94f*time),Mathf.Sin(1.7f*time));
        var neck=V(0,1.596f,0);
        for(int j=0;j<anchorRest.Length;j++){
            var p=anchorRest[j];if(p.y<1.24f)continue;
            float jaw=Ease(.052f,.093f,p.z)*(1-Ease(.022f,.064f,Mathf.Abs(p.x)))*(1-Ease(1.686f,1.712f,p.y));
            p.y-=jaw*articulation*.009f;
            p=Vector3.Lerp(p,neck+nod*(p-neck),Ease(1.516f,1.677f,p.y));
            p.y+=.004f*Ease(1.24f,1.53f,p.y)*Mathf.Sin(time*2.2f);
            anchorPose[j]=p;
        }
        anchorMesh.vertices=anchorPose;
        newsCamera.Render();
    }
    void DisposeNews(){
        if(newsFeed)newsFeed.Release();
        foreach(var asset in new Object[]{newsFeed,newsMonitor,newsBackground,anchorMesh})if(asset)Destroy(asset);
    }
}
