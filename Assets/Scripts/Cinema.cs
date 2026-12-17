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
            grips[j]=Art(mount,"hand-gripping-pose",V(-.004f,.003f,-.116f),V(.107f,.172f,.088f));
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
    float HandGap()=>r.hero==0?EasySpacing:.108f*grips[0].parent.localScale.y;
    void UpdateHands(){
        bool armed=r.held=="야구방망이",both=armed&&(swingAge<.48f?strongSwing:two);
        if(vr){
            HandXR();
            if(r.hero!=0){
                joinGrip=Mathf.MoveTowards(joinGrip,both?1:0,Time.unscaledDeltaTime*9);
                float blend=Ease(0,1,joinGrip);
                offHand.position=Vector3.Lerp(offHand.position,handRig.position-handRig.up*HandGap(),blend);
                offHand.rotation=Quaternion.Slerp(offHand.rotation,handRig.rotation,blend);
            }
        }
        else{
            float t=swingAge,bob=.013f*Mathf.Sin(walk*5)+.003f*Mathf.Sin(elapsed*2.4f);
            Vector3 ready=V(.218f,(r.hero==3?-.194f:-.17f)+bob,.399f);
            var rot=Quaternion.Euler(r.hero==3?33:22,0,-9);
            joinGrip=Mathf.MoveTowards(joinGrip,both?1:0,testing?1:Time.unscaledDeltaTime*(swingAge<.2f?14:6));
            float weight=Ease(0,1,joinGrip);
            float breath=Mathf.Sin(elapsed*2.4f);
            ready+=V(-.128f,.083f,.064f)*weight+V(.004f*Mathf.Sin(elapsed*1.2f),0,.004f*breath);
            rot*=Quaternion.Euler(1.15f*breath,0,-4*weight+.75f*Mathf.Sin(elapsed*1.2f));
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
            float reach=Mathf.Sin(Mathf.PI*weight);
            offHand.localPosition=Vector3.Lerp(freePos,pos-rot*Vector3.up*HandGap(),weight)+V(-.016f,.034f,.046f)*reach;
            offHand.localRotation=Quaternion.Slerp(Quaternion.Euler(pose.x,-pose.y,-pose.z),rot,weight);
        }
        if(r.hero==0){MoveEasyHands(armed,both);return;}
        for(int j=0;j<2;j++){
            bool grip=j==0?r.held!="":joinGrip>.64f;
            var t=j==0?handRig:offHand;
            palms[j].gameObject.SetActive(!grip);grips[j].gameObject.SetActive(grip);
            int side=(j==0?1:-1)*(vr&&cfg.left?-1:1);
            var elbow=eye.TransformPoint(V(side*(.305f+.046f*joinGrip),-.362f,.031f));
            if(grip){
                var at=grips[j].parent;
                // Rotate the hand around the shared prop axis without tipping the fingers away.
                var axis=Vector3.ProjectOnPlane(t.position-elbow,t.up);
                if(axis.sqrMagnitude>.00001f)at.rotation=Quaternion.LookRotation(axis,t.up)*Quaternion.Euler(0,-side*18,0);
            }else grips[j].parent.localRotation=j==1?Quaternion.Euler(0,-side*32*Ease(.1f,.7f,joinGrip),-side*56*Ease(.1f,.68f,joinGrip)):Quaternion.identity;
            var wrist=grip?grips[j].TransformPoint(V(.04f,.46f,-.178f)):palms[j].TransformPoint(V(0,.31f,0));
            if(grip)wrist-=grips[j].parent.forward*.013f;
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
        EnableScreen();elapsed=-6.52f;player.enabled=false;
        MessageShot(elapsed);
    }
    bool Tape=>r.bag.Contains("녹음테이프");
    string EndingTitle(){
        if(r.result=="시간 초과")return "다음 사연";
        if(Tape&&r.Done(11))return "두 사람의 귀가";
        if(Tape)return "두 번 천천히, 한 번 빨리";
        if(r.Done(11))return "막내의 신청곡";
        return new[]{"벗어 둔 가면","마지막 캐치볼","빈자리","끊지 마세요"}[r.hero];
    }
    void Movie(float dt){
        skip=Input.GetKey(KeyCode.Space)||xrSkip?skip+dt:0;
        bool jump=skip>=1;
        if(r.phase=="abduct"){
            if(elapsed<0)MessageShot(elapsed);
            else{
                foreach(var actor in robes)if(!actor.gameObject.activeSelf)actor.gameObject.SetActive(true);
                Abduction(elapsed);
                Cue(2,1.81f,"van");Cue(3,4.52f,"twin");
            }
            if(jump||elapsed>=AmbushLead+6.7f)BeginTV();
        }else if(r.phase=="tv"){
            // Keep the broadcast framed. Mouse look resumes when control returns.
            if(jump||subIndex==8&&elapsed>=nextLine){Play();return;}
            if(elapsed>=nextLine){
                string id="tv"+(++subIndex);
                nextLine=elapsed+Say(id,true)+.3f;
            }
        }else if(r.phase=="end"){
            bool fail=r.result=="시간 초과";
            if(!jump){
                if(fail)TimeoutFilm(elapsed);else Success(elapsed);
            }
            if(jump||elapsed>=(fail?FailureLength:SuccessLength)){
                StopCinema();r.phase="result";fade=subTime=0;Show("");Save();
                if(fail)Place(V(3.1f,1.37f,2.55f),-90,5);
            }
        }
    }
}
