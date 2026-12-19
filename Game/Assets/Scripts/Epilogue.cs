using UnityEngine;

public partial class Spring {
    const float RunEnd=8f,DispatchEnd=RunEnd+7.9f,ArrestEnd=DispatchEnd+7.5f;
    const float ReportTime=11.1f;
    static float FilmLength(Run run)=>run.result=="시간 초과"?FailureLength:run.Demolition?DemolitionLength+ReportTime:
        run.bag.Contains(TapeName)||run.Done(11)?ArrestEnd+ReportTime:RunEnd;
    float SuccessLength=>FilmLength(r);
    static bool EndingVoice(string key)=>key.StartsWith("callHelp")||key.StartsWith("callWhere")||key=="cheer"||key=="graduate"||key=="arrestNews"||key=="arrestReport"||key=="blastReport";
    Transform stage,actionProp,detailProp;
    void Angle(Vector3 from,Vector3 to,float fov)=>Frame(stage.position+from,stage.position+to,fov);
    void ClearFinale(){
        ClearFeed();
        if(precinct){precinct.gameObject.SetActive(false);Destroy(precinct.gameObject);}
        Shader.SetGlobalVector("_Siren",Vector4.zero);
        if(stage)Destroy(stage.gameObject);
        if(controlRoom)Destroy(controlRoom.gameObject);
        if(reporting&&newsSet){newsSet.gameObject.SetActive(false);Destroy(newsSet.gameObject);}
        if(reporting&&bedroomPanel)bedroomPanel.gameObject.SetActive(false);
        transport=precinct=reportWindow=null;
        reporting=false;receiverHand=null;stage=actionProp=detailProp=controlRoom=exitGate=null;
        runStep=-1;escortStep=-1;exitSound=false;
    }
    void Success(float t){
        if(r.Demolition){
            if(t<DemolitionLength)DemolitionShot(t);
            else ClosingReport(t-DemolitionLength);
            return;
        }
        if(t<RunEnd){
            EscapeShot(t);return;
        }
        if(!HasRecording)return;
        if(t<DispatchEnd){
            LeaveBooth();
            Emergency(t-RunEnd);
            Cue(2,RunEnd+.38f,"callHelp"+r.hero);Cue(3,RunEnd+3.73f,"callWhere"+r.hero);
            fade=.4f*(1-Ease(0,.39f,t-RunEnd)+Ease(DispatchEnd-.44f,DispatchEnd,t));
        }else if(t<ArrestEnd){
            if(!transport){
                LeaveBooth();
                if(stage)stage.gameObject.SetActive(false);
                heroBody.gameObject.SetActive(false);
                BuildArrest();
            }
            ArrestShot(t-DispatchEnd,ShotCamera,false);
            fade=.4f*(1-Ease(DispatchEnd,DispatchEnd+.45f,t)+Ease(ArrestEnd-.56f,ArrestEnd,t));
        }else ClosingReport(t-ArrestEnd);
    }
    Actor Survivor(Vector3 at,float yaw,float t,float look=0,float nod=0){
        heroBody.gameObject.SetActive(true);
        heroBody.SetPositionAndRotation(stage.position+at,Quaternion.Euler(0,yaw,0));
        var a=heroBody.GetComponent<Actor>();BasePose(a,t);
        for(int j=0;j<2;j++){
            if(a.easy){a.easy.Curl(j,0);continue;}
            a.hands[j].localRotation=Quaternion.LookRotation((1-j*2)*Vector3.right,Vector3.down);
            a.hands[j].localPosition=V(0,.037f,.003f);
        }
        a.bone[4].localRotation*=Quaternion.Euler(nod+1.7f*Mathf.Sin(t*2),look+2*Mathf.Sin(t),0);
        return a;
    }
    Transform receiverHand;
    void HoldReceiver(Actor a){
        var center=actionProp.TransformPoint(V(0,-.1f,0));
        var up=actionProp.up;
        var aim=Vector3.ProjectOnPlane(a.transform.TransformDirection(V(.85f,.39f,.35f)),up).normalized;
        var pole=a.transform.TransformDirection(V(-.25f,-1,.88f));
        if(a.easy){
            var rot=Quaternion.LookRotation(up,-aim)*Quaternion.Euler(0,0,-12);
            ReachPoint(a,0,center-rot*GripLocal(-1),pole,1);
            a.hands[0].rotation=rot;
            a.easy.Curl(0,1,true);
            return;
        }
        if(!receiverHand){
            a.hands[0].gameObject.SetActive(false);
            var mount=Node(actionProp,Vector3.zero);
            mount.localScale=V(-1,1,1);
            receiverHand=Art(mount,"hand-gripping-pose",Vector3.zero,V(.107f,.172f,.088f));
            FitGrip(receiverHand);
            var tilt=Quaternion.Euler(-9,0,0);
            receiverHand.localPosition=tilt*V(-.006f,.003f,-.107f);
            receiverHand.localRotation=tilt*Quaternion.LookRotation(Vector3.left,Vector3.forward);
        }
        receiverHand.parent.SetPositionAndRotation(center,Quaternion.LookRotation(aim,up));
        ReachPoint(a,0,receiverHand.TransformPoint(V(.04f,.46f,-.178f)),pole,1);
    }
    void BusStop(){
        // The same lit phone is visible at the end of the path and in the next shot.
        stage=Node(world,V(-2.07f,.014f,14.44f));
        B(stage,0,-.054f,.64f,3.04f,.11f,2.69f,Asphalt);
        Art(stage,"wooden-park-bench",V(-1.56f,.01f,.08f),V(1.45f,.95f,.57f));
        B(stage,0,2.27f,0,1.41f,.25f,1.1f,Red);Ink(stage,"공 중 전 화",0,2.27f,.565f,.127f);
        foreach(int k in new[]{-1,1})B(stage,k*.62f,1.08f,.47f,.084f,2.16f,.084f,Red);
        B(stage,0,1.12f,-.45f,1.25f,2.22f,.1f,Green);B(stage,0,1.01f,.02f,1.22f,.07f,.98f,Wood);
        B(stage,0,1.52f,0,.64f,.82f,.45f,Steel);B(stage,.19f,1.52f,.25f,.12f,.32f,.052f,Black);
        for(int i=0;i<12;i++)Disk(stage,-.2f+i%3*.093f,1.43f+i/3*.093f,.244f,.065f,.046f,Ivory);
        B(stage,0,2.09f,.24f,1.13f,.062f,.55f,Neon);
        Rod(stage,1.25f,1.18f,.01f,.06f,2.36f,Steel);
        B(stage,1.25f,1.9f,.01f,.78f,.58f,.05f,Green);
        Ink(stage,"산림공원 입구\n정류장  04163",1.25f,1.91f,.045f,.091f,White);
        actionProp=Node(stage,Vector3.zero);
        B(actionProp,0,-.065f,0,.044f,.216f,.048f,Black);
        foreach(float y in new[]{.041f,-.17f})Ball(actionProp,.016f,y,0,.078f,.081f,.092f,Dark);
        detailProp=Node(stage,Vector3.zero);
        for(int i=0;i<12;i++)Rod(detailProp,0,0,0,.011f,.1f,Black);
        actionProp.localPosition=V(.19f,1.58f,.29f);
    }
    void Emergency(float t){
        float glance=Ease(1.58f,3.25f,t)-Ease(4,5.6f,t);
        var a=Survivor(V(-.245f,0,.955f),148,t,-16*glance,8-10*glance);
        var head=a.bone[4];
        float raise=Ease(.03f,.48f,t);
        actionProp.SetPositionAndRotation(head.TransformPoint(V(-.127f,a.role==1?-.003f:.051f,.072f))+V(.08f,-.19f,-.1f)*(1-raise),
            head.rotation*Quaternion.Euler(-32,-12,-4));
        HoldReceiver(a);
        ReachPoint(a,1,stage.position+V(-.37f,1.08f,.455f),Vector3.down,.94f);
        var last=stage.position+V(.19f,1.36f,.27f);
        var end=actionProp.TransformPoint(V(0,-.18f,0));var anchor=last;
        for(int i=0;i<12;i++){
            float u=(i+1)/12f;
            var p=Vector3.Lerp(anchor,end,u)+V(.06f,-.264f,.084f)*(4*u*(1-u));
            var seg=detailProp.GetChild(i);seg.position=(last+p)*.5f;
            seg.up=p-last;seg.localScale=V(.011f,(p-last).magnitude*.52f,.011f);last=p;
        }
        if(t<3.52f)Angle(V(1.43f,1.67f,3.33f-.38f*Ease(0,4,t)),V(.35f,1.35f,.43f),43);
        else Angle(V(1.13f,1.59f,1.46f-.32f*Ease(0,8,t)),V(-.14f,1.54f,.84f),36);
        if(subIndex<2&&t>=.38f)SoundCue("remote");
    }
}
