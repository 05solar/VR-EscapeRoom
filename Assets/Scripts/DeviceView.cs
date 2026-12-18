using UnityEngine;
using System;

public partial class Spring {
    Transform DetailItem(Transform t,string name,float x,float y,float size,Action action=null){
        var g=Node(t,V(x,y,-.58f));var obj=Node(g,Vector3.zero,180);
        Model(obj,name);obj.localScale=Vector3.one*size;
        if(action!=null)Touch(g,.256f*size,.274f*size,-.18f,ignore=>action());
        return g;
    }
    void Fitting(Transform t,string part,float x){
        bool document=part==Run.Rewards[9]||part==Run.Rewards[10];
        bool available=r.bag.Contains(part);
        bool fitted=document?available&&r.Has("read/"+part):r.used.Contains(part);
        bool key=part.EndsWith("열쇠");
        bool candle=part=="초";
        float y=panel=="key"?-.216f:panel=="lift"?.294f:candle?.096f:.134f;
        var hole=Node(t,V(x,y,-.265f));
        if(document){
            Plate(hole,0,0,0,.91f,.76f,.082f,Aged);
            Plate(hole,0,-.328f,-.13f,.888f,.088f,.225f,Chrome);
            foreach(float sign in new[]{-1,1})Plate(hole,.407f*sign,0,-.124f,.071f,.69f,.219f,Iron);
            Plate(hole,0,0,-.047f,.831f,.681f,.049f,Carbon);
            if(!fitted)Stamp(hole,x<0?"MHz":"24 H",0,0,-.078f,.183f,Enamel);
        }else if(!candle)Slot(hole,part);
        if(key){
            keyTurn=Node(hole,Vector3.zero);
            Pin(keyTurn,0,0,-.077f,.55f,.048f,Aged);
            Pin(keyTurn,0,.064f,-.109f,.136f,.03f,Carbon);
            Plate(keyTurn,0,-.055f,-.109f,.077f,.17f,.029f,Carbon);
        }
        var destination=V(x,y,key?.066f:part=="태엽축"?-.336f:candle?0:document?-.366f:-.432f);
        var start=candle?V(.928f,.523f,-.31f):key?V(x+.465f,-.848f,-.65f):V(x,panel=="lift"?-.475f:-.696f,-.782f);
        var rotation=key?V(-18,33,-21):candle?V(0,0,-15):V(-11,19,8);
        Transform loose=null;
        void Insert(){
            if(fitted||!available||!(document?r.Mark("read/"+part):r.Fit(part))){Reject();return;}
            Fx(document?"paper":key?"key":part=="태엽축"||part=="회전륜"?"gear":part=="초"?"pickup":"weight");
            inserting=loose;fittedAt=Time.unscaledTime;
            loosePosition=start;insertAngle=rotation;socketPosition=destination;movingPart=part;
            foreach(var renderer in loose.GetComponentsInChildren<MeshRenderer>())
                if(renderer.sharedMaterial==pickupEdge)renderer.enabled=false;
            if(panel=="key")r.Mark(keyDoor.id);
            Sync();
        }
        if(fitted)HeldPart(t,part,destination,false).localRotation=PartPose(part);
        else{
            Touch(hole,candle?1.12f:.799f,.763f,-.145f,_=>Insert());
            if(available){
                loose=HeldPart(t,part,start,true);
                loose.localEulerAngles=rotation;
                Touch(loose,key?.59f:.78f,candle?1.26f:.714f,key?-1:-.132f,_=>Insert());
                if(key)Touch(Node(loose,V(0,0,-.39f)),.28f,.285f,0,_=>Insert());
            }else Stamp(t,part,start.x,start.y,-.417f,.161f,Enamel);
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
        if(puzzle==3){
            if(r.bag.Contains(reward))rewardModel=DetailItem(caseBody,reward,0,.18f,5.2f);
            Keycap(caseBody,0,-1.25f,1.63f,"기록 서랍",()=>OpenPuzzle(8));
        }
    }
    void ScaleDevice(){
        Case(caseBody,3.68f,2.08f,-.37f,false);
        var pan=Plate(caseBody,0,.718f,-.021f,2.05f,.112f,.66f,Chrome);
        if(r.bowl!=0){
            var bowl=Profile(caseBody,"scale bowl",V(0,.78f,0),White,V(.32f,0,.32f),V(.54f,.15f,.54f),V(.677f,.43f,.677f),V(.636f,.43f,.636f),V(.492f,.173f,.492f),V(.275f,.04f,.275f),V(0,.04f,0));
            bowl.localEulerAngles=V(11,0,0);
            Touch(bowl,1.3f,.16f,-.71f,_=>Bowl());
        }
        bool second=r.Has("mass/A");
        Keycap(caseBody,0,-1.096f,1.47f,second?"B 기록":"A 기록",()=>{
            if(!r.RecordMass()){Reject();return;}
            if(second)Submit();
            else{Fx("snap");rebuild=true;}
        },second);
        void Bowl(){r.bowl=r.bowl==0?1:0;r.weights=0;Fx("bowl");rebuild=true;}
        Touch(pan,2,.24f,-.4f,_=>Bowl());
        Plate(caseBody,0,.231f,-.273f,1.48f,.46f,.09f,Carbon);
        Stamp(caseBody,((r.bowl==1?125:0)+r.Weight)+" g",0,.23f,-.34f,.34f,White);
        Keycap(caseBody,-1.21f,.225f,.75f,"그릇",Bowl,r.bowl>0);
        Keycap(caseBody,1.21f,.225f,.75f,"영점",()=>{
            if(r.bowl==1&&r.weights==0){r.bowl=2;Fx("ui");rebuild=true;}else Reject();
        },r.bowl==2);
        for(int i=0;i<3;i++){
            int bit=1<<i;
            bool on=(r.weights&bit)>0;
            float x=(i-1)*(on?.391f:.963f),y=on?1.043f:-.621f;
            var t=Node(caseBody,V(x,y,on?-.004f:-.54f));float size=.273f+.041f*i;
            var mass=Rod(t,0,0,0,size,.36f,Brass);
            mass.GetComponent<Renderer>().sharedMaterial=Finish(Brass);
            Rod(t,0,.222f,0,.136f,.09f,Gold);Rod(t,0,.29f,0,.224f,.069f,Gold);
            Stamp(t,new[]{"20","30","50"}[i],0,0,-.26f,.21f,Carbon);
            Touch(t,on?.378f:.63f,on?.388f:.55f,-.29f,_=>{
                if(r.bowl==0){Reject();return;}
                r.weights^=bit;Fx("weight");rebuild=true;

            });
        }
    }
    void OtherDevice(){
        int p=puzzle;
        if(panel=="deck"){DeckDetail();return;}
        if(panel=="key"){DoorHardware(caseBody);return;}
        if(panel=="heat"){Heater();return;}
        if(panel=="lift"){
            if(r.DriveBuilt&&!r.Powered){RelayBoard();return;}
            Case(caseBody,3.95f,2.93f,0,false);
            foreach(int side in new[]{-1,1}){
                Plate(caseBody,side*.56f,.036f,-.258f,.023f,1.56f,.024f,Chrome);
                for(int i=0;i<6;i++)Plate(caseBody,1.25f*side,.828f+i*.065f,-.266f,.651f,.032f,.056f,Carbon);
                Plate(caseBody,side*1.25f,-1.031f,-.308f,.525f,.278f,.148f,Aged);
                Pin(caseBody,side*1.25f,-1.031f,-.408f,.157f,.115f,Chrome);
            }
            for(int j=0;j<3;j++)Fitting(caseBody,Run.Rewards[5+j],(j-1)*1.116f);
            meter=Stamp(caseBody,"08:00",0,1,-.25f,.278f,White);
            Keycap(caseBody,0,-1.064f,1.42f,r.Ready?"손잡이":r.lift<0?"시작":r.lift>=480?"부품 대기":"작동 중",()=>{
                if(r.lift<0){r.lift=0;Fx("lift");rebuild=true;}
                else if(r.Ready){r.Mark("cargo");ClickOpen();Fx("cargo");}
            },r.Ready);
            return;
        }
        if(r.Done(p)&&releasedAt<0){Reward();return;}
        if(p==11&&(!r.Unlocked(11)||!r.Has("read/방송 엽서")||!r.Has("read/예약표"))){
            Case(caseBody,2.82f,2.22f,-.125f,false);
            Fitting(caseBody,"방송 엽서",-.58f);Fitting(caseBody,"예약표",.58f);return;
        }
        if(!r.Unlocked(p)){
            if(p==2)ClockHousing(caseBody);else SafeHousing(caseBody);
            if(p==2){
                Fitting(caseBody,"배터리",-.824f);Fitting(caseBody,"태엽축",0);Fitting(caseBody,"황동 분침",.824f);
            }
            else if(p==3)Fitting(caseBody,"새 부리 열쇠",0);
        }else if(p==10)ScaleDevice();
        else if(p==8)SoundDesk();
        else Dials();
    }
    void Assemble(){
        DisposeDetail();
        if(!detailCam){
            detailTexture=new RenderTexture(1200,960,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            detailCam=Node(null,V(90,0,-9.25f)).gameObject.AddComponent<Camera>();
            detailCam.targetTexture=detailTexture;detailCam.enabled=false;
            detailCam.clearFlags=CameraClearFlags.SolidColor;detailCam.backgroundColor=Color.clear;
            detailCam.fieldOfView=25;detailCam.farClipPlane=16;detailCam.stereoTargetEye=StereoTargetEyeMask.None;
            detailCam.cullingMask=1<<DetailLayer;cam.cullingMask&=~(1<<DetailLayer);
        }
        mechanism=Node(null,V(90,0,0));caseBody=Node(mechanism,Vector3.zero);
        if(panel=="books")ShelfView();else if(panel=="evidence")EvidenceView();else OtherDevice();
        // Keep the face square to the player and tilt the model to expose its top.
        caseBody.localRotation=Quaternion.Euler(panel=="heat"?-15:-10,0,0);
        foreach(var t in mechanism.GetComponentsInChildren<Transform>(true))t.gameObject.layer=DetailLayer;
        Physics.SyncTransforms();rebuild=false;
    }
    Control PickControl(Vector2 screenPoint){
        var uv=new Vector3((screenPoint.x-300)/1000,1-(screenPoint.y-50)/800,0);
        if(uv.x<0||uv.x>1||uv.y<0||uv.y>1)return null;
        if(Physics.Raycast(detailCam.ViewportPointToRay(uv),out var hit,16,1<<DetailLayer,QueryTriggerInteraction.Collide))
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
        if(inserting&&panel=="deck"&&now-fittedAt>=FitDuration){BeginScreening();return;}
        if(inserting&&panel=="key"&&releasedAt<0&&now-fittedAt>.766f){
            ClickOpen();Fx("door",keyDoor.home);
        }
        if(inserting&&panel!="key"&&now-fittedAt>FitDuration)rebuild=true;
        if(rebuild||!mechanism)Assemble();
        if(meter)meter.text=Run.Clock(480-Mathf.Max(0,r.lift));
        if(waxModel){
            float melt=Ease(0,3,r.wax);
            waxModel.localScale=V(1-.72f*melt,1-.987f*melt,1-.72f*melt);
            spilledWax.localScale=V(.469f+.542f*melt,.022f+.041f*melt,.481f+.45f*melt);
            if(waxSpindle)waxSpindle.localEulerAngles=V(0,0,12*melt);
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
        if(panel=="books")AnimateShelf(dt);
        if(panel=="puzzle"&&puzzle==8&&playbackIndex>=0)PlayRehearsal(now);
        if(inserting&&panel=="deck")SlideTape(now-fittedAt);
        else if(inserting)InsertMotion(now-fittedAt);
        if(releasedAt>=0){
            float t=now-releasedAt;
            if(shackle){
                shackle.localPosition=V(.56f,.015f+.43f*Ease(.06f,.35f,t),0);
                shackle.localEulerAngles=V(0,-54*Ease(.32f,.71f,t),0);
            }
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
