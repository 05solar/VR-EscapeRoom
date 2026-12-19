using UnityEngine;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

public partial class Spring:MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){new GameObject("방탈출").AddComponent<Spring>();}
    Run r=new Run(),saved;
    Camera cam;
    Transform eye;
    Font font;
    Material letter;
    CharacterController player;
    Prop target;
    Vector3 focus;
    string panel="",subtitle="",selected="";
    int pick=1,puzzle,subIndex=-1;
    float elapsed,subTime,autoSave,walk,skip,fade,swingAge=1,duck;
    float introTime,nextBreath;
    int introStage;
    bool crouched,xrDuck,strongSwing;
    int pendingPower;
    Prop pendingHit;
    Vector3 contact;
    bool two,active=true,vr,testing;
    Ray ray;
    bool Free=>r.phase=="play"||r.phase=="home"||r.phase=="forest";
    bool Pause=>panel=="settings"||panel=="discard";
    bool Menu=>panel!=""||r.phase=="menu"||r.phase=="result";
    const string RadioMemo="302호 응답해. 오늘도 지원자가 없어. 편의점 골목에서 아무나 잡아 와.";
    IEnumerator Start(){
        enabled=false;
        testing=Environment.GetCommandLineArgs().Contains("-checkRoom");
        if(testing){Application.runInBackground=true;System.IO.Directory.CreateDirectory("Logs");}
        cfg=new Options();
        if(!testing)LoadPreferences();
        cfg.UpgradeComfort();
        if(cfg.use==KeyCode.E||cfg.use==KeyCode.C)cfg.use=KeyCode.X;
        Apply(!testing&&!Environment.GetCommandLineArgs().Contains("-vr"));
        font=Resources.Load<Font>("Gamdasal");
        letter=new Material(Resources.Load<Shader>("Ink"));letter.mainTexture=font.material.mainTexture;
        body=Node(null,Vector3.zero);body.name="Player";
        body.gameObject.layer=2;player=body.gameObject.AddComponent<CharacterController>();player.radius=.202f;player.height=1.68f;player.center=V(0,.85f,0);player.skinWidth=.018f;player.stepOffset=.16f;
        eye=Node(body,Vector3.zero);cam=eye.gameObject.AddComponent<Camera>();cam.tag="MainCamera";cam.nearClipPlane=.023f;cam.farClipPlane=60;cam.fieldOfView=66;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=C("182938");
        eye.gameObject.AddComponent<AudioListener>();
        if(Environment.GetCommandLineArgs().Contains("-vr"))yield return InitXR();
        InitUI();InitSound();LoadStory();Main();
        if(Environment.GetCommandLineArgs().Contains("-vr")&&!vr){Tell("헤드셋을 찾지 못해 PC 모드로 시작한다.",5);}
        enabled=true;
        if(testing)StartCoroutine(CheckRoom());
    }
    void Apply(bool display){
        QualitySettings.vSyncCount=0;Application.targetFrameRate=vr?-1:120;
        QualitySettings.antiAliasing=new[]{0,2,4}[vr?Mathf.Min(1,cfg.quality):cfg.quality];
        Shader.SetGlobalFloat("_Exposure",.56f+cfg.bright*.009f);
        AudioListener.volume=cfg.master*.01f;if(ambience)ambience.volume=cfg.bgm*.0016f;
        if(display&&!vr)Screen.SetResolution(cfg.width,cfg.height,cfg.full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
    }
    void OnApplicationFocus(bool value){
        if(vr)return; // The headset owns XR focus independently of the desktop mirror.
        active=value;if(!value)Save();
    }
    void OnApplicationQuit(){Save();}
    void Save(){if(!testing&&!replayingEnding&&r.hero>=0&&r.phase!="menu"&&r.phase!="news")r.Save();}
    void Main(){
        replayingEnding=false;LoadEndings();
        saved=testing?null:Run.Load();r=new Run{phase="menu"};ResetView();BuildWorld("menu");
        Place(V(3.49f,1.37f,1.87f),-88,4);if(!vr)cam.fieldOfView=45;
    }
    void ResetView(){
        nextBreath=0;walk=priorStep=.55f;stride=0;
        StopCinema();Show("");elapsed=skip=autoSave=subTime=pickupTime=introTime=0;subtitle="";subIndex=-1;fade=.54f;
        introStage=r.phase=="home"&&r.hero<0&&!r.Has("crouchIntro")?1:0;
        voice?.Stop();if(!vr)cam.fieldOfView=66;two=false;crouched=false;duck=0;swingAge=1;pendingPower=0;pendingHit=null;SetHeight(1.68f);
        if(handRig){Destroy(handRig.gameObject);Destroy(offHand.gameObject);handRig=null;}
        if(Free&&(r.hero>=0||r.phase=="home"))Hands();
    }
    void Place(Vector3 pos,float yaw,float pitch=0){
        player.enabled=false;body.position=pos;body.rotation=Quaternion.Euler(0,yaw,0);
        eye.localPosition=V(0,Free?1.59f:0,0);eye.localEulerAngles=V(pitch,0,0);
        if(vr&&!Free)body.position-=Vector3.up*pos.y;
        if(Free){r.pos=pos;r.yaw=yaw;r.pitch=pitch;player.enabled=true;}
        if(vr)AlignXR(false);
    }
    void LoadRun(Run data){
        r=data;r.UpgradeLocks();
        bool recovered=r.phase=="play"&&r.RecoverFrontKey();
        if(r.phase=="end")r.phase="result";
        if(r.phase=="abduct")r.phase="forest";
        ResetView();
        BuildWorld(r.phase=="home"?"home":r.phase=="forest"?"forest":"house");
        if(recovered)NotifyPickup(Run.Rewards[3]);
        if(Free){
            if(r.phase=="play"&&r.pos.x>12.46f&&r.pos.z>7&&r.pos.y<1){
                // Old saves on the former teleport pads need a clear landing.
                if(r.pos.y==0)r.pos=V(12.79f,0,9);
                else if(r.pos.y<=-2.79f)r.pos=V(12.15f,-2.8f,10.79f);
            }
            Place(r.pos,r.yaw,r.pitch);
            if(r.phase=="forest"&&r.Mark("storeWalk"))Say("answer");
        }
        else if(r.phase=="tv"){Place(V(2.43f,1.43f,2.59f),-90,3);if(!vr)cam.fieldOfView=49;}
        else Place(V(3.1f,1.37f,2.55f),-90,5);
    }
    void Retry(){
        int h=r.hero;r=new Run();r.Choose(h);r.Begin();LoadRun(r);Save();
    }
    void Show(string s){
        if(panel!=s){
            if(panel=="screening")StopScreening();
            if(IsDetail&&partAudio&&partAudio.clip==sounds["stageRustle"])partAudio.Stop();
            if(panel=="mirror"&&stageRoot)stageRoot.gameObject.SetActive(false);
            if(s=="paper"){openedNoteFrame=Time.frameCount;Fx("paper");}
            else if(s=="bag")Fx("bag");
            else if(panel=="bag")Fx("bagClose");
            else if(s=="mirror")Fx("ui");
        }
        if(IsDetail||s=="deck"||s=="puzzle"||s=="heat"||s=="lift"||s=="key"||s=="books"||s=="evidence")ResetDetail();
        if(panel=="meal"&&s!="meal")ClearMeal();
        if(panel=="bathFilm"&&s!="bathFilm")ClearBathFilm();
        panel=s;uiFocus=-1;redraw=true;target=null;
        if(IsDetail)cam.cullingMask&=~(1<<PickupLayer);else cam.cullingMask|=1<<PickupLayer;
        if(vr){pin=true;xrClick=xrHeldClick=xrReverse=false;ResetXRMove();}
    }
    bool spokenSubtitle;
    void Tell(string s,float t=2.7f,bool spoken=false){subtitle=s;subTime=t;spokenSubtitle=spoken;}
    void Once(string s){if(r.Mark("said"+s))Tell(s);}
    void Intro(float dt){
        if(introStage==0||Menu||r.hero>=0||r.phase!="home")return;
        introTime+=dt;
        if(introStage==1&&introTime>=.58f&&subTime<=0){
            Tell(vr?PlayHand+" 스틱을 누르면 웅크릴 수 있습니다":"CTRL 버튼 / C 버튼으로 웅크릴 수 있습니다",3.15f);
            r.Mark("crouchIntro");introStage=0;
        }
    }
    void BeginTV(){
        r.phase="tv";ResetView();BuildWorld("house");
        Place(V(2.43f,1.43f,2.59f),-90,3);if(!vr)cam.fieldOfView=49;
    }
    void Play(){
        r.Begin();ResetView();Place(r.pos,r.yaw,10);Sync();Save();
        if(vr&&cfg.PreviewMove)PrepareHoloport();
    }
    void End(){
        if(!testing&&!replayingEnding&&history.Record(r))history.Write(EndingHistory.FileName);
        var from=eye.position;var facing=eye.rotation;
        ResetView();Save();player.enabled=false;
        if(r.result=="시간 초과"){
            fade=0;Mechanisms(0);
            if(replayingEnding){
                EnableScreen();
                ShotCamera.transform.SetPositionAndRotation(r.pos+Vector3.up*1.59f,Quaternion.Euler(r.pitch,r.yaw,0));
                if(vr)filmCam.fieldOfView=66;
            }else eye.SetPositionAndRotation(from,facing);
            BeginMist();
        }else{
            BuildWorld("forest");EnableScreen();Success(0);
        }
    }
    void Update(){
        float dt=testing&&Time.captureFramerate>0?Time.deltaTime:Time.unscaledDeltaTime;
        if(r.phase=="end")dt=Mathf.Min(dt,.1f);
        if(vr)ReadXR(dt);
        bool locked=Free&&!Menu&&!Input.GetKey(KeyCode.LeftAlt)&&!vr;
        Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked&&!vr;
        bool frozen=(!active&&!testing)||Pause||(vr&&(!tracked||headGap>0||Free&&!Menu&&!controllersReady));
        AudioListener.pause=frozen;
        if(Input.GetKeyDown(KeyCode.Escape)||xrMenu){
            if(replayingEnding&&Input.GetKeyDown(KeyCode.Escape))ReturnToGallery();
            else if(panel=="meal")FinishMeal();
            else if(panel=="bathFilm")FinishBathFilm();
            else if(panel=="settings")CloseOptions();
            else if(panel=="discard")Show("settings");
            else if(panel!="")Show("");
            else if(Free||r.phase=="menu")OptionsMenu();
            return;
        }
        if(!frozen){
            elapsed+=dt;subTime-=dt;fade=Mathf.Max(0,fade-dt);
            if(r.phase=="home"||r.phase=="play"){MoveDoors(dt);AdvanceSwing(dt);UpdateDamage(dt);UpdateBath(dt);}
            if(r.phase=="play"){
                float before=r.left,prev=r.lift,melt=r.wax;
                r.Tick(dt,panel!="meal");
                if(r.phase=="end")End();
                else{
                    if(before>300&&r.left<=300||before>60&&r.left<=60){Tell(r.left<=60?"제한 시간이 1분 남았다.":"제한 시간이 5분 남았다.");Fx("bell");}
                    if(prev<480&&r.lift==480){if(panel=="lift")rebuild=true;Fx("bell");if(cfg.soundText)Tell("[지하에서 종이 한 번 울린다]");Save();}
                    if(melt<3&&r.wax>=3){if(panel=="heat")rebuild=true;Sync();PuzzleFx("snap",latch:true);Save();redraw=true;}
                    if(Mathf.FloorToInt(before)!=Mathf.FloorToInt(r.left))Fx("tick",clockBase.position);
                    if((autoSave+=dt)>10){Save();autoSave=0;}
                    Mechanisms(dt);
                }
            }
            if(ShowPickupNotice)pickupTime-=dt;
            bool bagKey=Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Tab)||xrBag;
            if(panel=="screening")AdvanceScreening(Time.deltaTime);
            else if(panel=="meal")AdvanceMeal(samplingMeal?1f/120:dt);
            else if(panel=="bathFilm")AdvanceBathFilm(testing&&!bathHit?1f/120:dt);
            else if(bagKey&&r.phase=="play"&&(panel==""||panel=="bag"||ShowPickupNotice))ToggleBag();
            else if(!Menu){
                if(!Free)Movie(dt);
                else if(locked||vr)Walk(dt);
                else if(r.phase=="home"&&Input.GetMouseButtonDown(0)&&!Hover(1534,14,52,52)){
                    var pointerRay=cam.ScreenPointToRay(Input.mousePosition);
                    if(Physics.Raycast(pointerRay,out var hit,1.94f,~(1<<2))&&hit.collider.GetComponentInParent<Prop>()==props["mirror"])
                        Use(props["mirror"]);
                }
            }
            Intro(dt);
        }
        if(!frozen)SmoothStride(dt);
        if(rinsing)PoseHandWash(bathTime);
        else if(handRig){
            bool visible=!vr||controllersReady;
            if(handRig.gameObject.activeSelf!=visible){handRig.gameObject.SetActive(visible);offHand.gameObject.SetActive(visible);}
            if(visible){UpdateHands();HeldVisual();}
        }
        
        if(!frozen&&studio&&studio.gameObject.activeSelf)AnimateTV();
        UpdateNoteRims();
        BakeLight();
        if(!frozen)UpdateReflection(dt);
        if(panel=="meal"||panel=="bathFilm"&&(atSink||bathTime<BathImpact))RenderBathFilm();
        if(letter.mainTexture!=font.material.mainTexture)letter.mainTexture=font.material.mainTexture;
        Interface();
        if(vr)UpdateXRVisibility(dt);
    }
    void SetClockHands(){
        // The face is viewed from local +Z. Fifteen minutes points to the viewer's right.
        minute.localEulerAngles=V(0,0,r.left*.1f);
        second.localEulerAngles=V(0,0,r.left*6);
    }
    TextMesh clockTextSource;
    int clockSeconds;
    void Mechanisms(float dt){
        int seconds=Mathf.CeilToInt(r.left);
        if(clockTextSource!=timeText||seconds!=clockSeconds){
            clockTextSource=timeText;clockSeconds=seconds;
            timeText.text=Run.Clock(r.left);
        }
        SetClockHands();
        if(r.wax>=0&&r.wax<3&&mounts.TryGetValue("초",out var candle)){
            float fill=1-Ease(0,3,r.wax);
            candle.localScale=V(.8f+.2f*fill,fill,.8f+.2f*fill);
            candle.localPosition=V(0,.164f+.12f*fill,0);
        }
        weight.localPosition=V(0,.32f+Mathf.Max(0,r.lift)/480*1.35f,.4f);
    }
    void MoveDoors(float dt){
        foreach(var leaf in leaves)Slide(leaf,dt);
        foreach(var a in props.Values)if(a.door){
            if(panel=="key"&&a==keyDoor&&inserting&&releasedAt<0)continue;
            float n=r.Has(a.id)?1:0;
            if(a.progress==n)continue;
            a.progress=Mathf.MoveTowards(a.progress,n,dt*2.1f);
            PositionDoor(a);
            if(a.progress==n)dirtyShadows=true;
        }
    }
    void SetHeight(float h){
        player.height=h;player.center=V(0,h*.5f+.01f,0);
    }
    bool StandBlocked()=>Physics.CheckCapsule(body.position+Vector3.up*.25f,body.position+Vector3.up*1.48f,.18f,~(1<<2),QueryTriggerInteraction.Ignore);
    void Bend(float dt,bool toggle){
        if(toggle)crouched=!crouched;
        float next=Mathf.MoveTowards(duck,crouched?1:0,dt*3.25f);
        if(next<duck&&StandBlocked()){crouched=true;return;}
        duck=next;float drop=.70f*Mathf.SmoothStep(0,1,duck);
        if(!vr)eye.localPosition=V(0,1.59f-drop,0);
        float h=vr?Mathf.Clamp(eye.localPosition.y+.09f,.79f,1.68f):1.68f-drop;
        if(Mathf.Abs(player.height-h)>.001f)SetHeight(h);
    }
    void LookPC(float yawDelta,float pitchDelta){
        // Yaw around world up and pitch around the local right axis, with no roll.
        r.yaw=Mathf.DeltaAngle(0,r.yaw+yawDelta);
        r.pitch=Mathf.Clamp(r.pitch+pitchDelta,-82f,82f);
        body.rotation=Quaternion.Euler(0,r.yaw,0);
        eye.localRotation=Quaternion.Euler(r.pitch,0,0);
    }
    const float UseRange=1.82f;
    void Walk(float dt,bool simulateUse=false,bool simulateSwing=false){
        if(!vr){
            Bend(dt,Input.GetKeyDown(KeyCode.LeftControl)||Input.GetKeyDown(KeyCode.RightControl)||Input.GetKeyDown(KeyCode.C));
            float sensitivity=cfg.sens*.042f;
            LookPC(Input.GetAxisRaw("Mouse X")*sensitivity,-Input.GetAxisRaw("Mouse Y")*sensitivity);
            Vector3 v=V((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            Move(body.rotation*v.normalized*(2.28f-duck*1.04f)*dt);
            ray=new Ray(eye.position,eye.forward);
        }else MoveXR(dt);
        r.pos=body.position;
        if(vr&&HoloActive){target=null;batSample=false;return;}
        if(r.phase=="play"){
            if(r.Has("front")&&r.pos.z<-.12f){r.Finish("현관");End();return;}
            if(r.Has("cargo")&&r.pos.y< -2&&r.pos.x<5.89f){r.Finish("지하 운반문");End();return;}
            if(Input.GetKeyDown(KeyCode.Q)||xrPut){
                if(r.held!=""){Fx("soft");r.held="";}
                else if(xrPut&&r.bag.Contains("야구방망이")){r.held="야구방망이";Fx("soft");}
                if(vr){two=false;ResetBatMotion();PrepareGrip(0);}
                Sync();
            }
            if(!vr&&cfg.toggle&&Input.GetMouseButtonDown(1))two=!two;
            if(!cfg.toggle&&!vr&&!testing)two=Input.GetMouseButton(1);
        }
        if(r.phase=="forest"){
            if(r.pos.z>=AlleyTrigger){r.phase="abduct";ResetView();StartFilm();}
            return;
        }
        if(r.phase=="home"&&r.Has("leave")&&r.pos.x>6.08f&&r.hero>=0){
            r.phase="forest";r.pos=Vector3.zero;r.yaw=r.pitch=0;LoadRun(r);Save();return;
        }
        if(vr&&(blinkTime>0||headBlocked)){target=null;batSample=false;return;}
        float range=target?1.94f:UseRange;
        bool hit=Physics.Raycast(ray,out RaycastHit h,range,~(1<<2));
        if((!hit||!h.collider.GetComponentInParent<Prop>()||h.collider.GetComponentInParent<Prop>().label=="")&&
            Physics.SphereCast(ray,.074f,out var near,range,~(1<<2))&&near.collider.GetComponentInParent<Prop>() is Prop nearby&&
            !IsShelfBook(nearby)&&(!hit||near.distance<=h.distance)){
                h=near;hit=true;
            }
        target=hit?h.collider.GetComponentInParent<Prop>():null;
        // The open drawer's interaction volume also surrounds its contents.
        if(target&&target.p>0&&r.Done(target.p)&&props.TryGetValue("i"+Run.Rewards[target.p],out var prize)
            &&prize.isActiveAndEnabled&&prize.GetComponent<Collider>().Raycast(ray,out var found,range)
            &&found.distance<=h.distance+.32f){
            target=prize;h=found;
        }
        if(target&&(target.id=="fridge"||target is Leaf||target is MealProp||target.id=="prep"))FindFood(range,ref h);
        if(target is MealProp hidden&&!hidden.spilled&&(!hidden.compartment.open||hidden.compartment.progress<.6f))target=hidden.compartment;
        if(vr)xrAimDistance=hit?h.distance:range;
        if(target)focus=target is Leaf||vr?h.point:h.collider.bounds.center;

        bool clicked=target&&!vr&&Input.GetMouseButtonDown(0)&&(target.id=="mirror"||target is MealProp||r.held!="야구방망이");
        if(target&&(Input.GetKeyDown(cfg.use)||(testing&&simulateUse)||xrUse||clicked)){
            if(vr)batSample=false;
            Use(target);Save();return;
        }
        Vector3 strikePoint=default;
        var struck=vr?SweepBat(dt,out strikePoint):null;
        if(r.held=="야구방망이"&&(!vr&&Input.GetMouseButtonDown(0)||xrSwing||struck||testing&&simulateSwing)){
            if(r.cool>0)return;
            int power=r.Swing(two);
            if(power==0){
                if(Time.unscaledTime>=nextBreath){
                    nextBreath=Time.unscaledTime+4;
                    Fx("breath");
                    if(cfg.soundText)Tell("[숨을 고른다]");
                }
                return;
            }
            swingAge=0;strongSwing=two;
            if(!struck||!motionWind)Fx("wind");
            pendingHit=struck?struck:StrikeOwner(target);
            pendingPower=power;contact=struck?strikePoint:h.point;
            if(vr){
                buttonArc=!struck;
                if(struck){strokeHit=true;windPlayed=true;}
                else batSample=false;
                buttonDirection=Quaternion.Inverse(body.rotation)*(target&&(contact-hand).sqrMagnitude>.001f?(contact-hand).normalized:ray.direction);
                if(struck)AdvanceSwing(.205f);
            }
        }
    }
    void AdvanceSwing(float dt){
        swingAge+=dt;
        if(pendingPower==0||swingAge<.205f)return;
        int power=pendingPower;pendingPower=0;var a=pendingHit;
        if(!a||!a.isActiveAndEnabled||r.held!="야구방망이"||Vector3.Distance(eye.position,contact)>2.18f)return;
        if(vr){
            mainPad.Pulse(.59f,.073f);
            if(strongSwing)secondPad.Pulse(.4f,.06f);
        }
        if(a.id==CustomDrawer){
            Fx("wood",contact);
            if(++drawerBlows>=2)Tell(DrawerRemark,5.4f);
            return;
        }
        if(a.hp>0)MarkImpact(a,contact);
        bool broken=a.hp>0&&r.Hit(a.id,a.hp,power,a.p);
        string hit=a.mat=="cloth"?"soft":a.mat==Steel?"metal":a.mat==Glass?(broken?"glass":"glassTap"):
            broken?"break":a.hp>0&&r.Wound(a.id)>power?"crack":"wood";
        Fx(hit,contact);
        if(a.hp<=0)return;
        if(broken){
            if(a.mat==Steel)Fx("break",contact);
            Protest();
        }
        Sync();Save();
    }
    void Move(Vector3 v)=>AdvanceCapsule(player,v);
    void AdvanceCapsule(CharacterController mover,Vector3 v){
        var root=mover.transform;
        Vector3 start=root.position;
        if(r.phase=="play"){
            if(v.sqrMagnitude>.0144f){
                int parts=Mathf.CeilToInt(v.magnitude/.11f);
                for(int j=0;j<parts;j++)AdvanceCapsule(mover,v/parts);
                return;
            }
            float next=StairHeight(start.x+v.x,start.z+v.z,start.y);
            if(Mathf.Abs(next-start.y)<.16f)v.y=next-start.y;
        }
        mover.Move(v);
        if(r.phase=="forest")root.position=V(Mathf.Clamp(root.position.x,-1.28f,1.28f),0,Mathf.Max(-.6f,root.position.z));
        var p=root.position;
        float floor=r.phase=="play"?StairHeight(p.x,p.z,start.y):start.y;
        if(Mathf.Abs(p.y-floor)>.00001f){
            root.position=V(p.x,floor,p.z);
            if(testing)Physics.SyncTransforms();
        }
        if(mover==player)MeasureSteps(p-start,p);
    }
    void Use(Prop a){
        string id=a.id;
        if(id.StartsWith("memo")){puzzle=int.Parse(id.Substring(4));Show("paper");return;}
        if(IsShelfBook(a)){
            OpenBook(a==readableBooks[0]?0:1);return;
        }
        if(a is MealProp serving){Eat(serving);return;}
        if(IsBath(id)){UseBath(id);return;}
        if(a is Leaf leaf){Toggle(leaf);return;}
        if(id.StartsWith("i")){Collect(a.label);if(a.label==Run.Rewards[11])PlayRadioMemo();return;}
        if(a.door){
            if(id=="leave"&&r.hero<0){Tell("먼저 화장실 거울을 확인해야 한다.");return;}
            if(id=="cargo"&&!r.Has(id)){Fx("reject");Once("운반문이 잠겨 있다.");return;}
            if(!r.Has(id)&&(id=="stairs"||id=="front")){
                lockKey=id=="stairs"?"계단 열쇠":"현관 열쇠";
                keyDoor=a;Show("key");return;
            }
            if(!r.Mark(id)&&a.hp>0&&Mathf.Abs(Vector3.Dot(r.pos-a.home,a.transform.forward))>.4f)r.flags.Remove(id);
            Fx(id=="cargo"?"cargo":r.Has(id)?"door":"shut",a.home+Vector3.up);return;
        }
        if(a.p>0){OpenPuzzle(a.p);return;}
        switch(id){
            case "bedroomTV":BeginNews(true);break;
            case "mirror":pick=r.hero<0?1:r.hero;Show("mirror");Preview();break;
            case "loop":r.Mark(id);Fx("gear",a.home);Sync();break;
            case "up":Warp(13.87f,3.1f,2.48f,-90);break;
            case "back":Warp(13.87f,0,2.52f,-90);break;


            case "shift":case "films":
                exhibit=id;Show("evidence");PuzzleFx("ui");break;
            case "video":Show("deck");break;
            case "lift":Show("lift");break;
            case "heat":Show("heat");break;
        }
    }
    void Warp(float x,float y,float z,float yaw){Place(V(x,y,z),yaw);fade=.36f;Fx("step");}
    void OpenPuzzle(int p){puzzle=p;Show("puzzle");}
}
