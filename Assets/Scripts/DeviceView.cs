using UnityEngine;
using System;

public partial class Spring {
    Transform DetailItem(Transform t,string name,float x,float y,float size,Action action=null){
        var g=Node(t,V(x,y,-.58f));var obj=Node(g,Vector3.zero,165);
        Model(obj,name);obj.localScale=Vector3.one*size;
        if(action!=null)Touch(g,.256f*size,.274f*size,-.18f,ignore=>action());
        return g;
    }
    void Fitting(Transform t,string part,float x){
        bool document=part==Run.Rewards[9]||part==Run.Rewards[10];
        bool available=r.bag.Contains(part);
        bool fitted=document?available&&r.Has("read/"+part):r.used.Contains(part);
        bool key=part.EndsWith("열쇠");
        var hole=Node(t,V(x,.27f,-.265f));
        if(document){
            Plate(hole,0,0,0,.91f,.76f,.082f,Aged);
            Plate(hole,0,0,-.047f,.831f,.681f,.049f,Carbon);
            if(!fitted)Stamp(hole,x<0?"MHz":"24 H",0,0,-.078f,.183f,Enamel);
        }else{
            Pin(hole,0,0,0,.741f,.072f,Brass);Pin(hole,0,0,-.045f,.642f,.055f,Carbon);
        }
        if(key){
            keyTurn=Node(hole,Vector3.zero);
            Pin(keyTurn,0,0,-.077f,.55f,.048f,Aged);
            Pin(keyTurn,0,.064f,-.109f,.136f,.03f,Carbon);
            Plate(keyTurn,0,-.055f,-.109f,.077f,.17f,.029f,Carbon);
        }
        Transform loose=null;
        void Insert(){
            if(fitted||!available||!(document?r.Mark("read/"+part):r.Fit(part))){Reject();return;}
            Fx("metal");inserting=loose;fittedAt=Time.unscaledTime;
            foreach(var renderer in loose.GetComponentsInChildren<MeshRenderer>())
                if(renderer.sharedMaterial==pickupEdge)renderer.enabled=false;
            if(panel=="key"){
                r.Mark(keyDoor.id);ClickOpen();Fx("door",keyDoor.home);Sync();return;
            }
            Sync();
        }
        if(fitted)DetailItem(t,part,x,.27f,2.37f);
        else{
            Touch(hole,.775f,.763f,-.145f,_=>Insert());
            if(available){loose=DetailItem(t,part,x,-.62f,2.63f,Insert);Highlight(loose);}
            else Stamp(t,part,x,-.597f,-.295f,.168f,Muted);
        }
    }
    void Reward(){
        string reward=Run.Rewards[puzzle];
        bool owned=r.bag.Contains(reward)||r.used.Contains(reward)||r.drops.Exists(d=>d.item==reward);
        if(!owned){
            rewardModel=DetailItem(caseBody,reward,0,.055f,6.42f,()=>{Collect(reward);Show("");});
            Highlight(rewardModel);
            Stamp(caseBody,reward,0,-.96f,-.375f,.227f,Enamel);
        }else if(puzzle!=3){
            Case(caseBody,2.07f,1.47f,-.491f,true);
            shackle.localPosition+=Vector3.up*.432f;shackle.localEulerAngles=V(0,52,0);
            Stamp(caseBody,"열림",0,-.464f,-.27f,.25f,Enamel);
            controls.Clear();
        }
        if(puzzle==3)Keycap(caseBody,0,owned?0:-1.378f,1.63f,"기록 서랍",()=>OpenPuzzle(8));
    }
    void ScaleDevice(){
        Case(caseBody,3.68f,2.08f,-.37f,false);
        var pan=Plate(caseBody,0,.718f,-.021f,2.05f,.112f,.66f,Chrome);
        if(r.bowl!=0){
            var bowl=Profile(caseBody,"scale bowl",V(0,.78f,0),White,V(.32f,0,.32f),V(.54f,.15f,.54f),V(.677f,.43f,.677f),V(.636f,.43f,.636f),V(.492f,.173f,.492f),V(.275f,.04f,.275f),V(0,.04f,0));
            bowl.localEulerAngles=V(-12,0,0);
            Touch(bowl,1.3f,.69f,-.71f,_=>Bowl());
        }
        void Bowl(){r.bowl=r.bowl==0?1:0;r.weights=0;Fx("metal");rebuild=true;}
        Touch(pan,2,.24f,-.4f,_=>Bowl());
        Plate(caseBody,0,.231f,-.273f,1.48f,.46f,.09f,Carbon);
        Stamp(caseBody,((r.bowl==1?125:0)+r.Weight)+" g",0,.23f,-.34f,.34f,Accent);
        Keycap(caseBody,-1.21f,.225f,.75f,"그릇",Bowl,r.bowl>0);
        Keycap(caseBody,1.21f,.225f,.75f,"영점",()=>{
            if(r.bowl==1&&r.weights==0){r.bowl=2;Fx("tick");rebuild=true;}else Reject();
        },r.bowl==2);
        for(int i=0;i<3;i++){
            int bit=1<<i;
            bool on=(r.weights&bit)>0;
            float x=(i-1)*(on?.391f:.963f),y=on?1.356f:-.621f;
            var t=Node(caseBody,V(x,y,-.54f));float size=.367f+.055f*i;
            var mass=Rod(t,0,0,0,size,.36f,Brass);
            mass.GetComponent<Renderer>().sharedMaterial=Finish(Brass);
            Rod(t,0,.222f,0,.136f,.09f,Gold);Rod(t,0,.29f,0,.224f,.069f,Gold);
            Stamp(t,new[]{"20","30","50"}[i],0,0,-.26f,.21f,Carbon);
            Touch(t,on?.39f:.63f,.64f,-.29f,_=>{
                if(r.bowl==0){Reject();return;}
                r.weights^=bit;Fx("metal");rebuild=true;
                if(r.bowl==2&&r.weights==5)Submit();
            });
        }
    }
    void OtherDevice(){
        int p=puzzle;
        if(panel=="key"){Case(caseBody,1.75f,2.06f,-.113f,false);Fitting(caseBody,lockKey,0);return;}
        if(panel=="heat"){
            Case(caseBody,2.35f,2.28f,-.165f,false);
            if(r.wax>=3){
                if(r.bag.Contains("태엽축")||r.used.Contains("태엽축")||r.drops.Exists(d=>d.item=="태엽축")){Stamp(caseBody,"꺼짐",0,0,-.32f,.22f,Muted);return;}
                Highlight(DetailItem(caseBody,"태엽축",0,.11f,3.6f,()=>{Collect("태엽축");Show("");}));
            }else if(r.wax>=0){
                waxModel=Node(caseBody,V(0,-.31f,0));DetailItem(waxModel,"초",0,.53f,4.24f);
                Plate(caseBody,0,-.34f,-.556f,1.6f,.073f,.56f,"dc6b3d");
            }else{
                Fitting(caseBody,"초",0);
                if(r.used.Contains("초"))Keycap(caseBody,0,-.715f,1.06f,"가열",()=>{r.wax=0;Fx("tick");rebuild=true;},true);
            }
            return;
        }
        if(panel=="lift"){
            Case(caseBody,3.95f,2.93f,0,false);
            for(int j=0;j<3;j++)Fitting(caseBody,Run.Rewards[5+j],(j-1)*1.116f);
            meter=Stamp(caseBody,"08:00",0,1,-.25f,.278f,Accent);
            Keycap(caseBody,0,-1.064f,1.42f,r.Ready?"손잡이":r.lift<0?"시작":"작동 중",()=>{
                if(r.lift<0){r.lift=0;Fx("door");rebuild=true;}
                else if(r.Ready){r.Mark("cargo");ClickOpen();Fx("door");}
            },r.Ready);
            return;
        }
        if(r.Done(p)&&releasedAt<0){Reward();return;}
        if(p==11&&(!r.Unlocked(11)||!r.Has("read/방송 엽서")||!r.Has("read/예약표"))){
            Case(caseBody,2.82f,2.22f,-.125f,false);
            Fitting(caseBody,"방송 엽서",-.58f);Fitting(caseBody,"예약표",.58f);return;
        }
        if(!r.Unlocked(p)){
            Case(caseBody,p==2?2.86f:2.12f,2.22f,-.125f,false);
            if(p==2){Fitting(caseBody,"배터리",-.576f);Fitting(caseBody,"태엽축",.576f);}
            else if(p==3)Fitting(caseBody,"새 부리 열쇠",0);
        }else if(p==10)ScaleDevice();
        else if(p==8){
            Case(caseBody,3.61f,1.52f,0,false);
            for(int i=0;i<3;i++){
                int j=i;
                Keycap(caseBody,(i-1)*1.038f,-.165f,.973f,Run.Symbols[8][i],()=>{
                    r.digits[8]+=j;Fx(new[]{"step","wood","wind"}[j]);rebuild=true;
                    if(r.digits[8].Length==3)Submit();
                });
                Pin(caseBody,(i-1)*.33f,.344f,-.288f,.12f,.066f,r.digits[8].Length>i?Jade:Carbon);
            }
        }else Dials();
    }
    void Assemble(){
        DisposeDetail();
        if(!detailCam){
            detailTexture=new RenderTexture(1200,960,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            detailCam=Node(null,V(90,0,-6)).gameObject.AddComponent<Camera>();
            detailCam.targetTexture=detailTexture;detailCam.enabled=false;
            detailCam.clearFlags=CameraClearFlags.SolidColor;detailCam.backgroundColor=Color.clear;
            detailCam.orthographic=true;detailCam.orthographicSize=2;detailCam.farClipPlane=10;detailCam.stereoTargetEye=StereoTargetEyeMask.None;
            detailCam.cullingMask=1<<DetailLayer;cam.cullingMask&=~(1<<DetailLayer);
        }
        mechanism=Node(null,V(90,0,0));caseBody=Node(mechanism,Vector3.zero);
        OtherDevice();
        foreach(var t in mechanism.GetComponentsInChildren<Transform>(true))t.gameObject.layer=DetailLayer;
        Physics.SyncTransforms();rebuild=false;
    }
    Control PickControl(Vector2 screenPoint){
        var uv=new Vector3((screenPoint.x-300)/1000,1-(screenPoint.y-50)/800,0);
        if(uv.x<0||uv.x>1||uv.y<0||uv.y>1)return null;
        if(Physics.Raycast(detailCam.ViewportPointToRay(uv),out var hit,10,1<<DetailLayer,QueryTriggerInteraction.Collide))
            foreach(var control in controls)if(control.hit==hit.collider)return control;
        return null;
    }
    void Activate(Control c,int delta){
        if(c==null||releasedAt>=0||inserting)return;
        pressed=c;pressedAt=Time.unscaledTime;c.turn(delta);
    }
    void Detail(){
        float now=Time.unscaledTime;
        if(releasedAt>=0&&now-releasedAt>.97f){
            if(panel=="key"||panel=="lift"){Show("");return;}
            releasedAt=-20;rebuild=true;
        }
        if(inserting&&panel!="key"&&now-fittedAt>.37f)rebuild=true;
        if(rebuild||!mechanism)Assemble();
        if(rewardModel)rewardModel.localEulerAngles=V(0,16+21*Mathf.Sin(now*1.67f),0);
        if(meter)meter.text=Run.Clock(480-Mathf.Max(0,r.lift));
        if(waxModel){
            waxModel.localScale=V(1,Mathf.Lerp(1,.07f,Ease(0,3,r.wax)),1);
            if(r.wax>=3)rebuild=true;
        }
        float dt=Time.unscaledDeltaTime;
        var hover=PickControl(pointer);
        int scroll=Input.mouseScrollDelta.y>0?1:Input.mouseScrollDelta.y<0?-1:0;
        for(int i=0;i<controls.Count;i++){
            var control=controls[i];
            bool focus=choices++==uiFocus;
            bool active=focus||control==hover;
            if(control.wheel>=0){
                int j=control.wheel,total=Run.Symbols[puzzle]==null?10:9;
                float target=-360f*notches[j]/total;
                angles[j]=Mathf.MoveTowards(angles[j],target,dt*415);
                barrels[j].localEulerAngles=V(angles[j],0,0);
            }
            var push=control==pressed?Mathf.Sin(Mathf.PI*Mathf.Clamp01((now-pressedAt)*6))*.054f:0;
            control.pivot.localPosition=control.rest+Vector3.forward*(push-(active?.045f:0));
            if(releasedAt>=0)continue;
            if(control==hover&&control.wheel>=0&&(scroll!=0||Input.GetMouseButtonDown(1)))
                pending=()=>Activate(control,scroll==0?-1:scroll);
            else if(control==hover&&(Input.GetMouseButtonDown(0)||xrClick)||focus&&(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))
                pending=()=>Activate(control,1);
        }
        if(inserting){
            float slide=Ease(0,.28f,now-fittedAt),seat=Ease(.23f,.37f,now-fittedAt);
            inserting.localPosition=V(inserting.localPosition.x,Mathf.Lerp(-.62f,.27f,slide),-.58f-.16f*Mathf.Sin(slide*Mathf.PI)+.092f*seat);
            inserting.localScale=Vector3.one*Mathf.Lerp(1,.9f,seat);
            if(keyTurn)inserting.localEulerAngles=V(0,0,86*Ease(.32f,.66f,now-fittedAt));
        }
        if(releasedAt>=0){
            float t=now-releasedAt;
            if(shackle){
                shackle.localPosition=V(.56f,.015f+.43f*Ease(.06f,.35f,t),0);
                shackle.localEulerAngles=V(0,-54*Ease(.32f,.71f,t),0);
            }
            if(keyTurn)keyTurn.localEulerAngles=V(0,0,86*Ease(.32f,.66f,t));
            if(!shackle&&!keyTurn)caseBody.localEulerAngles=V(0,14*Ease(.13f,.62f,t),0);
            caseBody.localPosition=V(0,-4.1f*Ease(.71f,1,t),0);
        }
        float shake=now-rejectedAt;
        mechanism.localPosition=V(90+.076f*Mathf.Sin(shake*70)*(1-Ease(0,.32f,shake)),0,0);
        detailCam.Render();
        Box(-650,-600,2900,2100,"05090a",.76f);
        Box(300,50,1000,800,"ffffff",1,detailTexture);
        Btn("×",1268,87,64,60,()=>Show(""),false,true,35);
    }
}
