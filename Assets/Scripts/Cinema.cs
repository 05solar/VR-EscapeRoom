using UnityEngine;
public partial class Spring {
    RenderTexture previewRT,filmRT;
    Camera previewCam,filmCam;
    bool filmMode;
    string Shirt(int h)=>new[]{"455668","7f3eee2","8e3434","8eafc3"}[h];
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
            if(vr&&usingLeft)k=-k;
            var t=Node(vr?body:eye,Vector3.zero);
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
        club=Node(handRig,V(0,.259f,0));Bat(club);club.gameObject.SetActive(r.held=="야구방망이");
        foreach(var rig in new[]{handRig,offHand}){
            foreach(var render in rig.GetComponentsInChildren<Renderer>(true)){
                render.gameObject.layer=2;
                if(r.hero<0)render.sharedMaterial=Silhouette;
            }
        }
    }
    static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    float HandGap()=>r.hero==0?EasySpacing:.094f*grips[0].parent.localScale.y;
    void UpdateHands(){
        bool armed=r.held=="야구방망이",both=armed&&(swingAge<.48f?strongSwing:two);
        if(vr){
            PoseXRBat();
        }
        else{
            float t=swingAge;
            float phase=FootPhase;
            float pace=stride*(1-.42f*duck);
            float swing=pace*Mathf.Cos(phase-.22f)*travelAxis.y;
            float side=pace*Mathf.Sin(phase);
            float bob=-.007f*pace*Mathf.Cos(phase*2-.34f)+.003f*Mathf.Sin(elapsed*2.4f);
            Vector3 ready=V(.218f,(r.hero==3?-.194f:-.17f)+bob,.399f);
            var rot=Quaternion.Euler(r.hero==3?33:22,0,-9);
            joinGrip=Mathf.MoveTowards(joinGrip,both?1:0,testing?1:Time.unscaledDeltaTime*(swingAge<.2f?14:6));
            float weight=Ease(0,1,joinGrip);
            float breath=Mathf.Sin(elapsed*2.4f);
            // The lead hand lifts the knob toward the chest as the other hand comes in.
            ready+=V(-.105f,.054f,.094f)*weight+V(.004f*Mathf.Sin(elapsed*1.2f),0,.004f*breath);
            rot=Quaternion.Slerp(rot,Quaternion.Euler(r.hero==3?31:19,6,-32),weight);
            rot*=Quaternion.Euler(1.15f*breath,0,.75f*Mathf.Sin(elapsed*1.2f));
            ready+=V(-.009f*side,.005f*swing,.012f*swing)*(1-.53f*weight);
            rot*=Quaternion.Euler(-1.8f*swing,-1.6f*side,.93f*side);
            var pos=ready;
            if(armed&&t<.54f){
                var rear=V(.31f-.087f*weight,-.093f,.221f+.117f*weight);var cock=Quaternion.Euler(-26,0,-29);
                var hit=V(.049f,-.063f-.043f*weight,.515f);var meet=Quaternion.Euler(85,-5,0);
                var follow=V(-.157f+.046f*weight,-.19f,.375f+.051f*weight);var finish=Quaternion.Euler(104,-54,13);
                void Arc(Vector3 a,Vector3 b,Quaternion q,Quaternion u,float k){
                    pos=Vector3.Lerp(a,b,k);rot=Quaternion.Slerp(q,u,k);
                }
                if(t<.095f)Arc(ready,rear,rot,cock,Ease(0,.095f,t));
                else if(t<.205f)Arc(rear,hit,cock,meet,Mathf.Pow((t-.095f)/.11f,1.6f));
                else if(t<.30f)Arc(hit,follow,meet,finish,1-Mathf.Pow(1-(t-.205f)/.095f,2));
                else Arc(follow,ready,finish,rot,Ease(.3f,.54f,t));
            }
            var pose=V(-14,-13,9);
            float arc=.044f*swing;
            float lift=.009f*pace*Mathf.Sin(phase+.32f);
            if(r.hero==0&&armed)pos+=V(0,.01f,.074f);
            handRig.localPosition=armed?pos:V(.213f-.01f*side,-.18f+bob+lift,.407f+arc);
            handRig.localRotation=armed?rot:Quaternion.Euler(pose+V(-5*swing,0,2*side));
            var freePos=V(-.213f-.01f*side,-.182f+bob-lift-(armed?.09f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.49f)):0),.407f-arc);
            float reach=Mathf.Sin(Mathf.PI*weight);
            offHand.localPosition=Vector3.Lerp(freePos,pos-rot*Vector3.up*HandGap(),weight)+V(-.024f,-.017f,.036f)*reach;
            offHand.localRotation=Quaternion.Slerp(Quaternion.Euler(pose.x+5*swing,-pose.y,-pose.z+2*side),rot,weight);
        }
        if(r.hero==0){MoveEasyHands(armed);return;}
        for(int j=0;j<2;j++){
            bool grip=j==0?r.held!="":joinGrip>.64f;
            var t=j==0?handRig:offHand;
            palms[j].gameObject.SetActive(!grip);grips[j].gameObject.SetActive(grip);
            int side=(j==0?1:-1)*(vr&&usingLeft?-1:1);
            float joined=Ease(0,1,joinGrip);
            var elbow=eye.TransformPoint(V(side*(.305f-.018f*joined),-.362f+(j==0?.062f:-.024f)*joined,.031f+.05f*joined));
            if(grip){
                var at=grips[j].parent;
                // Rotate the hand around the shared prop axis without tipping the fingers away.
                var axis=Vector3.ProjectOnPlane(t.position-elbow,t.up);
                if(axis.sqrMagnitude<.00001f)axis=t.forward;
                float roll=Mathf.Lerp(18,j==0?4:11,joined);
                at.rotation=Quaternion.LookRotation(axis,t.up)*Quaternion.Euler(0,-side*roll,0);
                // Centre the scanned finger tunnel on the shaft. Keep food and tools in their original pose.
                float close=armed?1:0;
                var tilt=Quaternion.Euler(-9*close,0,0);
                grips[j].localRotation=tilt*Quaternion.LookRotation(Vector3.left,Vector3.forward);
                grips[j].localPosition=tilt*V(-.004f-.002f*close,.003f,-.116f+.009f*close);
            }else grips[j].parent.localRotation=j==1?Quaternion.Euler(0,-side*32*Ease(.1f,.7f,joinGrip),-side*56*Ease(.1f,.68f,joinGrip)):Quaternion.identity;
            var wrist=grip?grips[j].TransformPoint(V(.04f,.46f,-.178f)):palms[j].TransformPoint(V(0,.31f,0));
            if(grip)wrist-=grips[j].parent.forward*(armed?.005f:.013f);
            var arm=sleeves[j];arm.position=wrist;
            arm.rotation=Quaternion.LookRotation(Vector3.Cross(eye.right,elbow-wrist),(elbow-wrist).normalized);
            arm.localScale=V(1,vr?1:Mathf.Clamp((elbow-wrist).magnitude/.32f,.8f,1.58f),1);
        }
    }
    Transform forestVan;
    void ParkVan(Transform street){
        // Pivot at the rear bumper, just beyond the end of the walk.
        forestVan=Node(street,V(-1.62f,-.012f,AmbushOffset+10.32f),-5);
        forestVan.name="Alley van";
        var center=Node(forestVan,V(0,0,2.31f));
        var model=Art(center,"compact-cargo-van",Vector3.zero,V(2.25f,2.06f,4.62f));
        var paint=model.GetComponent<Renderer>().sharedMaterial;
        paint.color=new Color(.73f,.73f,.74f);
        paint.SetFloat("_Kind",10);
        var rear=forestVan.localPosition;
        var axis=forestVan.localRotation*Vector3.forward;
        Shader.SetGlobalVector("_VanRear",new Vector4(rear.x,rear.z,axis.x,axis.z));
        Shade(Node(center,V(0,.012f,0)),2.08f,4.5f);
        foreach(int side in new[]{-1,1})
            foreach(float axle in new[]{-1.49f,1.44f})
                Shade(Node(center,V(.77f*side,.012f,axle)),.09f,.26f);
    }
    void Forest(){
        // Keep the saved phase identifier. Only the ending still uses woodland.
        if(r.phase=="end"&&r.Demolition)BuildRuins();
        else if(r.phase=="forest")Alley(world,false);
        else Woodland();
        OutdoorCast();
    }
    void Woodland(){
        var rand=new System.Random(946);
        B(world,0,-.12f,4,24,.21f,30,"536747");
        for(int i=-50;i<=170;i++)
            B(world,.32f*Mathf.Sin(i*.063f),-.052f,i*.1f,2.48f+.08f*Mathf.Sin(5*i),.1f,.101f,"a98b66");
        for(int i=0;i<52;i++){
            float side=i%2==0?1:-1;
            float x=side*(3.3f+(float)rand.NextDouble()*8.6f),z=(float)rand.NextDouble()*23-5;
            if((z<7||z>11)&&x<0&&x> -6.6f)continue;
            Art(world,i%3==0?"birch-tree-cluster":"tall-green-pine-tree",V(x,i%3==0?-1.2f:-.16f,z),V(0,7.1f+(float)rand.NextDouble()*4,0),i*41);
            if(i<28&&Mathf.Abs(z-3)>1.3f)Art(world,"sword-fern-plant",V(side*(1.8f+.25f*(i%5)),-.335f,z),V(0,.71f,0),i*27);
        }
        for(int i=-4;i<=4;i++)Art(world,"old-oak-tree",V(i*4,-.17f,25+Mathf.Cos(i)),V(0,7+i%2,0),i*40);
        if(r.phase=="end"){
            BuildExit();
            B(world,0,-.042f,18.26f,36,.1f,5.69f,Asphalt);
            for(int i=-6;i<=6;i++)B(world,i*2.32f,.011f,18.26f,1.18f,.004f,.112f,"d3bb62");
            for(int k=-2;k<=2;k++){
                float x=k*6.3f+.21f;
                Rod(world,x,2.06f,21.1f,.116f,4.12f,Steel);
                B(world,x,4.12f,20.39f,.105f,.097f,1.52f,Steel);
                B(world,x,4.044f,19.88f,.37f,.053f,.54f,Lamp);
            }
            BusStop();return;
        }
        Furn("benchWood",1.91f,3,1.81f,.49f,.6f,-90,0,"table");
        Shader.SetGlobalVector("_VanRear",Vector4.zero);
        for(int i=0;i<10;i++)B(world,0,.047f,8+i*.216f,2.8f,.12f,.21f,Oak);
    }
    void OutdoorCast(){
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
        EnableScreen();player.enabled=false;
        Abduction(0);
    }
    bool Tape=>r.bag.Contains(TapeName);
    bool HasRecording=>Tape||r.Done(11);
    bool CargoExit=>r.result=="지하 운반문";
    string EndingTitle()=>r.Demolition&&r.hero==0?"파괴왕 · 몸이 좋으면 머리는 고생하지 않는다":FilmTitle(r);
    void Movie(float dt){
        skip=Input.GetKey(KeyCode.Space)||xrSkip?skip+dt:0;
        bool jump=skip>=1;
        if(r.phase=="news"){
            if(jump)FinishNews();else NewsFilm(elapsed);
        }else if(r.phase=="abduct"){
            Abduction(elapsed);
            Cue(0,AmbushLead+2.89f,"drag");
            if(jump||elapsed>=AmbushLead+6.7f)BeginTV();
        }else if(r.phase=="tv"){
            // Keep the broadcast framed. Mouse look resumes when control returns.
            if(jump){Play();return;}
            if(elapsed>=Mathf.Max(.5f,nextLine)){
                if(subIndex+1>=HostLines.Length){Play();return;}
                // The recording includes each dramatic pause and the tail before play.
                nextLine=elapsed+Say(HostLines[++subIndex]);
            }
        }else if(r.phase=="end"){
            bool fail=r.result=="시간 초과";
            if(!jump){
                if(fail)TimeoutFilm(elapsed);else Success(elapsed);
            }
            if(jump||elapsed>=(fail?FailureLength:SuccessLength)){
                if(replayingEnding){ReturnToGallery();return;}
                StopCinema();r.phase="result";fade=subTime=0;Show("");Save();
                if(fail)Place(V(3.1f,1.37f,2.55f),-90,5);
            }
        }
    }
}
