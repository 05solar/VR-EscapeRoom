using System.Collections;
using System.IO;
using UnityEngine;
public partial class Spring {
    IEnumerator Shot(string name){
        fade=0;yield return null;yield return null;yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();cam.Render();
        RenderTexture.active=cam.targetTexture;
        var tex=new Texture2D(1056,594,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,1056,594),0,0);tex.Apply();RenderTexture.active=null;
        File.WriteAllBytes("Logs/"+name+".png",tex.EncodeToPNG());Destroy(tex);
        Debug.Log("Shot "+name);
    }
    static void AssertRoom(bool ok,string detail){if(!ok)Debug.LogError("TEST FAILED "+detail);}
    void TestRules(){
        for(int i=0;i<4;i++){
            Run a=new Run();a.Choose(i);a.Begin();a.Take("야구방망이");
            for(int j=1;j<=11;j++){
                bool expect=i==0||i==3||i==2&&j!=3&&j!=6&&j!=8&&j!=11;
                AssertRoom(a.Read(j)==expect,"read"+i+"-"+j);
            }
            int swings=0;
            while(!a.Has("brokenp6")&&swings<8){int power=a.Swing(true);a.Hit("p6",100,power,6);swings++;a.Tick(10);}
            AssertRoom(swings==new[]{2,2,3,6}[i]&&a.Done(6),"swings"+i);
            a.Tick(1800);a.Finish("현관");AssertRoom(a.result=="시간 초과","deadline");
        }
        for(int hero=0;hero<4;hero++){
            var attempt=new Run();attempt.Choose(hero);attempt.Begin();
            attempt.digits[11]=Run.Answer[11];
            AssertRoom(!attempt.Solve(11),"missing papers "+hero);
            foreach(int id in new[]{1,2,3,8,4,5,6,7,9,10,11}){
                if(id==2||id==3){
                    attempt.digits[id]=Run.Answer[id];
                    AssertRoom(!attempt.Solve(id),"missing parts "+hero+"/"+id);
                    if(id==2){attempt.Fit("배터리");attempt.Take("태엽축");attempt.Fit("태엽축");}
                    if(id==3)attempt.Fit("새 부리 열쇠");
                }
                attempt.digits[id]=new string('0',Run.Answer[id].Length);
                AssertRoom(!attempt.Solve(id)&&!attempt.Done(id),"wrong guess "+hero+"/"+id);
                attempt.digits[id]=Run.Answer[id];
                if(id==10){attempt.weights=5;attempt.bowl=2;}
                AssertRoom(attempt.Solve(id)&&!attempt.Solve(id),"correct guess "+hero+"/"+id);
                attempt.Take(Run.Rewards[id]);
            }
        }
        Debug.Log("ALL HERO PUZZLES COMPLETE");
        var g=new Run();g.Choose(3);g.Begin();
        foreach(int j in new[]{1,2,3,8,4,5,6,7,9,10,11}){
            if(j==2){g.Fit("배터리");g.Take("태엽축");g.Fit("태엽축");}
            if(j==3)g.Fit("새 부리 열쇠");
            if(j==10){g.weights=5;AssertRoom(!g.Solve(10),"zero");g.bowl=2;}
            if(j==11){g.digits[11]="9460910";AssertRoom(!g.Solve(11),"am");}
            g.digits[j]=Run.Answer[j];AssertRoom(g.Solve(j),"solve"+j);g.Take(Run.Rewards[j]);
            AssertRoom(!g.Take(Run.Rewards[j]),"duplicate");
        }
        g.lift=0;g.Tick(479);g.Fit("회전륜");g.Fit("띠");g.Fit("쇠발");
        AssertRoom(!g.Ready,"early");
        g=JsonUtility.FromJson<Run>(JsonUtility.ToJson(g));g.Tick(1);
        AssertRoom(g.Ready&&g.Done(11)&&g.Done(8),"restore");string slot=Path.Combine("Logs","check-save.json");
        g.Save(slot);g.Tick(8);g.Save(slot);var restore=Run.Load(slot);
        AssertRoom(restore!=null&&restore.left==g.left&&restore.Ready,"save");
        AssertRoom(Run.Load(slot+".bak")?.left==g.left+8,"backup");
        for(int pair=0;pair<4;pair++){
            var a=new Run();a.Choose(0);a.Begin();
            for(int j=9;j<=10;j++){
                a.bowl=2;a.weights=5;a.digits[j]=Run.Answer[j];
                if((pair&(j-8))>0)a.Hit("p"+j,Run.Hp[j],78,j);else a.Solve(j);
                if(a.Done(j))a.Take(Run.Rewards[j]);
            }
            a.digits[11]="9462110";
            AssertRoom(a.Solve(11)&&!a.Solve(11),"radio "+pair);
        }
        Debug.Log("RULES COMPLETE");
    }
    void PathTest(){
        void Go(float x,float z){
            float level=body.position.y;
            if(r.phase=="play")level=x<12.49f&&level<-.5f?-2.8f:StairHeight(x,z,level);
            Vector3 goal=V(x,level,z);
            for(int i=0;i<170&&Vector3.Distance(body.position,goal)>.035f;i++)Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-body.position,Vector3.up),.055f));
            if(Vector3.Distance(body.position,goal)>.09f){
                foreach(var hit in Physics.OverlapCapsule(body.position+Vector3.up*.29f,body.position+Vector3.up*1.44f,.34f,~(1<<2)))
                    Debug.Log("Blocked by "+hit.transform.parent+" "+hit.bounds);
            }
            r.pos=body.position;AssertRoom(Vector3.Distance(body.position,goal)<.09f,"walk to "+goal+" stopped "+body.position);
        }
        void Open(string id){
            Use(props[id]);
            if(panel=="key"){
                Assemble();Activate(controls[0],1);Show("");
            }
            MoveDoors(1);
            AssertRoom(props[id].progress==1,"opened "+id);
            Physics.SyncTransforms();
        }
        LoadRun(new Run());Go(2,-2.51f);r.Choose(3);Go(2,-.65f);Go(5.27f,-.65f);Open("leave");Go(6.15f,-.65f);Walk(0);
        AssertRoom(r.phase=="forest","forest threshold");
        Debug.Log("HOME PATH COMPLETE");
        Retry();Go(6.27f,4.23f);Go(4,4.23f);Open("hall");Go(4,6);
        Go(6.4f,6);Go(6.4f,10);Go(7.52f,10);Go(6.4f,10);Go(6.4f,6);
        Go(9.4f,6);Open("bed");Go(9.4f,3.6f);Go(11.84f,3.6f);Open("closet");Go(13.21f,3.6f);Go(13.21f,2.52f);Go(14.07f,2.52f);
        Use(props["loop"]);Use(props["up"]);Go(7.65f,2.5f);Go(13.76f,2.5f);Use(props["back"]);
        Go(13.22f,2.52f);Go(13.22f,3.6f);Go(9.4f,3.6f);Go(9.4f,6);Go(10.7f,6);
        Open("utility");Go(10.7f,9);Go(11.73f,9);r.Take("계단 열쇠");Open("stairs");Go(13.41f,9);
        void Descend(){
            Go(15.32f,9);AssertRoom(Mathf.Abs(body.position.y+1.4f)<.02f,"stair landing");
            Go(15.32f,10.91f);Go(12.13f,10.91f);AssertRoom(body.position.y< -2.79f,"lower flight");
        }
        Descend();Go(15.32f,10.91f);Go(15.32f,9);Go(12.78f,9);
        AssertRoom(Mathf.Abs(body.position.y)<.01f,"climb back to utility room");
        Descend();Go(11.02f,9.55f);Debug.Log("STAIRS COMPLETE");Go(9,9.5f);Go(9,10.59f);Go(9,9.5f);r.Mark("cargo");MoveDoors(1);Physics.SyncTransforms();Go(5.75f,9.5f);
        Walk(0);AssertRoom(r.result=="지하 운반문","cargo");
        Retry();Go(6.27f,1.17f);Go(1.6f,1.17f);r.Take("현관 열쇠");Open("front");Go(1.6f,-.18f);Walk(0);
        AssertRoom(r.result=="현관","front");
        Debug.Log("BOTH PATHS COMPLETE");
        var a=new Run();a.Choose(1);a.Begin();LoadRun(a);r.Take("야구방망이");
        foreach(int i in new[]{4,7,5,6}){
            var obj=props["p"+i];
            for(int k=0;k<3&&!r.Done(i);k++){r.Hit(obj.id,obj.hp,r.Swing(true),i);r.Tick(.9f);}
            Sync();AssertRoom(r.Done(i)&&props["i"+Run.Rewards[i]].gameObject.activeSelf,"fallen"+i);
            Use(props["i"+Run.Rewards[i]]);
        }
        AssertRoom(r.bag.Count==5,"baseball");Debug.Log("BREAK PATH COMPLETE");
    }
    void CheckEasyContact(int j){
        var skin=armView.transform.Find(j==0?"Right_Arm":"Left_Arm").GetComponent<SkinnedMeshRenderer>();
        var baked=new Mesh();skin.BakeMesh(baked);
        var toProp=club.worldToLocalMatrix*skin.localToWorldMatrix;
        int touch=0;
        foreach(var p in baked.vertices){
            var at=toProp.MultiplyPoint3x4(p);
            if(Mathf.Abs(at.y+.259f+j*EasySpacing)>.054f)continue;
            float radius=new Vector2(at.x,at.z).magnitude;
            if(Mathf.Abs(radius-.016f)<.004f)touch++;
        }
        Debug.Log("EASY CONTACT "+j+" vertices "+touch);Destroy(baked);
        AssertRoom(touch>2,"hand mesh at grip "+j);
    }
    void EasyShot(string name,Vector3 from,Vector3 at,float fov){
        var c=Node(null,from).gameObject.AddComponent<Camera>();
        c.cullingMask&=~(1<<2);c.enabled=false;c.stereoTargetEye=StereoTargetEyeMask.None;c.transform.LookAt(at);
        var rt=new RenderTexture(1024,1120,24){antiAliasing=4};c.targetTexture=rt;
        c.fieldOfView=fov;c.Render();RenderTexture.active=rt;
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();RenderTexture.active=null;
        File.WriteAllBytes("Logs/Easy"+name+".png",tex.EncodeToPNG());
        c.targetTexture=null;rt.Release();Destroy(rt);Destroy(tex);Destroy(c.gameObject);
    }
    IEnumerator InspectEasy(){
        var a=heroBody.GetComponent<Actor>();var b=a.bone;
        heroBody.gameObject.SetActive(true);
        var p=V(0,0,4);heroBody.SetPositionAndRotation(p,Quaternion.identity);
        BasePose(a,0);a.easy.Drape(a);
        AssertRoom(a.easy&&a.easy.joints.Length>=56,"Easy complete rig");
        yield return null;
        EasyShot("Front",p+V(0,1,3.6f),p+V(0,.97f,0),33);
        EasyShot("Side",p+V(3.6f,1,0),p+V(0,.97f,0),33);
        EasyShot("Face",p+V(.33f,1.76f,1.1f),p+V(0,1.693f,0),28);
        var chair=Art(world,"dining_chair_02",p+V(0,0,.035f),V(.59f,1.05f,.61f));
        b[0].localPosition=V(0,.633f,0);
        for(int i=0;i<2;i++){
            b[11+3*i].localRotation=Quaternion.Euler(-87,0,0);
            b[12+3*i].localRotation=Quaternion.Euler(87,0,0);
            b[5+3*i].localRotation=Quaternion.Euler(-14,0,0);
            b[6+3*i].localRotation=Quaternion.Euler(-43,0,0);
        }
        a.easy.Drape(a);
        yield return null;
        EasyShot("Seat",p+V(2.2f,1.31f,2.3f),p+V(0,.74f,.16f),30);
        chair.gameObject.SetActive(false);Destroy(chair.gameObject);
        BasePose(a,0);a.easy.Drape(a);heroBody.gameObject.SetActive(false);
    }
    IEnumerator DeviceChecks(){
        var restore=JsonUtility.ToJson(r);
        foreach(int hero in new[]{1,2}){
            var trial=new Run();trial.Choose(hero);trial.Begin();LoadRun(trial);
            int id=hero==1?4:6;
            AssertRoom(NoteContents(id)==Run.Noise,"unreadable clue "+hero);
            Use(props["memo"+id]);yield return Shot("Unreadable"+hero);Show("");
            OpenPuzzle(id);yield return Shot("GuessLock"+hero);
            AssertRoom(Legend(id,0)!="×"&&barrels[0],"dial access "+hero);
            Submit();AssertRoom(!r.Done(id)&&rejectedAt>=0,"wrong guess remains locked");
            for(int i=0;i<Run.Answer[id].Length;i++){
                var wheel=controls.Find(c=>c.wheel==i);
                for(int step=0;step<Run.Answer[id][i]-'0';step++)Activate(wheel,1);
            }
            yield return new WaitForSecondsRealtime(.54f);
            AssertRoom(r.Done(id)&&shackle&&shackle.localPosition.y>.4f,"guess unlock "+hero);
            yield return Shot("GuessOpen"+hero);
            yield return new WaitForSecondsRealtime(.6f);
            if(controls.Count>0)Activate(controls[0],1);
            AssertRoom(r.bag.Contains(Run.Rewards[id]),"guess reward "+hero);
        }
        Debug.Log("GUESS INPUT COMPLETE");
        LoadRun(JsonUtility.FromJson<Run>(restore));
        Physics.SyncTransforms();
        for(int i=1;i<=13;i++){
            var page=props["memo"+i].transform;
            var from=page.position+page.parent.forward*1.04f;
            from.y=(i==3||i==8||i==11?3.1f:i==7||i==13?-2.8f:0)+1.59f;
            var view=Quaternion.LookRotation(page.position-from).eulerAngles;
            Place(from-Vector3.up*1.59f,view.y,Mathf.DeltaAngle(0,view.x));
            Walk(0,true);
            AssertRoom(panel=="paper"&&puzzle==i,"memo "+i+" actual "+(target?target.id:"none"));
            if(i==4)yield return Shot("Memo");
            Show("");
        }
        Place(V(7.46f,0,10.04f),90,23);yield return Shot("Cabinet");
        Walk(0,true);AssertRoom(panel=="puzzle"&&puzzle==4,"cupboard click");yield return Shot("Combination");
        for(int i=0;i<3;i++){
            var c=controls.Find(k=>k.wheel==i);
            var uv=detailCam.WorldToViewportPoint(c.pivot.position);
            var selection=PickControl(new Vector2(300+uv.x*1000,850-uv.y*800));
            AssertRoom(c==selection,"wheel ray "+i);
            for(int j=0;j<Run.Answer[4][i]-48;j++)Activate(selection,1);
        }
        yield return new WaitForSeconds(.56f);yield return Shot("Unlock");
        AssertRoom(r.Done(4)&&shackle&&shackle.localPosition.y>.4f,"shackle raised");
        yield return new WaitForSeconds(.56f);yield return Shot("Reward");
        AssertRoom(props["i계단 열쇠"].gameObject.activeInHierarchy,"reward in room");
        Show("");Place(V(7.46f,0,10.01f),90,52);yield return Shot("DrawerReward");
        Walk(0,true);AssertRoom(r.bag.Contains("계단 열쇠")&&!props["i계단 열쇠"].gameObject.activeInHierarchy,"lock reward");
        if(panel=="puzzle")Show("");
        r.Take("배터리");r.Take("태엽축");OpenPuzzle(2);yield return Shot("Sockets");
        Activate(controls[0],1);yield return new WaitForSecondsRealtime(.46f);Activate(controls[0],1);yield return new WaitForSecondsRealtime(.46f);
        yield return Shot("AlarmDetail");AssertRoom(r.Unlocked(2),"two parts");
        r.Take("새 부리 열쇠");OpenPuzzle(3);yield return Shot("InsertBird");Activate(controls[0],1);yield return new WaitForSecondsRealtime(.46f);
        yield return Shot("Symbols");AssertRoom(r.Unlocked(3),"key fit");
        r.digits[3]=Run.Answer[3];r.Solve(3);
        OpenPuzzle(8);yield return Shot("AudioLock");
        OpenPuzzle(10);yield return Shot("Balance");
        r.Take("초");Use(props["heat"]);yield return Shot("Heater");
        r.Take("회전륜");r.Take("띠");r.Take("쇠발");Use(props["lift"]);yield return Shot("Carrier");
        for(int i=0;i<3;i++){Activate(controls[0],1);yield return new WaitForSecondsRealtime(.46f);}
        yield return Shot("Fitted");
        Show("");pickupTime=0;Place(V(9,-2.8f,9.324f),0,15);yield return Shot("LiftFitted");
        for(int i=5;i<=7;i++)AssertRoom(mounts[Run.Rewards[i]].gameObject.activeInHierarchy,"mounted "+i);
        r.Take("방송 엽서");r.Take("예약표");OpenPuzzle(11);yield return Shot("Documents");
        for(int j=0;j<2;j++){Activate(controls[0],1);yield return new WaitForSecondsRealtime(.46f);}
        yield return Shot("Recorder");
        AssertRoom(barrels[6],"recorder after documents");
        LoadRun(JsonUtility.FromJson<Run>(restore));
    }
    void AimBath(Vector3 pos,Vector3 point,string id){
        var aim=Quaternion.LookRotation(point-pos-Vector3.up*1.59f).eulerAngles;
        Place(pos,aim.y,aim.x);
        Physics.SyncTransforms();Walk(0,true);
        if(id!="flush")AssertRoom(panel=="bath"&&bathFixture==id,"bath choice "+id);
        else AssertRoom(target&&target.id==id,"bathroom use "+id+" actual "+(target?target.id:"none"));
    }
    void CheckOutlinedLabels(int first,string shot){
        for(int i=first;i<first+2;i++){
            var edge=texts[i].GetComponent<UnityEngine.UI.Outline>();
            AssertRoom(texts[i].color==Color.white&&edge&&edge.enabled&&edge.effectColor==Color.black,"outlined text "+shot);
        }
    }
    void CheckChoices(string shot){
        AssertRoom(lastCount==2&&tn==2&&bn==0&&texts[0].text==(atSink?"손 씻기":washing?"씻기":"변기 사용하기")
            &&texts[1].text==(bathFixture=="seat"?"뚜껑 닫기":"물 잠그기"),"bath text only "+shot);
        CheckOutlinedLabels(0,shot);
    }
    IEnumerator SinkCheck(string shot,int role){
        var pos=body.position;int savedHero=r.hero;string held=r.held;
        r.hero=role;r.held=role==1?"배터리":held;Hands();Sync();
        yield return Shot(shot+"Choice");CheckChoices(shot);
        BeginBathFilm();
        AssertRoom(rinsing&&tapOn&&!club.gameObject.activeSelf&&(!inHand||!inHand.gameObject.activeSelf),"empty hands "+shot);
        bathTime=.62f;yield return Shot(shot+"Wet");
        bathTime=1.13f;yield return Shot(shot+"Rub");
        AssertRoom(splash.gameObject.activeSelf&&tapStream.localScale.y<streamScale.y,"water contact "+shot);
        bathTime=1.75f;yield return Shot(shot+"Turn");
        bathTime=2.68f;yield return Shot(shot+"Rinse");
        if(role==2)FinishBathFilm();
        else bathTime=WashDuration;
        yield return null;yield return null;
        yield return new WaitForSeconds(.23f);
        AssertRoom(!tapOn&&!tapStream.gameObject.activeSelf&&panel==""&&body.position==pos&&(!inHand||inHand.gameObject.activeSelf),"sink return "+shot);
        if(role==1)AssertRoom(inHand&&r.held=="배터리"&&inHand.gameObject.activeSelf,"item restored after washing");
        r.held=held;r.hero=savedHero;Hands();Sync();
    }
    IEnumerator BathFilmCheck(string shot,int role){
        var pos=body.position;int savedHero=r.hero;string held=r.held;
        r.hero=role;Hands();Sync();
        yield return Shot(shot+"Choice");
        CheckChoices(shot);
        BeginBathFilm();
        AssertRoom(bathActor&&bathActor.role==role&&bathShout&&bathSigh,"bath cast and audio "+shot);
        yield return Shot(shot+"Wide");
        bathTime=.87f;yield return Shot(shot+"Look");
        AssertRoom(bathSpoke&&bathSpeech.clip==bathShout,"reaction voice "+shot);
        bathTime=1.225f;yield return Shot(shot+"Swing");
        bathTime=1.356f;yield return Shot(shot+"Punch");
        AssertRoom(bathWind&&bathTime<BathImpact,"camera gesture "+shot);
        var center=bathCam.WorldToViewportPoint(BathKnuckles());
        AssertRoom(Vector2.Distance(new Vector2(center.x,center.y),new Vector2(.5f,.5f))<.03f&&center.z>bathCam.nearClipPlane,"centered fist "+shot);
        bathTime=1.51f;yield return Shot(shot+"Black");
        AssertRoom(bathHit&&(washing?!running:!raised),"cut to black "+shot);
        yield return new WaitForSeconds(1.14f);
        AssertRoom(washing?!fallingWater.gameObject.activeSelf:lidOpen==0&&flushAge<2.19f,"fixture after cut "+shot);
        yield return Shot(shot+"Back");
        AssertRoom(panel==""&&!bathActor&&subtitle==ReliefLine&&bathSpeech.clip==bathSigh&&body.position==pos&&r.held==held,"return to first person "+shot);
        bathSpeech.Stop();subTime=0;r.hero=savedHero;Hands();Sync();
    }
    IEnumerator BathCheck(bool home){
        var here=home?V(2.13f,0,-2.01f):V(2.24f,0,8.62f);
        AimBath(here,lid.TransformPoint(V(0,0,.18f)),"seat");
        yield return new WaitForSeconds(.72f);
        Show("");
        AimBath(here,flushButton.position,"flush");
        AssertRoom(raised&&lidOpen==1&&flushAge<2,"toilet");
        if(!home){Place(V(2.07f,0,8.63f),90,48);yield return Shot("Flush");}
        AimBath(here,toilet.transform.TransformPoint(V(0,.345f,.105f)),"seat");
        yield return BathFilmCheck(home?"HomeSeat":"HouseSeat",home?2:1);
        var spot=home?V(2,0,-2.37f):V(1.47f,0,8.67f);
        AimBath(spot,tapLever.position,"tap");yield return new WaitForSeconds(.28f);
        AssertRoom(tapFlow==1&&tapStream.gameObject.activeSelf,"sink on");
        if(!home)yield return Shot("Faucet");
        CloseFixture();
        AimBath(spot,tapLever.position,"tap");
        yield return SinkCheck(home?"HomeHands":"HouseHands",home?0:3);
        AimBath(spot,tapLever.position,"tap");yield return new WaitForSeconds(.24f);
        yield return SinkCheck(home?"VarsityHands":"AthleteHands",home?2:1);
        spot=home?V(2,0,-2.3f):V(2.06f,0,10.86f);
        AimBath(spot,valve.position,"spray");
        yield return new WaitForSeconds(.49f);
        Show("");
        if(!home){Place(spot,90,8);yield return Shot("Shower");}
        AssertRoom(showerFlow==1&&fallingWater.gameObject.activeSelf&&tapFlow==0,"shower");
        AimBath(spot,valve.position,"spray");
        yield return BathFilmCheck(home?"HomeWash":"HouseWash",home?0:3);
        yield return new WaitForSeconds(.45f);
        AssertRoom(!fallingWater.gameObject.activeSelf,"water stopped");
        Debug.Log("BATHROOM CHECK COMPLETE "+(home?"home":"house"));
    }
    bool samplingMeal;
    IEnumerator CheckMeals(){
        samplingMeal=true;
        var original=JsonUtility.ToJson(r);
        IEnumerator TryMeal(string id,int hero){
            var food=portions.Find(f=>f.id==id);
            r.hero=hero;r.energy=0;r.since=-4;Hands();Sync();
            var from=V(5.5f,0,8.21f);
            var view=Quaternion.LookRotation(food.hit.bounds.center-from-Vector3.up*1.59f).eulerAngles;
            Place(from,view.y,Mathf.DeltaAngle(0,view.x));Physics.SyncTransforms();
            Walk(0,true);AssertRoom(panel=="meal"&&meal==food,"eat "+id);
            if(panel!="meal")yield break;
            mealTime=.33f;yield return Shot("Lift"+hero+id);
            mealTime=.775f;yield return Shot("Bite"+id);
            if(ill)yield return Shot("Burger"+hero);
            if(id=="soda1"){mealTime=1.62f;yield return Shot("Chug");AssertRoom(gulps==3,"three gulps");}
            if(ill){
                foreach(float t in new[]{1.84f,2.65f,3.88f,4.91f,5.99f,7.44f,8.06f,9.15f}){
                    mealTime=t;yield return Shot("Sick"+hero+"_"+Mathf.RoundToInt(t*100));
                }
                AssertRoom(r.Has("bath")&&relieved&&flushed&&seated,"bathroom sequence");
            }
            mealTime=10;yield return null;yield return null;
            AssertRoom(panel==""&&r.Has(id)&&!food.gameObject.activeSelf,"consumed "+id);
            float expected=Run.Max[hero]*(ill?0:food.kind==MealKind.Soda?1:.1f);
            AssertRoom(Mathf.Abs(r.energy-expected)<.01f&&subtitle==reactions[ill?3:(int)food.kind],"food effect "+id);
            if(ill)AssertRoom(Vector3.Distance(body.position,V(2.12f,0,8.62f))<.06f&&duck==0,"toilet return");
            yield return Shot("Ate"+id);
        }
        yield return TryMeal("soda1",1);
        yield return TryMeal("soda2",0);
        yield return TryMeal("soda0",3);
        yield return TryMeal("frozen0",2);
        yield return TryMeal("badBurger",3);
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(!portions.Exists(f=>r.Has(f.id))&&portions.Count==3,"saved food");
        LoadRun(JsonUtility.FromJson<Run>(original));
        yield return TryMeal("frozen1",0);
        yield return TryMeal("badBurger",0);
        LoadRun(JsonUtility.FromJson<Run>(original));
        // Real time, including automatic doors, sound cues and the end of the cutaway.
        samplingMeal=false;
        r.hero=1;r.energy=48;Hands();Sync();
        r.flags.Remove("bath");Sync(true);
        Eat(portions.Find(f=>f.kind==MealKind.Spoiled));
        float start=Time.realtimeSinceStartup;
        IEnumerator Until(float time){
            while(panel=="meal"&&mealTime<time&&Time.realtimeSinceStartup-start<14)yield return null;
        }
        yield return Until(5.02f);
        AssertRoom(props["bath"].progress==1,"bathroom open before arrival");
        yield return Until(5.82f);yield return Shot("BathroomRun");
        yield return Until(7.35f);
        AssertRoom(lidOpen==1&&raised,"seat open before sitting");
        yield return Shot("BathroomSit");
        yield return Until(9.02f);yield return Shot("BathroomRelief");
        yield return Until(10);
        AssertRoom(panel==""&&r.energy==0&&r.held=="야구방망이"&&r.Has("badBurger")&&!raised,"real time return");
        LoadRun(JsonUtility.FromJson<Run>(original));
        Eat(portions.Find(f=>f.kind==MealKind.Spoiled));FinishMeal();
        AssertRoom(r.energy==0&&r.Has("badBurger")&&panel==""&&r.Has("bath"),"skip applies effect");
        LoadRun(JsonUtility.FromJson<Run>(original));
        Debug.Log("FOOD CHECK COMPLETE");
    }
    IEnumerator CheckRoom(){
        cam.targetTexture=new RenderTexture(1056,594,24);
        canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=.044f;
        TestRules();
        yield return Shot("Title");
        LoadRun(new Run());yield return Shot("Home");
        AssertRoom(settingsGear&&settingsGear.width>=64,"loaded settings gear");
        Intro(.7f);yield return Shot("IntroKeys");
        AssertRoom(subtitle=="CTRL 버튼 / C 버튼으로 웅크릴 수 있습니다","intro keys");
        subTime=0;Intro(.02f);yield return Shot("IntroGoal");
        AssertRoom(subtitle=="화장실로 가자"&&introStage==0,"intro objective");
        Place(V(4.60f,0,-.65f),90,12);yield return Shot("HomeDoor");Walk(0,true);
        AssertRoom(!r.Has("leave"),"requires mirror");
        r.Choose(0);Hands();Walk(0,true);
        yield return new WaitForSeconds(.65f);
        AssertRoom(props["leave"].progress==1,"animated home door");
        yield return Shot("HomeExit");
        var continuing=JsonUtility.FromJson<Run>(JsonUtility.ToJson(r));
        LoadRun(continuing);AssertRoom(props["leave"].progress==1,"restore open door");
        for(int i=0;i<31;i++)Move(Vector3.right*.055f);Walk(0);AssertRoom(r.phase=="forest","restored entrance pass");
        LoadRun(new Run());
        Place(V(2,0,-2.46f),180);Physics.SyncTransforms();Walk(1);
        yield return Shot("Silhouette");
        AssertRoom(panel==""&&reflectionBody&&reflectedHero==-1,"mirror awaits click");
        Walk(0,true);AssertRoom(panel=="mirror","open mirror");yield return Shot("Mirror");
        for(int i=0;i<4;i++){pick=i;Preview();yield return Shot("Mirror"+i);portrait.localEulerAngles=V(0,i==0?90:84,0);previewCam.Render();yield return Shot("Side"+i);}
        for(int i=0;i<4;i++){
            pick=i;ChooseAppearance();yield return Shot("Reflection"+i);
            AssertRoom(reflectedHero==i&&reflectionBody.role==i,"reflection "+i);
        }
        Place(V(2.27f,0,-2.51f),193);yield return Shot("ReflectionSide");
        Bend(1,true);yield return Shot("ReflectionLow");Bend(1,true);yield return BathCheck(true);
        r.Choose(3);r.phase="forest";r.pos=Vector3.zero;r.yaw=0;LoadRun(r);yield return Shot("Forest");
        for(int h=0;h<4;h++){
            r.Choose(h);r.phase="forest";LoadRun(r);
            Place(V(0,0,1),0);walk=1;yield return Shot("Walk"+h);
            if(h==0){
                yield return InspectEasy();
                foreach(var rFigure in robes){
                    var actor=rFigure.GetComponent<Actor>();
                    AssertRoom(actor.bone[4].Find("Hood and mask/Full mask")&&rFigure.Find("Robe"+actor.role),"forest costume");
                }
            }
            for(int j=0;j<2;j++){
                var hand=palms[j];
                if(h==0){
                    AssertRoom(Vector3.Dot(-hand.up,eye.forward)>.8f,"Easy open fingers");
                    continue;
                }
                AssertRoom(Vector3.Dot(hand.forward,eye.up)<-.9f&&Vector3.Dot(hand.up,eye.forward)>.9f,"palm down "+h+"/"+j);
                AssertRoom(Vector3.Dot(hand.TransformVector(Vector3.right),eye.right)*(j==0?1:-1)>0,"hand side "+h+"/"+j);
            }
            r.held="야구방망이";Sync();yield return Shot("Grip"+h);if(h==0)CheckEasyContact(0);
            two=true;yield return Shot("Two"+h);
            if(h==0)for(int j=0;j<2;j++){
                CheckEasyContact(j);
                var at=club.InverseTransformPoint(palms[j].TransformPoint(GripLocal(j==0?1:-1)));
                AssertRoom(new Vector2(at.x,at.z).magnitude<.003f&&at.y>-.43f&&at.y<-.18f,"Easy grip "+j);
            }
            two=false;r.held="";
            r.phase="abduct";ResetView();StartFilm();
            if(h==0){elapsed=-2;Movie(0);yield return Shot("Message");}
            elapsed=1.34f;Movie(0);yield return Shot("Approach"+h);
            elapsed=AmbushLead+.56f;Abduction(elapsed);yield return Shot("Fall"+h);
            AssertRoom(!filmProp.gameObject.activeSelf&&filmCue,"ambush cue "+h);
            if(h==0){
                elapsed=AmbushLead+1.44f;Abduction(elapsed);
                yield return null;yield return new WaitForEndOfFrame();EasyShot("Fall",V(-2.25f,1.18f,4.03f),V(0,.28f,4.03f),55);
            }
            elapsed=AmbushLead+2.26f;Abduction(elapsed);yield return Shot("Reach"+h);
            elapsed=AmbushLead+3.37f;Abduction(elapsed);yield return Shot("Pull"+h);
            elapsed=AmbushLead+4.75f;Abduction(elapsed);yield return Shot("Drag"+h);
            elapsed=AmbushLead+5.89f;Abduction(elapsed);yield return Shot("Van"+h);
            var vehicle=forestVan.GetComponentInChildren<MeshRenderer>();
            AssertRoom(vehicle&&vehicle.name=="compact-cargo-van","intro van "+h);
            foreach(var point in new[]{vehicle.bounds.center,forestVan.position+Vector3.up,heroBody.position}){
                var view=cam.WorldToViewportPoint(point);
                AssertRoom(view.z>0&&view.x>.04f&&view.x<.96f&&view.y>.12f&&view.y<.88f,"van framing "+h);
            }
            foreach(var actor in robes)AssertRoom(forestVan.InverseTransformPoint(actor.position).z<-.35f,"van clearance "+h);
            if(h==0){
                var ratio=cam.aspect;
                cam.aspect=4f/3;Abduction(elapsed);
                foreach(var v in vehicle.GetComponent<MeshFilter>().sharedMesh.vertices){
                    var uv=cam.WorldToViewportPoint(vehicle.transform.TransformPoint(v));
                    if(uv.x<.004f||uv.x>.996f||uv.y<.09f||uv.y>.91f){AssertRoom(false,"van cropped at 4:3 "+uv);break;}
                }
                cam.aspect=ratio;
            }
        }
        BeginTV();yield return Shot("TV");
        var broadcastView=eye.rotation;
        AssertRoom(studio&&studio.gameObject.activeInHierarchy&&presenter&&signal.IsCreated(),"TV actor feed");
        AssertRoom(studio.GetComponentsInChildren<Actor>(true).Length==1,"single TV presenter");
        AssertRoom(presenter.bone[4].Find("Hood and mask/Full mask")&&presenter.transform.Find("Robe"+presenter.role),"studio costume");
        elapsed=4;yield return Shot("TV2");
        RenderTexture.active=signal;
        var feed=new Texture2D(signal.width,signal.height,TextureFormat.RGB24,false);
        feed.ReadPixels(new Rect(0,0,signal.width,signal.height),0,0);feed.Apply();RenderTexture.active=null;
        File.WriteAllBytes("Logs/MaskedCast.png",feed.EncodeToPNG());Destroy(feed);
        for(int i=1;i<=8;i++){
            elapsed=nextLine+.01f;Movie(0);
            AssertRoom(r.phase=="tv"&&subIndex==i&&voice.clip==script["tv"+i].clip,"TV dialogue "+i);
            AssertRoom(Quaternion.Angle(eye.rotation,broadcastView)<.05f,"fixed PC broadcast view");
        }
        elapsed=nextLine+.01f;Movie(0);
        AssertRoom(r.phase=="play"&&!studio.gameObject.activeSelf,"TV stops");yield return Shot("Living");
        var startView=eye.rotation;
        for(int sweep=0;sweep<100;sweep++){
            LookPC(135,57);LookPC(135,-57);
            LookPC(45,-57);LookPC(45,57);
            AssertRoom(Mathf.Abs(eye.right.y)<.00001f&&Quaternion.Angle(startView,eye.rotation)<.05f,"level PC view after full turns");
        }
        LookPC(90,200);
        AssertRoom(r.pitch==82&&Mathf.Abs(eye.right.y)<.00001f&&eye.up.y>0,"PC pitch limit");
        LookPC(-90,-400);
        AssertRoom(r.pitch==-82&&Mathf.Abs(eye.right.y)<.00001f&&eye.up.y>0,"PC reverse pitch limit");
        Debug.Log("PC CAMERA CHECK COMPLETE");
        Place(V(5.03f,0,5.31f),48,0);yield return Shot("HallNorth");
        Place(V(10.9f,0,6.67f),248,0);yield return Shot("HallSouth");
        Place(V(1.6f,0,1.33f),180,14);Walk(0,true);AssertRoom(!r.Has("front")&&panel=="key","locked front door");Show("");
        r.Take("현관 열쇠");Walk(0,true);yield return Shot("KeyInsert");Activate(controls[0],1);yield return new WaitForSeconds(1.07f);AssertRoom(props["front"].progress==1,"front door animation");yield return Shot("FrontExit");
        Place(V(2.3f,0,3.56f),104,10);yield return Shot("Sofa");
        Place(V(1.74f,0,7.74f),-10,12);yield return Shot("Bathroom");
        Place(V(1.47f,0,8.67f),-90,2);yield return Shot("BathMirror");
        AssertRoom(reflectionBody&&reflectedHero==r.hero,"bath reflection");
        r.held="야구방망이";two=true;Sync();yield return Shot("MirrorHands");two=false;r.held="";Sync();
        Place(V(2.07f,0,8.63f),90,51);yield return Shot("Toilet");
        yield return BathCheck(false);
        Place(V(9.55f,0,4.1f),171,10);yield return Shot("Bed");
        Place(V(11.16f,0,3.22f),0,27);yield return Shot("Chest");
        OpenPuzzle(1);yield return Shot("Puzzle");Show("");
        yield return DeviceChecks();
        Place(V(6.42f,0,7.52f),0,12);yield return Shot("Kitchen");
        Place(V(6.18f,0,9.13f),-61,6);yield return Shot("KitchenWest");
        Place(V(6.24f,0,9.98f),-15,14);yield return Shot("KitchenSink");
        var upperDoors=leaves.FindAll(l=>l.owner.id.StartsWith("upperKitchen"));
        AssertRoom(upperDoors.Count==6,"kitchen cupboard doors");
        var pair=upperDoors.FindAll(l=>l.owner.id=="upperKitchen2");
        foreach(var door in pair){Toggle(door);Slide(door,1);}
        Place(V(6.53f,0,10.23f),0,-9);yield return Shot("KitchenCupboard");
        foreach(var door in pair){Toggle(door);Slide(door,1);}
        r.Take("야구방망이");Sync();Place(V(5.48f,0,8.21f),-90,0);Physics.SyncTransforms();
        Walk(0,true,true);AssertRoom(target is Leaf&&r.cool==0,"armed freezer priority");
        MoveDoors(1);Physics.SyncTransforms();yield return Shot("Freezer");
        Bend(1,true);AssertRoom(eye.localPosition.y<1&&player.height<1,"crouch");
        Walk(0,true);MoveDoors(1);Physics.SyncTransforms();yield return Shot("Fridge");
        AssertRoom(leaves.FindAll(l=>l.owner.id=="fridge"&&l.open).Count==2,"both fridge doors");
        Bend(1,true);AssertRoom(eye.localPosition.y>1.5f,"stand");
        yield return CheckMeals();
        int count=0;
        foreach(var leaf in leaves){
            if(leaf.p>0){AssertRoom(Locked(leaf),"lock "+leaf.id);continue;}
            bool before=leaf.open;Toggle(leaf);Slide(leaf,1);
            AssertRoom(before!=leaf.open&&leaf.progress==(before?0:1),"panel "+leaf.id);
            Toggle(leaf);Slide(leaf,1);count++;
        }
        Debug.Log("STORAGE COMPLETE "+count);
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(leaves.FindAll(l=>l.owner.id=="fridge"&&l.progress==1).Count==2,"restored fridge");
        Physics.SyncTransforms();
        Place(V(10.80f,0,3.2f),0,38);Walk(0,true);MoveDoors(1);Physics.SyncTransforms();yield return Shot("Drawer");
        AssertRoom(target is Leaf&&((Leaf)target).open,"armed open drawer");
        Walk(0,true);MoveDoors(1);Physics.SyncTransforms();AssertRoom(target is Leaf&&!((Leaf)target).open,"close drawer");
        Place(V(5.22f,0,1.51f),0,40);Walk(0,true);AssertRoom(r.bag.Contains("초")&&r.held=="야구방망이","pickup armed");
        AssertRoom(ShowPickupNotice&&pickupText=="초를 획득했다.","pickup notice");
        yield return Shot("Pickup");CheckOutlinedLabels(tn-2,"pickup");
        ToggleBag();yield return Shot("NewItem");
        AssertRoom(panel=="bag"&&selected=="초"&&!ShowPickupNotice,"new item focus");
        ToggleBag();AssertRoom(panel==""&&!ShowPickupNotice,"bag close");
        Place(V(11.15f,0,3.19f),0,36);Walk(0,false,true);AssertRoom(r.Wound("p1")==0,"windup");AdvanceSwing(.21f);
        AssertRoom(r.Wound("p1")>0&&StaminaFraction<1,"impact and stamina");r.Hit("p1",55,28,1);Sync();yield return Shot("Cracks");
        r.Tick(15);AssertRoom(StaminaFraction==1,"stamina recovery");
        r.Hit("p1",55,25,1);Sync();yield return new WaitForSeconds(.33f);yield return Shot("Breaking");
        yield return new WaitForSeconds(.76f);yield return Shot("Debris");
        r.held="";Sync();
        Warp(13,3.1f,2.6f,-90);yield return Shot("Attic");
        Place(V(11.19f,0,3.19f),0,65);yield return Shot("BlueDrop");
        Walk(0,true);AssertRoom(r.bag.Contains("배터리")&&!props["i배터리"].gameObject.activeSelf,"recover highlighted drop");
        pickupTime=0;
        Warp(12,-2.8f,9.65f,-76);yield return Shot("Basement");
        Place(V(9.57f,-2.8f,9.68f),209,16);yield return Shot("Workshop");
        Place(V(9.65f,-2.8f,9.22f),22,14);yield return Shot("LiftRoom");
        r.Mark("stairs");MoveDoors(1);
        Place(V(12.84f,0,9),85,38);yield return Shot("Stairs");
        Place(V(15.29f,-1.4f,10.89f),-90,29);yield return Shot("StairsLower");
        Place(V(11.52f,-2.8f,10.72f),91,-7);yield return Shot("StairsUp");
        OptionsMenu();float paused=r.left;r.lift=0;yield return Shot("Settings");AssertRoom(paused==r.left&&r.lift==0,"settings pause");Show("");
        r.left=.01f;yield return new WaitForSeconds(.1f);yield return Shot("Fail");
        if(r.phase!="end")Debug.LogError("Timeout");
        elapsed=2.73f;Movie(0);yield return Shot("BasementMist");
        AssertRoom(eye.position.y<0&&haze&&world.name=="house","mist stays in basement");
        PathTest();
        foreach(var spoken in script)AssertRoom(spoken.Value.clip,"missing dialogue "+spoken.Key);
        for(int h=0;h<4;h++)for(int f=0;f<2;f++){
            var end=new Run();end.Choose(h);end.Begin();LoadRun(end);
            if(h==3||h==1)r.Take("녹음테이프");
            if(h>=2)r.Mark("done11");
            r.left=f==1?0:1491;r.Finish(f==1?"시간 초과":h%2==0?"현관":"지하 운반문");End();
            if(f==1){
                elapsed=2.45f;Movie(0);if(h==0)yield return Shot("Mist");
                elapsed=7.22f;Movie(0);yield return Shot("Pier"+h);
                AssertRoom(shoreBuilt&&heroBody.gameObject.activeSelf&&cuffs&&robes.Length==3,"pier cast");
                elapsed=10.71f;Movie(0);if(h==1)yield return Shot("Dock");
                elapsed=11.95f;Movie(0);yield return Shot("Throw"+h);
                elapsed=12.59f;Movie(0);if(h==0)yield return Shot("Splash");
                AssertRoom(impact,"water cue");
                elapsed=17;Movie(0);if(h==1)yield return Shot("NextRequest");
            }else{
                elapsed=2;Movie(0);if(h==0)yield return Shot("Promise");
                elapsed=9;Movie(0);yield return Shot("End"+h+"-"+f);
                elapsed=20;Movie(0);yield return Shot("Record"+h);
                elapsed=25.6f;Movie(0);if(h==3)yield return Shot("Reunion");
            }
            elapsed=(f==1?FailureLength:SuccessLength)+.1f;Movie(0);
            AssertRoom(r.phase=="result"&&!filmMode&&!voice.isPlaying,"end");
        }
        yield return Shot("Result");
        Retry();Show("bag");r.left=.001f;yield return new WaitForSeconds(.15f);
        AssertRoom(r.phase=="end"&&panel==""&&haze,"timeout closes bag");
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="result"&&!haze&&!voice.isPlaying&&!cinemaSound.isPlaying,"skip during gas");
        Retry();r.left=0;r.Finish("시간 초과");End();elapsed=7.1f;Movie(0);
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="result"&&!lakeRoot.gameObject.activeSelf&&!filmMode,"skip at pier");
        r=new Run();r.Choose(1);BeginTV();xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="play"&&r.left==1800&&!voice.isPlaying,"skip TV");
        Debug.Log("STORY CHECK COMPLETE");
        Retry();Collect("방송 엽서");ToggleBag();yield return Shot("Bag");ToggleBag();
        Collect("태엽축");AssertRoom(pickupText=="태엽축을 획득했다.","item particle");
        pickupTime=0;Collect("태엽축");AssertRoom(!ShowPickupNotice,"duplicate notice");
        Collect("예약표");OpenPuzzle(11);r.digits[11]=Run.Answer[11];Submit();
        AssertRoom(ShowPickupNotice&&pickupText=="방송 메모를 획득했다.","broadcast reward");
        yield return Shot("BroadcastReward");CheckOutlinedLabels(tn-2,"reward");
        ToggleBag();AssertRoom(panel=="bag"&&selected=="방송 메모","broadcast selection");
        Debug.Log("PICKUP CHECK COMPLETE");
        yield return CheckXRComfort();
        Debug.Log("ROOM CHECK COMPLETE");Application.Quit();
    }
    IEnumerator CheckXRComfort(){
        // Exercise the same movement code without requiring a connected headset.
        Retry();cfg.ComfortDefaults();ResetXRMove();
        OptionsMenu();tab=4;yield return Shot("VRSettings");Show("");
        var priorMask=cam.cullingMask;filmMode=true;
        IsolateScreen(cam);
        AssertRoom((cam.cullingMask&1)==0&&(cam.cullingMask&(1<<5))!=0,"VR cinema isolates scenery");
        RestoreScene(cam);filmMode=false;
        AssertRoom(cam.cullingMask==priorMask,"VR cinema restores view");
        Place(V(6.4f,0,6),90);Physics.SyncTransforms();
        var start=body.position;
        void Frames(Vector2 axis,float turn=0,int count=30){
            for(int i=0;i<count;i++)DriveXR(.01f,axis,turn,false);
        }
        Frames(Vector2.up);
        AssertRoom(body.position==start,"VR neutral input after menu");
        Frames(Vector2.zero);
        Frames(Vector2.up,0,6);
        AssertRoom(body.position==start&&BlinkAlpha>0,"VR fade before step");
        Frames(Vector2.up,0,3);
        AssertRoom(BlinkAlpha>.99f&&body.position.x>start.x+.8f,"VR relocate while hidden");
        var landed=body.position;
        Frames(Vector2.up);Frames(Vector2.up*.49f);Frames(Vector2.up);
        AssertRoom(body.position==landed,"VR no repeated step");
        Frames(Vector2.zero);
        var head=V(.33f,1.76f,.18f);
        SetOrigin(Vector3.up*1.59f,true);SetHeadPose(head,Quaternion.Euler(21,14,18));
        var view=eye.position;
        AssertRoom(Vector3.Distance(eye.localPosition,head)<.001f,"VR head translation");
        Frames(Vector2.zero,1);Frames(Vector2.zero,1);
        SetHeadPose(head,Quaternion.Euler(21,14,18));
        AssertRoom(Mathf.Abs(r.yaw-120)<.01f&&(eye.position-view).magnitude<.001f,"VR turn about leaned head");
        Frames(Vector2.zero);
        DriveXR(.01f,Vector2.zero,0,true);Frames(Vector2.zero);
        AssertRoom(duck==1&&Mathf.Abs(eye.position.y-view.y+.7f)<.001f,"VR blink crouch");
        DriveXR(.01f,Vector2.zero,0,true);Frames(Vector2.zero);
        AssertRoom(duck==0&&(eye.position-view).magnitude<.001f,"VR stand");
        cfg.teleport=false;cfg.turn=2;
        Frames(Vector2.up*.15f,.13f);
        AssertRoom(body.position==landed&&Mathf.Abs(r.yaw-120)<.01f,"VR stick dead zone");
        Frames(Vector2.zero,1);AssertRoom(edgeGoal>.99f&&r.yaw>130,"VR smooth turn shade");
        Frames(Vector2.zero);AssertRoom(edgeGoal==0,"VR clear at rest");
        var beforeMove=body.position;
        Frames(Vector2.up,0,20);
        AssertRoom(Mathf.Abs((body.position-beforeMove).magnitude-.25f)<.025f,"VR smooth walk speed");
        cfg.ComfortDefaults();
        Place(V(1.6f,0,.66f),180);Physics.SyncTransforms();
        Frames(Vector2.up);AssertRoom(body.position.z>.1f,"VR closed front door");
        r.Mark("stairs");MoveDoors(1);
        Place(V(12.83f,0,9),90);Physics.SyncTransforms();Frames(Vector2.zero);Frames(Vector2.up);
        AssertRoom(Mathf.Abs(body.position.y+1.4f)<.02f,"VR upper flight");
        Place(V(15.27f,-1.4f,10.9f),-90);Physics.SyncTransforms();Frames(Vector2.zero);Frames(Vector2.up);
        AssertRoom(Mathf.Abs(body.position.y+2.8f)<.02f,"VR lower flight");
        Frames(Vector2.zero);Frames(Vector2.down);
        AssertRoom(Mathf.Abs(body.position.y+1.4f)<.02f,"VR return to landing");
        Place(V(15.27f,-1.4f,9),-90);Physics.SyncTransforms();Frames(Vector2.zero);Frames(Vector2.up);
        AssertRoom(Mathf.Abs(body.position.y)<.02f,"VR return upstairs");
        Place(V(6.42f,0,7.52f),0,12);CreateComfortScreen();
        AssertRoom(comfortMat.shader.isSupported,"VR mask shader");
        SetXRMask(0,1);yield return Shot("VRVignette");
        SetXRMask(1,0);yield return Shot("VRBlink");
        SetXRMask(0,0);yield return Shot("VRRest");
        AssertRoom(!comfortScreen.enabled,"VR clear screen");
        Debug.Log("VR COMFORT CHECK COMPLETE");
    }
}
