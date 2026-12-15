using UnityEngine;
public partial class Spring {
    RenderTexture previewRT,filmRT;
    Transform portrait;
    Camera previewCam,filmCam;
    bool filmMode;
    string Shirt(int h)=>new[]{"455668","7f3eee2","8e3434","8eafc3"}[h];
    void Preview(){
        if(!previewRT){
            previewRT=new RenderTexture(736,860,24){antiAliasing=2};
            previewCam=Node(null,V(45,.9f,3),180).gameObject.AddComponent<Camera>();
            previewCam.orthographic=true;previewCam.orthographicSize=1.06f;previewCam.targetTexture=previewRT;
            previewCam.clearFlags=CameraClearFlags.SolidColor;previewCam.backgroundColor=C("526965");previewCam.enabled=false;
            previewCam.stereoTargetEye=StereoTargetEyeMask.None;
        }
        if(portrait){portrait.gameObject.SetActive(false);Destroy(portrait.gameObject);}
        portrait=Figure(null,V(45,0,0),pick);portrait.localEulerAngles=V(0,pick==0?0:-13,0);
        previewCam.Render();
    }
    float joinGrip;
    Mesh fittedPalm,fittedGrip;
    void FitPalm(Transform t){
        var filter=t.GetComponent<MeshFilter>();
        if(!fittedPalm){
            fittedPalm=Instantiate(filter.sharedMesh);
            var v=fittedPalm.vertices;
            // Taper the open end of the scan inside the cuff, preserving the fingers.
            for(int i=0;i<v.Length;i++){
                float k=Ease(.015f,.57f,v[i].y);
                v[i].x*=k;v[i].z*=k;
                v[i].y+=.13f*(1-k);
            }
            fittedPalm.vertices=v;fittedPalm.RecalculateBounds();
        }
        filter.sharedMesh=fittedPalm;
    }
    void FitGrip(Transform t){
        if(!fittedGrip){
            fittedGrip=Instantiate(t.GetComponent<MeshFilter>().sharedMesh);
            var v=fittedGrip.vertices;
            for(int i=0;i<v.Length;i++){
                float k=Ease(.025f,.61f,v[i].y);
                v[i].x=.035f+(v[i].x-.035f)*k;
                v[i].z=-.175f+(v[i].z+.175f)*k;
                v[i].y+=.23f*(1-k);
            }
            fittedGrip.vertices=v;fittedGrip.RecalculateBounds();
        }
        t.GetComponent<MeshFilter>().sharedMesh=fittedGrip;
    }
    Transform[] palms=new Transform[2],grips=new Transform[2],sleeves=new Transform[2];
    void Hands(){
        joinGrip=0;inHand=null;if(handRig){handRig.gameObject.SetActive(false);offHand.gameObject.SetActive(false);Destroy(handRig.gameObject);Destroy(offHand.gameObject);}
        int appearance=r.hero<0?2:r.hero;
        if(r.hero==0)EasyHands();
        else for(int j=0;j<2;j++){
            int k=j==0?1:-1;
            if(vr&&cfg.left)k=-k;
            var t=Node(eye,Vector3.zero);
            if(j==0)handRig=t;else offHand=t;
            var mount=Node(t,Vector3.zero);
            float f=new[]{1.05f,1.07f,1,.96f}[appearance];
            mount.localScale=V(f*k,f,f);
            palms[j]=Art(mount,"human-hand-model",V(0,-.012f,-.092f),V(.11f,.222f,.088f));
            FitPalm(palms[j]);palms[j].localRotation=Quaternion.LookRotation(Vector3.down,Vector3.forward);
            grips[j]=Art(mount,"hand-gripping-pose",V(-.014f,.003f,-.117f),V(.113f,.17f,.086f));
            FitGrip(grips[j]);grips[j].localRotation=Quaternion.LookRotation(Vector3.left,Vector3.forward);
            var sleeve=sleeves[j]=Node(t,Vector3.zero);
            if(r.hero==1){
                Part(sleeve,"athlete0","arm",V(k,1,1),Vector3.zero);
                Part(sleeve,"athlete5","arm",V(k,1,1),Vector3.zero);
            }else Part(sleeve,cast[appearance],"arm",V(k*f,1,f),Vector3.zero);
            string fabric=new[]{"192134","1c2d4e","e2cdb7","424e57"}[appearance];
            Rod(sleeve,0,.028f,0,.09f*f,.059f,fabric);
            Rod(sleeve,0,.013f,0,.092f*f,.006f,r.hero==2?Red:r.hero==3?"8997a1":Cream);
            Rod(sleeve,0,.046f,0,.092f*f,.005f,r.hero==2?Red:r.hero==3?"8496a8":White);
            if(r.hero==1){
                Rod(sleeve,0,.046f,0,.086f,.061f,"202f58");
                Rod(sleeve,0,.036f,0,.099f,.01f,White);
            }
        }
        club=Node(handRig,V(0,r.hero==0?.259f:.302f,0));Bat(club);club.gameObject.SetActive(r.held=="야구방망이");
        foreach(var rig in new[]{handRig,offHand}){
            foreach(var render in rig.GetComponentsInChildren<Renderer>(true)){
                render.gameObject.layer=2;
                if(r.hero<0)render.sharedMaterial=Silhouette;
            }
        }
    }
    static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    void UpdateHands(){
        bool armed=r.held=="야구방망이",both=armed&&(swingAge<.48f?strongSwing:two);
        if(vr)HandXR();
        else{
            float t=swingAge,bob=.013f*Mathf.Sin(walk*5)+.003f*Mathf.Sin(elapsed*2.4f);
            Vector3 ready=V(.218f,(r.hero==3?-.194f:-.17f)+bob,.399f);
            var rot=Quaternion.Euler(r.hero==3?33:22,0,-9);
            joinGrip=Mathf.MoveTowards(joinGrip,both?1:0,testing?1:Time.unscaledDeltaTime*(swingAge<.2f?14:6));
            float weight=Ease(0,1,joinGrip);
            ready+=V(-.106f,.105f,.058f)*weight;
            var pos=ready;
            if(armed&&t<.54f){
                var rear=V(.31f,-.093f,.221f);var cock=Quaternion.Euler(-26,0,-29);
                var hit=V(.049f,-.063f,.515f);var meet=Quaternion.Euler(85,-5,0);
                var follow=V(-.157f,-.19f,.375f);var finish=Quaternion.Euler(104,-54,13);
                void Arc(Vector3 a,Vector3 b,Quaternion q,Quaternion u,float k){
                    pos=Vector3.Lerp(a,b,k);rot=Quaternion.Slerp(q,u,k);
                }
                if(t<.095f)Arc(ready,rear,rot,cock,Ease(0,.095f,t));
                else if(t<.205f)Arc(rear,hit,cock,meet,Mathf.Pow((t-.095f)/.11f,1.6f));
                else if(t<.30f)Arc(hit,follow,meet,finish,1-Mathf.Pow(1-(t-.205f)/.095f,2));
                else Arc(follow,ready,finish,rot,Ease(.3f,.54f,t));
            }
            var pose=V(-14,-13,9);
            if(r.hero==0&&armed)pos+=V(0,.01f,.074f);
            handRig.localPosition=armed?pos:V(.213f,-.18f+bob,.407f+.028f*Mathf.Cos(walk*5));
            handRig.localRotation=armed?rot:Quaternion.Euler(pose);
            var freePos=V(-.213f,-.182f-bob-(armed?.09f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.49f)):0),.407f-.028f*Mathf.Cos(walk*5));
            offHand.localPosition=Vector3.Lerp(freePos,pos-rot*Vector3.up*(r.hero==0?EasySpacing:.094f),weight);
            offHand.localRotation=Quaternion.Slerp(Quaternion.Euler(pose.x,-pose.y,-pose.z),rot,weight);
        }
        if(r.hero==0){MoveEasyHands(armed,both);return;}
        for(int j=0;j<2;j++){
            bool grip=j==0?r.held!="":vr?both:joinGrip>.46f;
            var t=j==0?handRig:offHand;
            palms[j].gameObject.SetActive(!grip);grips[j].gameObject.SetActive(grip);
            int side=(j==0?1:-1)*(vr&&cfg.left?-1:1);
            var elbow=eye.TransformPoint(V(side*.305f,-.362f,.031f));
            if(grip){
                var at=grips[j].parent;
                var axis=Vector3.Slerp(Vector3.ProjectOnPlane(t.position-elbow,t.up),t.position-elbow,.33f);
                if(axis.sqrMagnitude>.00001f)at.rotation=Quaternion.LookRotation(axis,t.up)*Quaternion.Euler(0,side*14,0);
            }else grips[j].parent.localRotation=Quaternion.identity;
            var wrist=grip?grips[j].TransformPoint(V(.04f,.46f,-.178f)):palms[j].TransformPoint(V(0,.31f,0));
            if(grip)wrist-=grips[j].parent.forward*.004f;
            var arm=sleeves[j];arm.position=wrist;
            arm.rotation=Quaternion.LookRotation(Vector3.Cross(eye.right,elbow-wrist),(elbow-wrist).normalized);
            arm.localScale=V(1,vr?1:Mathf.Clamp((elbow-wrist).magnitude/.32f,.8f,1.58f),1);
        }
    }
    Transform forestVan;
    void ParkVan(){
        // Pivot at the rear bumper, just beyond the end of the walk.
        forestVan=Node(world,V(.1f,-.012f,10.32f),-17);
        forestVan.name="Forest van";
        var center=Node(forestVan,V(0,0,2.31f));
        var model=Art(center,"compact-cargo-van",Vector3.zero,V(2.25f,2.06f,4.62f));
        var paint=model.GetComponent<Renderer>().sharedMaterial;
        paint.color=new Color(.73f,.73f,.74f);
        paint.SetFloat("_Kind",10);
        var rear=forestVan.position;
        var axis=forestVan.forward;
        Shader.SetGlobalVector("_VanRear",new Vector4(rear.x,rear.z,axis.x,axis.z));
        Shade(Node(center,V(0,.012f,0)),2.08f,4.5f);
        foreach(int side in new[]{-1,1})
            foreach(float axle in new[]{-1.49f,1.44f})
                Shade(Node(center,V(.77f*side,.012f,axle)),.09f,.26f);
    }
    void Forest(){
        bool intro=r.phase!="end";
        var rand=new System.Random(946);
        B(world,0,-.12f,4,24,.21f,30,"536747");
        for(int i=-50;i<=170;i++){
            float turnout=intro?Ease(82,116,i)*(1-Ease(148,169,i)):0;
            B(world,.32f*Mathf.Sin(i*.063f)-turnout,-.052f,i*.1f,2.48f+.08f*Mathf.Sin(5*i)+3.18f*turnout,.1f,.101f,"a98b66");
        }
        for(int i=0;i<52;i++){
            float side=i%2==0?1:-1;
            float x=side*(3.3f+(float)rand.NextDouble()*8.6f),z=(float)rand.NextDouble()*23-5;
            if(z<(intro?10.2f:7)&&x<0&&x> -6.6f)continue;
            Art(world,i%3==0?"birch-tree-cluster":"tall-green-pine-tree",V(x,i%3==0?-1.2f:-.16f,z),V(0,7.1f+(float)rand.NextDouble()*4,0),i*41);
            if(i<28&&Mathf.Abs(z-3)>1.3f&&(!intro||z<8||z>15))Art(world,"sword-fern-plant",V(side*(1.8f+.25f*(i%5)),-.335f,z),V(0,.71f,0),i*27);
        }
        for(int i=-2;i<=2;i++)Art(world,"old-oak-tree",V(i*4,-.17f,16+Mathf.Cos(i)),V(0,7+i%2,0),i*40);
        Furn("benchWood",1.91f,3,1.81f,.49f,.6f,-90,0,"table");
        if(intro)ParkVan();
        else{
            Shader.SetGlobalVector("_VanRear",Vector4.zero);
            for(int i=0;i<10;i++)B(world,0,.047f,8+i*.216f,2.8f,.12f,.21f,Oak);
        }
        heroBody=Figure(world,V(0,0,4),r.hero);Shade(heroBody,.6f,1.26f);
        heroBody.gameObject.SetActive(r.phase!="forest");
        if(r.phase=="end")heroBody.rotation=Quaternion.Euler(0,165,0);
        for(int i=0;i<3;i++){
            robes[i]=Figure(world,V(.5f*i-.55f,0,6+i*.47f),-1-i);
            Shade(robes[i],.55f,.61f);robes[i].gameObject.SetActive(r.phase!="forest");
        }
    }
    void StartFilm(){
        heroBody.gameObject.SetActive(true);
        BeginAmbush();
        foreach(var a in robes)a.gameObject.SetActive(true);
        Vector3 p=V(-3.18f,1.62f,3.42f);
        if(vr){
            filmMode=true;pin=true;
            if(!filmRT){
                filmRT=new RenderTexture(1280,720,24);
                filmCam=Node(null,p).gameObject.AddComponent<Camera>();filmCam.stereoTargetEye=StereoTargetEyeMask.None;filmCam.targetTexture=filmRT;
            }
            filmCam.clearFlags=CameraClearFlags.SolidColor;filmCam.backgroundColor=cam.backgroundColor;
            filmCam.enabled=true;filmCam.transform.LookAt(V(0,.79f,5.24f));
        }else {Place(p,90);eye.LookAt(V(0,.79f,5.24f));}
        Abduction(0);
    }
    string EndingTitle()=> (r.result=="시간 초과"?new[]{"두 번째 세트","우천 순연","재시험","추가 심사"}:new[]{"셋이었지?","연장전","다음 수업","신고 접수"})[r.hero];
    void Movie(float dt){
        skip=Input.GetKey(KeyCode.Space)||xrSkip?skip+dt:0;
        bool jump=skip>=1;
        if(r.phase=="abduct"){
            Abduction(elapsed);
            if(jump||elapsed>=AmbushLead+6.7f){filmMode=false;if(filmCam)filmCam.enabled=false;BeginTV();}
        }else if(r.phase=="tv"){
            if(!vr&&elapsed>.6f){eye.Rotate(-Input.GetAxis("Mouse Y"),Input.GetAxis("Mouse X"),0);}
            if(jump||VoiceDone()&&subIndex==3){Play();return;}
            if(VoiceDone())Speak(++subIndex);
        }else if(r.phase=="end"){
            bool fail=r.result=="시간 초과";
            if(!fail&&subIndex<1){
                BasePose(heroBody.GetComponent<Actor>(),elapsed,1);
                heroBody.position=V(0,0,3.8f-elapsed*.32f);
                for(int i=0;i<3;i++)BasePose(robes[i].GetComponent<Actor>(),elapsed+.3f*i,1);
                for(int i=0;i<3;i++)robes[i].position=V(.62f*i-.65f,0,6.1f+i*.56f+elapsed*.155f);
            }
            if(elapsed>5&&subIndex<1){
                subIndex=1;LastShot(fail);
                Tell((fail?new[]{"세 그림자가 한 걸음 물러난다. 다른 쪽 철문이 닫힌다.","방망이 받침에 고무 모형이 놓였다.","우편 투입구에서 ‘재시험’ 봉투가 떨어진다.","수정 후 재제출. 책상 위에 새로 감긴 시계가 놓였다."}:new[]{"우편함의 검은 단추. 발자국은 숲 벤치까지 이어진다.","검은 옷자락이 자갈길 모퉁이로 사라진다.","막차를 탔다. 다음 날에도 어김없이 출석지가 돌아왔다.","공중전화 유리 위로 순찰차 불빛이 번진다."})[r.hero],5);
            }
            if(finalLight)finalLight.GetComponent<Renderer>().sharedMaterial=Mat(elapsed%1>.5?"6f64839":"64580ff");
            if(elapsed>10.1f&&subIndex<2){
                subIndex=2;
                Tell(fail?EndingTitle():(r.bag.Contains("녹음테이프")?"[테이프 속 세 사람의 목소리]   ":"")+new[]{"거기 셋, 어디 가?","아직 안 끝났어.","시계를 한 번 보고 노트에 날짜를 적었다.",r.bag.Contains("녹음테이프")?"세 사람 목소리가 여기 녹음돼 있어요.":"숲길 끝집이에요. 세 명이었어요."}[r.hero],4.8f);
            }
            if(jump||elapsed>=15){r.phase="result";Show("");Save();}
        }
    }
}
