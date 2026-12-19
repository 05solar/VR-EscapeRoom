using System.Collections;
using System.IO;
using UnityEngine;
public partial class Spring {
    IEnumerator Shot(string name){
        fade=0;yield return null;yield return null;yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();cam.Render();
        RenderTexture.active=cam.targetTexture;
        var tex=new Texture2D(cam.pixelWidth,cam.pixelHeight,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,tex.width,tex.height),0,0);tex.Apply();RenderTexture.active=null;
        File.WriteAllBytes("Logs/"+name+".png",tex.EncodeToPNG());Destroy(tex);
        if(!vr){
            bool mission=panel==""&&(r.phase=="home"||r.phase=="forest");
            bool skippable=panel=="screening"||panel=="meal"||panel==""&&
                (r.phase=="news"||r.phase=="abduct"||r.phase=="tv"||r.phase=="end");
            if(mission||skippable){
                var label=texts.GetRange(0,tn).Find(t=>t.text==(mission?HomeObjective:SkipPrompt));
                AssertRoom(label,"HUD text "+name);
                if(label){
                    var p=label.rectTransform.anchoredPosition;
                    var outline=label.GetComponent<UnityEngine.UI.Outline>();
                    AssertRoom(outline&&outline.enabled&&outline.effectColor==Color.black&&
                        (mission?p.x<0&&p.y>350&&label.color==C(MissionColor):p.x>480&&p.y< -350&&label.alignment==TextAnchor.MiddleRight),
                        "HUD corner and style "+name);
                }
            }
        }
        Debug.Log("Shot "+name);
    }
    static void AssertRoom(bool ok,string detail){if(!ok)Debug.LogError("TEST FAILED "+detail);}
    void CheckDialogue(){
        var label=texts[tn-1];
        var outline=label.GetComponent<UnityEngine.UI.Outline>();
        AssertRoom(label.text==subtitle&&label.color==Color.white&&outline&&outline.enabled&&outline.effectColor==Color.black,"outlined dialogue "+subtitle);
        AssertRoom(bn==0,"no dialogue background or letterbox "+subtitle);
    }
    void CheckBedroomTV(){
        CheckDialogue();
        var center=bedroomPanel.position;
        foreach(int x in new[]{-1,1})foreach(int y in new[]{-1,1}){
            var corner=cam.WorldToViewportPoint(center+V(0,y*.39f,x*.672f));
            AssertRoom(corner.z>0&&corner.x>.05f&&corner.x<.95f&&corner.y>.13f&&corner.y<.96f,"visible TV frame "+corner);
        }
        AssertRoom(bedroomPanel.gameObject.activeInHierarchy&&newsMonitor.mainTexture==newsFeed&&newsFeed.IsCreated(),"live bedroom television");
    }
    static void LoadDocuments(Run state){
        state.Mark("read/방송 엽서");state.Mark("read/예약표");
    }
    static void WeighBoth(Run state){
        state.bowl=2;state.weights=5;
        AssertRoom(!state.RecordMass()&&!state.Solve(10),"second envelope cannot be first");
        state.weights=6;AssertRoom(state.RecordMass()&&!state.Solve(10),"weigh A only");
        state.weights=5;AssertRoom(state.RecordMass(),"weigh B");
    }
    static void InstallHand(Run state){
        AssertRoom(!state.Unlocked(2),"clock hand absent");
        state.Take("황동 분침");state.Fit("황동 분침");
    }
    void TestRules(){
        AssertRoom(font==Resources.Load<Font>("Gamdasal")&&font.dynamic&&font.HasCharacter('깬')&&font.HasCharacter('－'),"bundled Korean font");
        var previousRun=r;
        for(int h=0;h<4;h++)for(int evidence=0;evidence<4;evidence++){
            r=new Run();r.Choose(h);r.Begin();
            if((evidence&1)!=0)r.Take(TapeName);
            if((evidence&2)!=0)r.Mark("done11");
            foreach(var exit in new[]{"현관","지하 운반문"}){
                var expected=evidence!=0?"범인 검거":exit=="현관"?"현관 탈출":"지하 탈출";
                r.result=exit;
                AssertRoom(EndingTitle()==expected,"ending "+exit+"/"+expected);
                for(int j=0;j<14;j++)r.Hit("test"+j,1,2);
                AssertRoom(r.FurnitureCount==14&&EndingTitle()==expected,"14 retains route");
                r.Hit("test14",1,2);r.Hit("test14",1,2);
                AssertRoom(r.FurnitureCount==15&&EndingTitle().StartsWith("파괴왕"),"15 overrides route");
                for(int j=0;j<15;j++)r.flags.Remove("brokentest"+j);
            }
            r.result="시간 초과";AssertRoom(EndingTitle()=="배드 엔딩","timeout overrides evidence");
        }
        r=previousRun;
        Debug.Log("ALL ENDING TITLES COMPLETE");
        var legacy=new Run();legacy.digits[1]="010";legacy.Mark("done4");legacy.Take("계단 열쇠");
        legacy.Mark("shelf/0/0");legacy.Mark("shelf/1");legacy.UpgradeLocks();
        AssertRoom(legacy.digits[1]=="000000"&&legacy.Has("shelf/1")&&!legacy.Has("shelf/0/0")&&legacy.Done(4)&&legacy.bag.Contains("계단 열쇠"),"migrate prior progress");
        AssertRoom(!legacy.HeatStep(0),"heater without power");
        legacy.Take("세라믹 퓨즈");legacy.Fit("세라믹 퓨즈");legacy.Take("초");legacy.Fit("초");
        for(int i=0;i<4;i++)legacy.HeatStep(2);
        AssertRoom(legacy.heatInput==""&&legacy.wax<0,"failed heat cycle");
        legacy.HeatStep(0);legacy.HeatStep(2);
        legacy=JsonUtility.FromJson<Run>(JsonUtility.ToJson(legacy));
        legacy.HeatStep(0);legacy.HeatStep(1);AssertRoom(legacy.wax==0,"saved heat cycle");
        AssertRoom(sounds.Count==81&&sounds.ContainsKey("newsIntro"),"CC0 effects and news jingle loaded");
        int oldLevel=cfg.fx;
        cfg.fx=0;PuzzleFx("woodSlide");PuzzleFx("reject",latch:true);
        AssertRoom(!partAudio.isPlaying&&!lockAudio.isPlaying,"mute puzzle channels");
        cfg.fx=oldLevel;
        foreach(string cue in new[]{"threadPull","waterPour","woodSlide","pageTurn","stageRustle","gearSeat"})
            AssertRoom(sounds[cue].length<.8f,"trimmed "+cue);
        Debug.Log("PUZZLE AUDIO CHECK COMPLETE");
        foreach(var id in Bulletin)AssertRoom(script[id].clip&&script[id].clip.loadState==AudioDataLoadState.Loaded,"speech "+id);
        foreach(var id in HostLines)AssertRoom(script[id].clip&&script[id].clip.loadState==AudioDataLoadState.Loaded,"host speech "+id);
        foreach(var pair in sounds)AssertRoom(pair.Value.samples>0&&pair.Value.loadState==AudioDataLoadState.Loaded,"audio "+pair.Key);

        for(int i=0;i<4;i++){
            Run a=new Run();a.Choose(i);a.Begin();a.Take("야구방망이");
            for(int j=1;j<=11;j++){
                bool expect=i==0||i==3||i==2&&j!=3&&j!=6&&j!=8&&j!=11;
                AssertRoom(a.Read(j)==expect,"read"+i+"-"+j);
            }
            int swings=0;
            while(!a.Has("brokenp6")&&swings<16){int power=a.Swing(true);a.Hit("p6",100,power,6);swings++;a.Tick(10);}
            AssertRoom(swings==new[]{2,4,6,11}[i]&&a.Done(6),"swings"+i);
            a.Tick(a.left-.25f);AssertRoom(a.phase=="play"&&a.left>0,"before deadline");
            a.Tick(.25f);a.Finish("현관");AssertRoom(a.result=="시간 초과","deadline");
        }
        void RestoreLake(Run state){
            state.TradeReflections(0,1);state.TradeReflections(1,2);
            AssertRoom(state.LakeStill,"reflection alignment");
        }
        for(int hero=0;hero<4;hero++){
            var attempt=new Run();attempt.Choose(hero);attempt.Begin();
            attempt.digits[11]=Run.Answer[11];
            AssertRoom(!attempt.Solve(11),"missing papers "+hero);
            foreach(int id in new[]{1,2,3,8,4,5,6,7,9,10,11}){
                if(id==2||id==3){
                    attempt.digits[id]=Run.Answer[id];
                    AssertRoom(!attempt.Solve(id),"missing parts "+hero+"/"+id);
                    if(id==2){attempt.Fit("배터리");attempt.Take("태엽축");attempt.Fit("태엽축");InstallHand(attempt);}
                    if(id==3)attempt.Fit("새 부리 열쇠");
                }
                attempt.digits[id]=new string('9',Run.Answer[id].Length);
                AssertRoom(!attempt.Solve(id)&&!attempt.Done(id),"wrong guess "+hero+"/"+id);
                attempt.digits[id]=Run.Answer[id];
                if(id==9){
                    AssertRoom(!attempt.Solve(id),"unaligned landscape "+hero);
                    RestoreLake(attempt);
                }
                if(id==10)WeighBoth(attempt);
                if(id==11)LoadDocuments(attempt);
                AssertRoom(attempt.Solve(id)&&!attempt.Solve(id),"correct guess "+hero+"/"+id);
                attempt.Take(Run.Rewards[id]);
            }
        }
        Debug.Log("ALL HERO PUZZLES COMPLETE");
        var g=new Run();g.Choose(3);g.Begin();
        foreach(int j in new[]{1,2,3,8,4,5,6,7,9,10,11}){
            if(j==2){g.Fit("배터리");g.Take("태엽축");g.Fit("태엽축");InstallHand(g);}
            if(j==3)g.Fit("새 부리 열쇠");
            if(j==9)RestoreLake(g);
            if(j==10){g.weights=5;AssertRoom(!g.Solve(10),"zero");WeighBoth(g);}
            if(j==11){LoadDocuments(g);g.digits[11]="520";AssertRoom(!g.Solve(11),"am");}
            g.digits[j]=Run.Answer[j];AssertRoom(g.Solve(j),"solve"+j);g.Take(Run.Rewards[j]);
            AssertRoom(!g.Take(Run.Rewards[j]),"duplicate");
        }
        g.lift=0;g.Tick(479);g.Fit("회전륜");g.Fit("띠");g.Fit("쇠발");
        AssertRoom(!g.Ready,"early");
        foreach(int cell in new[]{2,3,4,5,7,9})g.SwitchRelay(cell-1);
        AssertRoom(!g.Powered&&!g.VisitWindow(8),"avoid early exit");
        foreach(int cell in new[]{0,1,2,5,4,3,6,7,8})AssertRoom(g.VisitWindow(cell),"night walk "+cell);
        AssertRoom(g.Powered&&!g.Ready,"powered before arrival");
        g=JsonUtility.FromJson<Run>(JsonUtility.ToJson(g));g.Tick(1);
        AssertRoom(g.Ready&&g.Done(11)&&g.Done(8),"restore");string slot=Path.Combine("Logs","check-save.json");
        g.Save(slot);g.Tick(8);g.Save(slot);var restore=Run.Load(slot);
        AssertRoom(restore!=null&&restore.left==g.left&&restore.Ready,"save");
        AssertRoom(Run.Load(slot+".bak")?.left==g.left+8,"backup");
        var longSave=new Run{hero=1,phase="play",left=1541};longSave.Take("계단 열쇠");
        string legacySlot=Path.Combine("Logs","old-limit.json");longSave.Save(legacySlot);
        var capped=Run.Load(legacySlot);
        AssertRoom(capped.left==900&&capped.bag.Contains("계단 열쇠"),"legacy timer cap and inventory");
        for(int pair=0;pair<4;pair++){
            var a=new Run();a.Choose(0);a.Begin();
            for(int j=9;j<=10;j++){
                if(j==9)RestoreLake(a);
                if(j==10)WeighBoth(a);a.digits[j]=Run.Answer[j];
                if((pair&(j-8))>0)a.Hit("p"+j,Run.Hp[j],78,j);else a.Solve(j);
                if(a.Done(j))a.Take(Run.Rewards[j]);
            }
            a.digits[11]=Run.Answer[11];LoadDocuments(a);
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
            for(int k=0;k<8&&!r.Done(i);k++){r.Hit(obj.id,obj.hp,r.Swing(true),i);r.Tick(3); }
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
    void CheckHitTargets(string where){
        var facing=caseBody.localEulerAngles;
        AssertRoom(Mathf.Abs(Mathf.DeltaAngle(0,facing.y))<.1f&&Mathf.DeltaAngle(0,facing.x)<0,"front detail "+where);
        foreach(var control in controls){
            Vector3 uv=detailCam.WorldToViewportPoint(control.hit.bounds.center);
            var hit=PickControl(new Vector2(300+uv.x*1000,850-uv.y*800));
            AssertRoom(hit==control,"detail ray "+where+" index "+controls.IndexOf(control)+" actual "+controls.IndexOf(hit));
        }
    }
    IEnumerator LakeChecks(){
        var file=new Run();file.Choose(1);file.Begin();file.digits[9]="12010";LoadRun(file);
        AssertRoom(r.digits[9]==""&&!r.LakeStill&&NoteContents(9)==Run.Noise,"photo migration and unreadable note");
        Place(V(6.42f,0,6.57f),180,11);Physics.SyncTransforms();Walk(0);
        yield return Shot("LakeChest");
        Walk(0,true);
        AssertRoom(panel=="puzzle"&&puzzle==9,"hall chest pointer");
        if(panel!="puzzle"||puzzle!=9)OpenPuzzle(9);
        yield return Shot("LakeScrambled");CheckHitTargets("water");
        void Tap(int i)=>Activate(controls[i],1);
        Tap(0);
        AssertRoom(partAudio.clip==sounds["pickup"],"lift piece without sink water");
        yield return Shot("LakeLift");Tap(1);
        AssertRoom(partAudio.clip==sounds["woodSlide"],"move reflection");
        yield return new WaitForSecondsRealtime(.54f);
        AssertRoom(r.reflections=="021","first exchange");
        Show("");LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        OpenPuzzle(9);yield return Shot("LakeRestored");
        Tap(1);Tap(2);
        yield return new WaitForSecondsRealtime(1.38f);
        AssertRoom(r.LakeStill&&lakeView.played==0&&controls.Count==4,"first signal");
        yield return Shot("LakeAwake");CheckHitTargets("watcher");
        Tap(0);AssertRoom(r.digits[9]=="","no input during signal");
        lakeView.playAt-=6;
        foreach(char mark in Run.ShoreLights)Tap(mark-'0');
        AssertRoom(r.digits[9]==""&&!r.Done(9)&&rejectedAt>=0,"forward order rejected");
        Tap(3);yield return new WaitForSecondsRealtime(1.64f);
        yield return Shot("LakeSignal");AssertRoom(etching[2].GetFloat("_Watcher")>.95f,"visitor reflected in swing");
        lakeView.playAt-=6;Tap(1);Tap(2);
        Show("");LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        OpenPuzzle(9);yield return Shot("LakeEcho");
        AssertRoom(r.digits[9]=="12"&&r.LakeStill,"echo survives reload");
        Tap(1);Tap(0);Tap(2);
        AssertRoom(r.Done(9)&&releasedAt>=0,"reverse signal");
        yield return new WaitForSecondsRealtime(.92f);yield return Shot("LakeDoor");
        yield return new WaitForSecondsRealtime(1.04f);yield return Shot("LakeCard");
        CheckHitTargets("postcard");Tap(0);
        AssertRoom(panel==""&&r.bag.Contains(Run.Rewards[9]),"postcard collected");
        OpenPuzzle(9);yield return Shot("LakeOpen");
        AssertRoom(controls.Count==0,"no duplicate postcard");Show("");
        Debug.Log("LAKE PUZZLE COMPLETE");
    }
    IEnumerator PressPrints(string sequence){
        foreach(char key in sequence){
            int index=key>='A'?key-'A'+10:key-'0';
            Physics.SyncTransforms();
            var c=controls[index];var uv=detailCam.WorldToViewportPoint(c.hit.bounds.center);
            var hit=PickControl(new Vector2(300+uv.x*1000,850-uv.y*800));
            AssertRoom(c==hit,"print ray "+panel+"/"+puzzle+"/"+index);
            Activate(c,1);yield return null;yield return null;
        }
    }
    IEnumerator DeviceChecks(){
        var restore=JsonUtility.ToJson(r);
        foreach(int number in new[]{1,5,6,7}){
            int hero=number%2+1;
            var trial=new Run();trial.Choose(hero);trial.Begin();LoadRun(trial);
            AssertRoom((NoteContents(9)==Run.Noise)==(hero==1),"reading level "+hero);
            OpenPuzzle(number);yield return Shot("Casting"+number);CheckHitTargets("casting"+number);
            Submit();AssertRoom(!r.Done(number)&&rejectedAt>=0,"wrong guess remains locked");
            if(number==1){
                yield return PressPrints("01");yield return new WaitForSecondsRealtime(.98f);
                AssertRoom(cardMismatch==-1&&selectedPiece==-1,"unmatched seals close");
            }
            if(number==7){yield return PressPrints("57D");AssertRoom(r.digits[7]==Run.NailStart,"undo nail");}
            if(number==6){yield return PressPrints("011");AssertRoom(r.threadPath=="0","undo seam");}
            yield return PressPrints(number==1?"041325":number==5?"00000001111122":number==6?"12034231":"5706A2862AC6");
            AssertRoom(partAudio.clip==sounds[number==1?"pickup":number==5?"woodSlide":number==6?"threadPull":"clack"]
                &&lockAudio.clip==sounds["snap"]&&lockAudio.volume<=.2f&&partAudio.volume<=.2f,"print sounds "+number);
            AssertRoom(r.Done(number),"print solution "+number+" actual "+r.digits[number]);
            yield return new WaitForSecondsRealtime(1.08f);
            if(controls.Count>0)Activate(controls[0],1);
            AssertRoom(r.bag.Contains(Run.Rewards[number]),"print reward "+number);
            Show("");
        }
        Debug.Log("PRINT INPUT COMPLETE");
        yield return LakeChecks();
        // Door checks have already spent a key. Test the safe in a fresh, locked house.
        var lockedHouse=new Run();lockedHouse.Choose(r.hero);lockedHouse.Begin();LoadRun(lockedHouse);
        Physics.SyncTransforms();
        IEnumerator InspectRecord(string id,Vector3 pos){
            var item=props[id];
            var goal=item.transform.position+Vector3.up*(id=="shift"?.182f:id=="films"?.39f:0);
            var aim=Quaternion.LookRotation(goal-pos-Vector3.up*1.59f).eulerAngles;
            Place(pos,aim.y,Mathf.DeltaAngle(0,aim.x));Physics.SyncTransforms();Walk(0);
            yield return Shot("Location"+id);
            Walk(0,true);
            AssertRoom(id=="i세라믹 퓨즈"?r.bag.Contains("세라믹 퓨즈"):panel=="evidence"&&exhibit==id,"inspect "+id+" got "+panel+"/"+exhibit);
            yield return Shot("Evidence"+id);Show("");
        }
        foreach(string id in new[]{"towels","sample","drum","map","print","bench"})
            AssertRoom(!props.ContainsKey(id),"remove redundant hint "+id);
        yield return InspectRecord("shift",V(1.93f,0,.81f));
        yield return InspectRecord("i세라믹 퓨즈",V(9.91f,0,10.54f));
        yield return InspectRecord("films",V(10.22f,3.1f,2.14f));
        var desk=props["atticDesk"];
        r.Hit(desk.id,desk.hp,desk.hp);Sync();
        AssertRoom(Mathf.Abs(props["films"].transform.position.y-3.1f)<.01f,"lightbox settles on floor");
        yield return new WaitForSecondsRealtime(.7f);
        var fromFloor=V(10.18f,3.1f,1.58f);
        var look=Quaternion.LookRotation(props["films"].transform.position+Vector3.up*.39f-fromFloor-Vector3.up*1.59f).eulerAngles;
        Place(fromFloor,look.y,look.x);Physics.SyncTransforms();Walk(0,true);
        AssertRoom(panel=="evidence"&&exhibit=="films","lightbox works after desk breaks");Show("");
        pickupTime=0;
        foreach(int id in new[]{1,4,5,6,7,10,11}){
            var chest=props["p"+id].transform;
            var from=chest.position+chest.forward*1.42f;
            if(id==10)from.y=0;
            if(id==11)from.y=3.1f;
            Place(from,chest.eulerAngles.y+180,id==11?24:22);
            Physics.SyncTransforms();Walk(0,true);
            AssertRoom(panel=="puzzle"&&puzzle==id,"inspect decorated drawer "+id);
            Show("");yield return Shot("Dressed"+id);
        }
        r.Take("투광 필름");Use(props["films"]);yield return Shot("InsertMask");Activate(controls[0],1);
        yield return new WaitForSecondsRealtime(.96f);yield return Shot("Film0");CheckHitTargets("filter");
        yield return PressPrints("001");
        AssertRoom(r.filterTurn==2&&r.eclipse==1,"filter rotation");yield return Shot("Film2");Show("");
        foreach(int i in new[]{9}){
            var page=props["memo"+i].transform;
            var from=page.position+page.parent.forward*1.04f;
            from.y=(i==3||i==8||i==11?3.1f:i==7||i==13?-2.8f:0)+1.59f;
            var view=Quaternion.LookRotation(page.position-from).eulerAngles;
            Place(from-Vector3.up*1.59f,view.y,Mathf.DeltaAngle(0,view.x));
            Walk(0);UpdateNoteRims();
            AssertRoom(target==props["memo"+i]&&target.label=="쪽지"&&noteRims[i].enabled,"near note "+i);
            if(i==9){
                yield return Shot("NearNote"+i);
                // A pickup notice can follow the prompt while a recent reward is still visible.
                int prompt=texts.FindIndex(0,tn,t=>t.text=="쪽지");
                AssertRoom(prompt>=0&&prompt+1<tn&&texts[prompt+1].text==cfg.use.ToString(),"note prompt "+i);
            }
            Walk(0,true);
            AssertRoom(panel=="paper"&&puzzle==i,"memo "+i+" actual "+(target?target.id:"none"));
            yield return Shot(i==4?"Memo":"Note"+i);
            AssertRoom(oldPaper&&bn==3&&boxes[2].texture==oldPaper&&tn==NoteContents(i).Split('\n').Length+1
                &&texts[tn-1].text=="×"&&!noteRims[i].enabled,"paper and close button "+i);
            pointer=new Vector2(1196,261);xrClick=true;CloseNoteButton();xrClick=false;
            AssertRoom(pending!=null,"click close note "+i);pending?.Invoke();pending=null;
            AssertRoom(panel=="","closed note "+i);
            Place(from+page.parent.forward*2-Vector3.up*1.59f,view.y,0);UpdateNoteRims();
            AssertRoom(!noteRims[i].enabled,"distant note "+i);
        }
        Place(V(7.46f,0,10.04f),90,23);yield return Shot("Cabinet");
        Walk(0,true);AssertRoom(panel=="puzzle"&&puzzle==4,"cupboard click");yield return Shot("Combination");
        yield return PressPrints("01122012011220");
        AssertRoom(partAudio.clip==sounds["waterPour"]&&lockAudio.clip==sounds["snap"],"short pour and latch");
        yield return new WaitForSeconds(.56f);yield return Shot("Unlock");
        AssertRoom(r.Done(4)&&releasedAt>=0,"waters balanced");
        yield return new WaitForSeconds(.56f);yield return Shot("Reward");
        AssertRoom(props["i계단 열쇠"].gameObject.activeInHierarchy,"reward in room");
        Show("");Place(V(7.46f,0,10.01f),90,52);yield return Shot("DrawerReward");
        Walk(0,true);AssertRoom(r.bag.Contains("계단 열쇠")&&!props["i계단 열쇠"].gameObject.activeInHierarchy,"lock reward");
        if(panel=="puzzle")Show("");
        r.Take("배터리");r.Take("태엽축");r.Take("황동 분침");OpenPuzzle(2);yield return Shot("Sockets");CheckHitTargets("Sockets");
        Activate(controls[1],1);yield return new WaitForSecondsRealtime(.94f);yield return Shot("BatteryIn");
        Activate(controls[1],1);yield return new WaitForSecondsRealtime(.53f);yield return Shot("SpringIn");yield return new WaitForSecondsRealtime(.45f);
        Activate(controls[1],1);yield return new WaitForSecondsRealtime(.94f);
        yield return Shot("AlarmDetail");CheckHitTargets("AlarmDetail");AssertRoom(r.Unlocked(2),"three clock parts");
        yield return PressPrints("0000011111111");
        AssertRoom(r.Done(2),"clock correction");
        r.Take("새 부리 열쇠");OpenPuzzle(3);yield return Shot("InsertBird");CheckHitTargets("InsertBird");Activate(controls[0],1);yield return new WaitForSecondsRealtime(.94f);
        yield return Shot("Symbols");AssertRoom(r.Unlocked(3),"key fit");
        yield return PressPrints("21002");
        AssertRoom(r.Done(3),"filter symbols");
        AssertRoom(partAudio.clip==sounds["dial"]&&lockAudio.clip==sounds["snap"],"no duplicate key or pickup cue");
        AssertRoom(r.bag.Contains("현관 열쇠")&&!r.RecoverFrontKey(),"front key immediately after safe");
        yield return new WaitForSecondsRealtime(1.08f);yield return Shot("SafeKey");CheckHitTargets("record drawer");
        Activate(controls[0],1);yield return Shot("AudioLock");CheckHitTargets("audio");
        Activate(controls[3],1);
        for(int n=0;n<Run.Rehearsal.Length;n++){
            PlayRehearsal(nextBeat);
            AssertRoom(litActor==Run.Rehearsal[n]-48,"sound indicator "+n);
            AssertRoom(partAudio.clip==sounds[rehearsalSamples[litActor]]&&partAudio.volume<=.23f,"stage sound "+n);
        }
        PlayRehearsal(nextBeat);
        yield return PressPrints("102012");
        AssertRoom(r.Done(8),"restore tape channels");
        yield return new WaitForSecondsRealtime(1.04f);yield return Shot("CassettePrize");
        Activate(controls[0],1);
        AssertRoom(r.bag.Contains(TapeName)&&r.bag.Contains(Run.Rewards[3]),"safe and tape rewards coexist");
        var beforeFilm=JsonUtility.ToJson(r);
        r.bag.Remove("현관 열쇠");LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(r.bag.Contains("현관 열쇠")&&r.Done(8)&&!r.RecoverFrontKey(),"legacy record drawer restores key once");
        r.bag.Remove("현관 열쇠");r.drops.Add(new Run.Drop{item="현관 열쇠"});
        AssertRoom(!r.RecoverFrontKey(),"intentionally dropped key stays on floor");
        if(File.Exists("Logs/missing-key-case.json")){
            var existing=Run.Load("Logs/missing-key-case.json");
            LoadRun(existing);
            AssertRoom(r.bag.Contains("현관 열쇠")&&Tape&&!r.Has("front"),"saved missing-key case recovered");
            Use(props["front"]);Assemble();Activate(controls[0],1);
            AssertRoom(r.Has("front")&&r.used.Contains("현관 열쇠")&&!r.RecoverFrontKey(),"recovered key opens door once");
            Debug.Log("SAVED FRONT KEY RECOVERY COMPLETE");
        }
        LoadRun(JsonUtility.FromJson<Run>(beforeFilm));
        Place(V(8.43f,-2.8f,8.79f),180,1);Physics.SyncTransforms();Walk(0);
        yield return Shot("DeckWorld");
        AssertRoom(target==props["video"],"wall video player within reach");Use(props["video"]);
        yield return Shot("Deck");CheckHitTargets("cassette and slot");
        Activate(controls[1],1);yield return new WaitForSecondsRealtime(.39f);yield return Shot("TapeSlide");
        yield return new WaitForSecondsRealtime(.59f);
        AssertRoom(panel=="screening"&&archive,"cassette insert starts recording");
        var fixedCamera=archiveCamera.transform.localToWorldMatrix;
        for(int k=0;k<3;k++){
            AdvanceScreening(tapeNext-tapeTime+.02f);AdvanceScreening(1.26f);
            yield return Shot("Plea"+k);
            AssertRoom(archiveCamera.transform.localToWorldMatrix==fixedCamera&&tapeOutput.IsCreated(),"fixed CCTV feed");
            AssertRoom(students[0].bone[0].position.y>students[1].bone[0].position.y
                &&Vector3.Dot(students[2].transform.forward,Vector3.up)>.99f,"kneeling, sitting and lying poses");
            AssertRoom(take==k&&voice.clip==script["plea"+k].clip&&voice.isPlaying,"three recorded pleas "+k);
        }
        AdvanceScreening(tapeNext-tapeTime+.01f);
        AssertRoom(panel==""&&subtitle=="뭐지..?"&&Tape&&!archive&&r.Has("watchedTape"),"tape returns and reaction");
        yield return Shot("TapeReaction");
        Use(props["video"]);Assemble();Activate(controls[0],1);fittedAt-=1;Detail();
        xrSkip=true;AdvanceScreening(1.1f);xrSkip=false;
        AssertRoom(!archive&&panel==""&&!voice.isPlaying&&Tape,"replay and skip cassette");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-recordLineup")>=0){
            BeginScreening();yield return CaptureSequence("TapeFilm",456);
            AssertRoom(panel==""&&subtitle=="뭐지..?","uninterrupted movie completion");
        }
        string previousCall=null;
        for(int cycle=0;cycle<4;cycle++){
            var seen=new System.Collections.Generic.HashSet<string>();
            for(int n=0;n<protests.Length;n++){
                string id=NextProtest();
                AssertRoom(id!=previousCall&&seen.Add(id)&&script[id].clip,"distinct intercom calls");
                previousCall=id;
            }
        }
        AssertRoom(breaksToCall==1,"first break triggers intercom");Protest();
        AssertRoom(wallVoice==speakers["지하"]&&wallVoice.clip==script[protestOrder[protestIndex-1]].clip&&subtitle==script[protestOrder[protestIndex-1]].line,"intercom in current room");
        var calls=breaksToCall;AssertRoom(calls==1||calls==2,"frequent intercom");Protest();AssertRoom(calls==breaksToCall,"no overlapping intercom");
        yield return Shot("Intercom");
        wallVoice.Stop();lastCall=Time.unscaledTime-3.1f;
        for(int n=0;n<calls;n++)Protest();
        AssertRoom(wallVoice.clip==script[protestOrder[protestIndex-1]].clip&&Time.unscaledTime-lastCall<.1f,"intercom rearmed");
        wallVoice.Stop();
        LoadRun(JsonUtility.FromJson<Run>(beforeFilm));
        OpenPuzzle(10);yield return Shot("Balance");CheckHitTargets("Balance");
        yield return PressPrints("3");AssertRoom(!r.Has("mass/A"),"wrong weight");
        yield return PressPrints("12");yield return new WaitForSecondsRealtime(.57f);yield return Shot("ScaleA");
        yield return PressPrints("3");AssertRoom(r.Has("mass/A")&&!r.Done(10),"scale stage one");
        yield return PressPrints("10");yield return new WaitForSecondsRealtime(.57f);yield return Shot("ScaleB");
        yield return PressPrints("3");AssertRoom(r.Done(10),"scale stage two");
        r.used.Remove("태엽축");r.Take("초");Use(props["heat"]);
        yield return Shot("Fuse");CheckHitTargets("power socket");
        Activate(controls[0],1);yield return new WaitForSecondsRealtime(.95f);yield return Shot("Heater");CheckHitTargets("Heater");
        Activate(controls[0],1);yield return new WaitForSecondsRealtime(.95f);yield return Shot("CandleSeated");CheckHitTargets("CandleSeated");
        foreach(int index in new[]{0,2,0,1}){Activate(controls[index],1);yield return null;yield return null;}
        yield return new WaitForSecondsRealtime(1.44f);yield return Shot("Wax");
        yield return new WaitForSecondsRealtime(1.68f);yield return Shot("Melted");CheckHitTargets("Melted");AssertRoom(r.wax==3&&waxSpindle,"melted wax");Activate(controls[0],1);AssertRoom(r.bag.Contains("태엽축"),"recovered spindle");
        r.Take("회전륜");r.Take("띠");r.Take("쇠발");Use(props["lift"]);yield return Shot("Carrier");CheckHitTargets("Carrier");
        for(int i=0;i<3;i++){Activate(controls[0],1);yield return new WaitForSecondsRealtime(.94f);}
        yield return Shot("Relay");CheckHitTargets("relay board");
        AssertRoom(r.DriveBuilt&&!r.Powered,"relay prerequisites");
        foreach(int cell in new[]{2,3,4,5,7,9}){Activate(controls[cell-1],1);yield return null;yield return null;}
        AssertRoom(!r.Powered&&r.circuit==511,"all windows lit");
        yield return PressPrints("011");AssertRoom(r.nightPath=="0","window backtrack");
        yield return Shot("NightWalk");
        yield return PressPrints("12543678");
        AssertRoom(r.Powered,"relay solution");
        yield return Shot("Fitted");
        Activate(controls[0],1);AssertRoom(r.lift==0&&!r.Ready,"lift timer started");
        r.Tick(480);yield return null;yield return null;Activate(controls[0],1);
        AssertRoom(r.Has("cargo"),"mechanical escape release");
        Show("");pickupTime=0;Place(V(9,-2.8f,9.324f),0,15);yield return Shot("LiftFitted");
        for(int i=5;i<=7;i++)AssertRoom(mounts[Run.Rewards[i]].gameObject.activeInHierarchy,"mounted "+i);
        r.Take("방송 엽서");r.Take("예약표");OpenPuzzle(11);yield return Shot("Documents");
        for(int j=0;j<2;j++){Activate(controls[0],1);yield return new WaitForSecondsRealtime(.94f);}
        yield return Shot("Recorder");CheckHitTargets("Recorder");
        yield return PressPrints("0000011222");
        AssertRoom(r.Done(11)&&r.bag.Contains("방송 메모"),"aligned radio bands");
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
        AssertRoom(bathActor&&bathActor.role==role,"bath cast "+shot);
        yield return Shot(shot+"Wide");
        bathTime=.87f;yield return Shot(shot+"Look");
        AssertRoom(bathSpoke&&!voice.isPlaying,"reaction caption "+shot);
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
        AssertRoom(panel==""&&!bathActor&&subtitle==ReliefLine&&!voice.isPlaying&&body.position==pos&&r.held==held,"return to first person "+shot);
        subTime=0;r.hero=savedHero;Hands();Sync();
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
            if(!Drink(food.kind)){
                mealTime=1.52f;yield return Shot("Chew"+id);
                AssertRoom(gulps==2,"two bites "+id);
            }
            if(id=="soda1"){mealTime=1.62f;yield return Shot("Chug");AssertRoom(gulps==3,"three gulps");}
            if(ill){
                foreach(float t in new[]{2.81f,4.32f,5.99f,7.5f}){
                    mealTime=t;yield return Shot("Sick"+hero+"_"+Mathf.RoundToInt(t*100));
                }
                AssertRoom(r.Has("bath")&&seated&&raised,"bathroom sequence");
            }
            mealTime=10;yield return null;yield return null;
            AssertRoom(panel==""&&r.Has(id)&&!food.gameObject.activeSelf,"consumed "+id);
            float expected=Run.Max[hero]*(ill?0:food.kind==MealKind.Soda?1:.1f);
            AssertRoom(Mathf.Abs(r.energy-expected)<.01f&&subtitle==reactions[ill?3:(int)food.kind],"food effect "+id);
            if(ill)AssertRoom(Vector3.Distance(body.position,V(2.12f,0,8.62f))<.06f&&duck==0,"toilet return");
            yield return Shot("Ate"+id);
        }
        foreach(var food in portions.FindAll(f=>f.id.Contains("/d"))){
            Toggle(food.compartment);Slide(food.compartment,1);
            Physics.SyncTransforms();
            var p=food.hit.bounds.center;var from=p+food.compartment.owner.transform.forward*.64f;from.y=0;
            var view=Quaternion.LookRotation(p-from-Vector3.up*1.59f).eulerAngles;
            Place(from,view.y,Mathf.DeltaAngle(0,view.x));Physics.SyncTransforms();Walk(0);
            AssertRoom(target==food,"food ray "+food.id+" hit "+(target?target.id:"none"));
            yield return Shot("Pantry"+food.id.Replace("/",""));
            Use(food);AssertRoom(meal==food,"drawer food "+food.id);
            if(meal==food){
                mealTime=.79f;yield return Shot("Taste"+food.kind);
                FinishMeal();
                AssertRoom(r.Has(food.id)&&(food.kind==MealKind.SourDrink?r.energy==0:!ill),"drawer meal "+food.id);
            }
            Toggle(food.compartment);Slide(food.compartment,1);
        }
        LoadRun(JsonUtility.FromJson<Run>(original));
        yield return TryMeal("soda1",1);
        yield return TryMeal("soda2",0);
        yield return TryMeal("soda0",3);
        yield return TryMeal("frozen0",2);
        yield return TryMeal("badBurger",3);
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(!portions.Exists(f=>r.Has(f.id))&&portions.Count==9,"saved food");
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
        yield return Until(8.36f);
        yield return Until(10);
        AssertRoom(panel==""&&r.energy==0&&r.held=="야구방망이"&&r.Has("badBurger")&&!raised,"real time return");
        LoadRun(JsonUtility.FromJson<Run>(original));
        Eat(portions.Find(f=>f.kind==MealKind.Spoiled));FinishMeal();
        AssertRoom(r.energy==0&&r.Has("badBurger")&&panel==""&&r.Has("bath"),"skip applies effect");
        LoadRun(JsonUtility.FromJson<Run>(original));
        Debug.Log("FOOD CHECK COMPLETE");
    }
    IEnumerator CaptureSequence(string folder,int count){
        string dir="Logs/"+folder;
        Directory.CreateDirectory(dir);
        int prior=Time.captureFramerate;Time.captureFramerate=30;
        var frame=new Texture2D(cam.pixelWidth,cam.pixelHeight,TextureFormat.RGB24,false);
        for(int i=0;i<count;i++){
            yield return new WaitForEndOfFrame();
            Canvas.ForceUpdateCanvases();cam.Render();RenderTexture.active=cam.targetTexture;
            frame.ReadPixels(new Rect(0,0,frame.width,frame.height),0,0);RenderTexture.active=null;
            File.WriteAllBytes(dir+"/"+i.ToString("D4")+".jpg",frame.EncodeToJPG(96));
        }
        Time.captureFramerate=prior;Destroy(frame);
    }
    IEnumerator CaptureLineup(){
        Directory.CreateDirectory("Logs/Lineup");
        int prior=Time.captureFramerate;
        Time.captureFramerate=30;
        var frame=new Texture2D(cam.pixelWidth,cam.pixelHeight,TextureFormat.RGB24,false);
        Preview();
        for(int i=0;i<420;i++){
            if(i==96||i==192||i==288||i==387)ChangeAppearance(1);
            if(i==111)AssertRoom(wheelAt==wheelGoal,"portrait arrives in under half a second");
            yield return new WaitForEndOfFrame();
            Canvas.ForceUpdateCanvases();cam.Render();
            RenderTexture.active=cam.targetTexture;
            frame.ReadPixels(new Rect(0,0,frame.width,frame.height),0,0);RenderTexture.active=null;
            File.WriteAllBytes("Logs/Lineup/"+i.ToString("D4")+".jpg",frame.EncodeToJPG(96));
        }
        Time.captureFramerate=prior;Destroy(frame);
    }
    IEnumerator CheckDestruction(){
        var run=new Run();run.Choose(0);run.Begin();LoadRun(run);r.Take("야구방망이");
        void AimAt(Vector3 pos,Vector3 to){
            pos.y=pos.y>=3.1f?3.1f:pos.y<0?-2.8f:0;
            var angle=Quaternion.LookRotation(to-pos-Vector3.up*1.59f).eulerAngles;
            Place(pos,angle.y,angle.x);Physics.SyncTransforms();
        }
        int total=0;
        two=true;
        foreach(string key in Run.Containers){
            var obj=props[key];
            AssertRoom(obj.hp>0,"breakable "+key);
            if(obj.hp<=0)yield break;
            for(int j=0;j<5&&obj.gameObject.activeSelf;j++){
                r.Tick(1);
                float height=key=="heat"?.08f:key=="p10"?.13f:key=="p11"?.24f:key=="p2"?.29f:.64f;
                var book=obj==shelves[0]?readableBooks[0]:obj==shelves[1]?readableBooks[1]:null;
                AimAt(obj.home+obj.transform.forward*1.22f,book&&j==0?book.transform.position:obj.home+Vector3.up*height);
                Walk(0,false,true);
                if(book&&j==0)AssertRoom(target==book,"hit shelf through book "+key);
                AssertRoom(pendingHit==obj&&pendingPower>0,"aim "+key+" actual "+(target?target.id:"none"));
                if(pendingHit!=obj||pendingPower<=0)yield break;
                AdvanceSwing(.22f);
            }
            AssertRoom(!obj.gameObject.activeSelf&&r.WreckedCount==++total,"broken "+key);
            if(total<Run.Containers.Length)AssertRoom(!r.Demolition,"no early ending");
            if(key=="p3"){
                Place(V(8.13f,3.1f,2.53f),-90,40);
                yield return new WaitForSecondsRealtime(1);
                yield return Shot("BrokenSafe");
            }
        }
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(!r.bag.Contains("현관 열쇠")&&r.FurnitureCount==13&&!r.Demolition,"13 reward cases alone");
        r.Hit("seat",props["seat"].hp,300);AssertRoom(!r.Demolition,"mixed 14");
        r.Hit("kitchenIsland",props["kitchenIsland"].hp,300);
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(r.FurnitureCount==15&&r.Demolition,"restored mixed 15");
        foreach(var name in new[]{"배터리","황동 분침","태엽축","새 부리 열쇠","현관 열쇠","계단 열쇠","회전륜","띠","쇠발","녹음테이프","방송 엽서","예약표","방송 메모","투광 필름"}){
            AssertRoom(props.TryGetValue("i"+name,out var item)&&item.gameObject.activeInHierarchy,"salvage "+name);
            if(item){
                var spot=item.transform.position;
                var dir=(name=="방송 메모"||name=="현관 열쇠"||name=="녹음테이프"||name=="황동 분침")?Vector3.right:
                    name=="투광 필름"||name=="태엽축"||name=="배터리"||name=="회전륜"||name=="띠"?Vector3.back:
                    name=="예약표"||name=="계단 열쇠"?Vector3.left:Vector3.forward;
                AimAt(spot+dir*.66f,spot);
                Walk(0,true);
            }
            AssertRoom(r.bag.Contains(name),"collected "+name+" actual "+(target?target.id:"none"));
        }
        foreach(int i in new[]{9})AssertRoom(props["memo"+i].gameObject.activeInHierarchy,"surviving scrap "+i);
        Show("bag");yield return Shot("WreckBag");Show("");
        foreach(var exit in new[]{"현관","지하 운반문","시간 초과"}){
            r.result=exit;AssertRoom(EndingTitle().StartsWith(exit=="시간 초과"?"배드":"파괴왕"),"demolition precedence "+exit);
        }
        r.result="";
        var restart=JsonUtility.ToJson(r);
        r.Finish("현관");End();
        foreach(float t in new[]{1.31f,2.91f,3.65f,5.6f,8.55f,11.4f,14f}){
            elapsed=t;Movie(0);
            if(t==3.65f)AssertRoom(voice.isPlaying&&voice.clip==script["powerWalk"+r.hero].clip,"escape voice");
            yield return Shot("Blast"+Mathf.RoundToInt(t*100));
        }
        AssertRoom(ruinCast&&blastBeat==3&&robes[2].gameObject.activeInHierarchy,"ruins and survivors");
        elapsed=DemolitionLength+6.29f;Movie(0);yield return Shot("BlastReport");
        AssertRoom(reporting&&voice.clip==script["blastReport"].clip,"blast report");
        elapsed=SuccessLength+.05f;Movie(0);yield return Shot("WreckResult");
        AssertRoom(r.phase=="result"&&!blastCloud&&wreckParts.Count==0,"clear explosion");
        for(int role=1;role<Run.Jobs.Length;role++){
            var other=JsonUtility.FromJson<Run>(restart);
            other.Choose(role);LoadRun(other);r.Finish("현관");End();
            elapsed=3.76f;Movie(0);
            AssertRoom(script["powerWalk"+role].line!=script["powerWalk0"].line&&voice.isPlaying&&voice.clip==script["powerWalk"+role].clip&&subtitle==script["powerWalk"+role].line,"escape voice "+role);
            yield return Shot("PowerVoice"+role);
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-recordWreck")>=0){
            LoadRun(JsonUtility.FromJson<Run>(restart));r.Finish("현관");End();
            yield return CaptureSequence("WreckFilm",Mathf.CeilToInt(SuccessLength*30));
            yield return null;yield return null;
            AssertRoom(r.phase=="result","continuous demolition film");
        }
        Debug.Log("DEMOLITION CHECK COMPLETE");
    }
    IEnumerator FurnitureAndEndings(){
        var state=new Run();state.Choose(0);state.Begin();LoadRun(state);
        for(int h=0;h<4;h++){
            var fighter=new Run();fighter.Choose(h);fighter.Begin();fighter.Take("야구방망이");
            foreach(var id in Run.Containers){
                int raw=props[id].hp, strengthened=fighter.Durability(id,raw);
                AssertRoom(h==0?raw==strengthened:strengthened>140,"durability "+h+"/"+id);
                foreach(bool twoHands in new[]{true,false}){
                    fighter.Tick(12);int power=fighter.Swing(twoHands);
                    AssertRoom(power>0&&(h==0||(strengthened+power-1)/power>(140+power-1)/power),"extra hits "+h+"/"+id);
                }
            }
        }
        var dresser=props[CustomDrawer];
        AssertRoom(dresser.GetComponentsInChildren<MeshFilter>().Length>=13,"dresser blocks");
        Place(V(2.04f,0,.81f),-90,34);Physics.SyncTransforms();
        yield return Shot("CubeHome");
        Walk(0,true);AssertRoom(target is Leaf slide&&slide.owner==dresser&&slide.open,"handmade drawer slides");
        yield return new WaitForSeconds(.58f);yield return Shot("CubeOpen");
        r.Take("야구방망이");Sync();
        for(int i=0;i<3;i++){
            r.Tick(2);Walk(0,false,true);AdvanceSwing(.23f);
            AssertRoom(drawerBlows==i+1&&dresser.gameObject.activeSelf&&r.FurnitureCount==0,"protected dresser "+i);
        }
        AssertRoom(subtitle==DrawerRemark,"protected remark");yield return new WaitForSeconds(.46f);
        yield return Shot("CubeRemark");
        foreach(var key in new[]{"fridge","kitchenIsland","upperKitchen0","upperKitchen1","upperKitchen2","seat","spray","bathMirror","washer","tv","atticItem0","atticWardrobe","eastRack","westRack","workshop3","video","desk","films"}){
            AssertRoom(props.ContainsKey(key)&&props[key].hp>0,"furniture hp "+key);
        }
        r.Hit("fridge",props["fridge"].hp,200);Sync();
        AssertRoom(r.FurnitureCount==1&&r.WreckedCount==0,"ordinary furniture count");
        Show("bag");yield return Shot("OneFurniture");
        AssertRoom(texts.GetRange(0,tn).Exists(x=>x.text=="부순 가구 1"),"bag count only");Show("");
        int total=1;
        foreach(var prop in props.Values){
            if(prop.hp<=0||prop.door||prop.id=="fridge")continue;
            if(System.Array.IndexOf(Run.Containers,prop.id)>=0)continue;
            r.Hit(prop.id,prop.hp,300,prop.p);total++;
        }
        Sync();yield return new WaitForSeconds(1.3f);
        AssertRoom(r.FurnitureCount==total&&r.Demolition,"ordinary count "+total);
        r.Hit("hall",95,101);Sync();AssertRoom(r.FurnitureCount==total,"doors do not count");
        var fridgeMeal=portions.Find(p=>p.id=="soda0");
        AssertRoom(fridgeMeal&&fridgeMeal.spilled&&fridgeMeal.gameObject.activeInHierarchy,"fridge salvage");
        Place(V(5.7f,0,8.18f),-90,37);yield return Shot("FurnitureDebris");
        LoadRun(JsonUtility.FromJson<Run>(JsonUtility.ToJson(r)));
        AssertRoom(r.FurnitureCount==total&&props[CustomDrawer].isActiveAndEnabled&&!props["washer"].isActiveAndEnabled,"furniture reload");
        AssertRoom(props["i세라믹 퓨즈"].transform.position.y<.23f,"washer fuse falls");
        var spilled=portions.Find(x=>x.id=="soda0");
        Use(spilled);AssertRoom(panel=="meal","consume dropped drink");FinishMeal();
        Debug.Log("FURNITURE COMPLETE "+total);
        yield return FinaleChecks();
        Debug.Log("GUIDE CHECK COMPLETE");
    }
    void CheckRobeArms(Actor actor){
        // A torso triangle bound to the wrist used to stretch across the
        // entire sleeve. Test the fitted garment at full reach as well.
        var bodyMesh=skinned[villains[-actor.role-1]];
        foreach(var w in bodyMesh.boneWeights){
            AssertRoom((w.boneIndex0<5||w.boneIndex0>10)&&(w.boneIndex1<5||w.boneIndex1>10),"coat separated from hands");
        }
        var pose=new Mesh();
        for(int j=0;j<2;j++){
            var wrist=actor.bone[7+3*j];
            AssertRoom(actor.hands[j].parent==wrist,"glove follows wrist");
            var cuff=actor.transform.Find("Cuff"+actor.role+"_"+(2*j-1)).GetComponent<SkinnedMeshRenderer>();
            cuff.BakeMesh(pose);
            var points=pose.vertices;var indices=pose.triangles;
            float longest=0;
            for(int i=0;i<indices.Length;i+=3)for(int n=0;n<3;n++){
                var edge=points[indices[i+n]]-points[indices[i+(n+1)%3]];
                longest=Mathf.Max(longest,edge.sqrMagnitude);
            }
            AssertRoom(longest<.09f*.09f,"no stretched sleeve triangles");
        }
        Destroy(pose);
    }
    IEnumerator FinaleChecks(){
        int prior=Time.captureFramerate;Time.captureFramerate=30;
        yield return null;
        for(int h=0;h<4;h++)for(int e=0;e<2;e++){
            var run=new Run();run.Choose(h);run.Begin();LoadRun(run);
            if(e==1){
                if(h!=2)r.Take(TapeName);
                if(h>=2)r.Take("방송 메모");
            }
            r.Finish(h%2==1?"지하 운반문":"현관");End();
            string id="Escape"+h+"_"+e+"_";
            elapsed=.93f;Movie(0);yield return Shot(id+"Feed");
            AssertRoom(controlRoom&&relayFeed.IsCreated()&&Vector3.Distance(heroBody.position,robes[0].position)>40,"isolated booth");
            elapsed=2.46f;Movie(0);yield return Shot(id+"Cheer");
            AssertRoom(voice.clip==script["cheer"].clip,"first cheer");
            if(h==0&&e==0)foreach(var robe in robes)CheckRobeArms(robe.GetComponent<Actor>());
            elapsed=3.61f;Movie(0);yield return Shot(id+"Grad");
            AssertRoom(voice.clip==script["graduate"].clip,"second cheer");
            elapsed=4.44f;Movie(0);yield return Shot(id+"Door");
            subTime=0;elapsed=5.81f;Movie(0);yield return Shot(id+"Run");
            AssertRoom(!controlRoom&&!relayFeed&&System.Array.TrueForAll(robes,x=>!x.gameObject.activeSelf),"no pursuers");
            AssertRoom(heroBody.position.z>6.4f&&heroBody.position.z<7.4f,"sprint off the threshold");
            elapsed=RunEnd-.82f;Movie(0);yield return Shot(id+"Road");
            AssertRoom(heroBody.position.z>12&&heroBody.position.z<13.5f,"reach the road");
            if(e==1){
                elapsed=RunEnd+1.35f;Movie(0);yield return Shot(id+"Phone");
                elapsed=RunEnd+4.35f;Movie(0);yield return Shot(id+"Call");
                AssertRoom(voice.clip==script["callWhere"+h].clip&&subtitle==script["callWhere"+h].line,"call");
                AssertRoom(h==0||receiverHand&&receiverHand.gameObject.activeInHierarchy,"phone grip "+h);
                foreach(float t in new[]{.96f,2.48f,4.03f,5.46f,6.82f}){
                    subTime=0;elapsed=DispatchEnd+t;Movie(0);yield return Shot(id+"Police"+Mathf.RoundToInt(t*100));
                }
                elapsed=ArrestEnd+1.83f;Movie(0);yield return Shot(id+"Anchor");
                AssertRoom(reporting&&world.name=="home"&&headline.text.Contains("검거"),"home bulletin");
                elapsed=ArrestEnd+5.16f;Movie(0);yield return Shot(id+"Report");
                AssertRoom(voice.clip==script["arrestReport"].clip&&reportWindow.gameObject.activeInHierarchy&&relayFeed.IsCreated(),"arrest news");
                elapsed=ArrestEnd+9.48f;Movie(0);yield return Shot(id+"Van");
            }else AssertRoom(SuccessLength==RunEnd,"short exit");
            elapsed=SuccessLength+.1f;Movie(0);yield return Shot(id+"Result");
            AssertRoom(r.phase=="result"&&!reporting&&!relay&&!transport,"end released");
        }
        foreach(float t in new[]{.5f,5f,17f,29f}){
            var replay=new Run();replay.Choose(3);replay.Begin();LoadRun(replay);
            r.Take(TapeName);r.Finish("현관");End();elapsed=t;Movie(0);
            xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
            AssertRoom(r.phase=="result"&&!relayFeed&&!voice.isPlaying&&!filmMode&&!reporting,"skip finale");
        }
        Time.captureFramerate=prior;
        Debug.Log("FINALE COMPLETE");
    }
    IEnumerator BookChecks(){
        for(int i=0;i<2;i++){
            var shelf=shelves[i];var book=readableBooks[i];
            AssertRoom(shelf.GetComponentsInChildren<Prop>().Length==2&&shelf.label==""&&book.label=="책","one plain book "+i);
            AssertRoom(shelf.GetComponentsInChildren<TextMesh>().Length==0,"unlettered spines "+i);
            var pos=shelf.home+shelf.transform.forward*1.32f;
            foreach(float dx in new[]{-.121f,.121f}){
                var look=Quaternion.LookRotation(book.transform.position+shelf.transform.right*dx-pos-Vector3.up*1.59f).eulerAngles;
                Place(pos,look.y,look.x);Physics.SyncTransforms();Walk(0,true);
                AssertRoom(target==shelf&&panel=="","neighbouring spines inert "+i);
            }
            pickupTime=0;
            Place(pos,shelf.transform.eulerAngles.y+180,12);Physics.SyncTransforms();Walk(0);
            AssertRoom(target==book,"book target "+i);
            yield return Shot("ShelfRoom"+i);
            Walk(0,true);AssertRoom(panel=="books"&&shelfIndex==i,"open book "+i);
            if(panel!="books")continue;
            yield return Shot("Books"+i);CheckHitTargets("open pages");
            if(i==0){
                yield return PressPrints("0");AssertRoom(r.pagePieces==Run.TornPage,"non-neighbour rejected");
                yield return PressPrints("1");
                var restored=JsonUtility.FromJson<Run>(JsonUtility.ToJson(r));restored.UpgradeLocks();
                AssertRoom(restored.pagePieces==r.pagePieces&&r.pagePieces!=Run.TornPage,"preserve tiles");
                yield return PressPrints("9");
                foreach(char n in "12543012541258"){
                    yield return new WaitForSecondsRealtime(.144f);
                    yield return PressPrints(n.ToString());
                }
                AssertRoom(r.PageRestored&&!r.Has(ShelfCode),"open the cage page");
                yield return Shot("ReadBook0");CheckHitTargets("cage");
                yield return PressPrints("2");AssertRoom(r.cageStep==0,"bird needs seed");
                yield return PressPrints("01");yield return new WaitForSecondsRealtime(.59f);
                yield return Shot("CageSeed");
                yield return PressPrints("12");yield return new WaitForSecondsRealtime(.9f);
                yield return Shot("CageFeather");yield return PressPrints("3");
            }else{
                yield return PressPrints("03");
                AssertRoom(conflict==6&&r.riverState==0,"unsafe bank");yield return Shot("BankWarning");
                yield return PressPrints("4");
                foreach(string crossing in new[]{"13","3","03","13","23","3","13"}){
                    yield return PressPrints(crossing);
                    yield return new WaitForSecondsRealtime(.615f);
                }
                AssertRoom(r.riverState==15&&!r.Has(ShelfCode),"safe passage");
                yield return Shot("ReadBook1");CheckHitTargets("moon mirrors");
                yield return PressPrints("0123");yield return new WaitForSecondsRealtime(.21f);
                yield return Shot("PrismTrail");
                yield return PressPrints("67");AssertRoom(TraceMirrors()==511,"all eight facets");
                yield return new WaitForSecondsRealtime(.31f);yield return Shot("MoonLit");
                yield return new WaitForSecondsRealtime(.61f);
            }
            yield return new WaitForSecondsRealtime(.67f);yield return Shot("Secret"+i);
            AssertRoom(r.Has(ShelfCode),"open secret "+i);
            CheckHitTargets("prize "+i);Activate(controls[0],1);
            AssertRoom(r.bag.Contains(shelfPrize[i]),"shelf item "+i);Show("");
        }
        var bookSave=JsonUtility.FromJson<Run>(JsonUtility.ToJson(r));
        AssertRoom(bookSave.Has("shelf/0")&&bookSave.Has("shelf/1"),"books saved");
        Debug.Log("POPUP BOOKS COMPLETE");
    }
    IEnumerator BatChecks(){
        for(int h=0;h<4;h++){
            var sample=new Run();sample.Choose(h);sample.Begin();LoadRun(sample);
            Place(V(1.49f,0,8.75f),-90,5);
            r.Take("야구방망이");two=true;Sync();yield return Shot("Joined"+h);
            for(int j=0;j<2;j++){
                if(h==0){CheckEasyContact(j);continue;}
                var held=grips[j];var matrix=club.worldToLocalMatrix*held.localToWorldMatrix;
                int contactCount=0;
                foreach(var v in held.GetComponent<MeshFilter>().sharedMesh.vertices){
                    var at=matrix.MultiplyPoint3x4(v);
                    if(at.y>-.424f&&at.y<-.157f&&Mathf.Abs(new Vector2(at.x,at.z).magnitude-.016f)<.004f)contactCount++;
                }
                Debug.Log("SHAFT "+h+" "+j+" "+contactCount);
                AssertRoom(contactCount>2,"both hands contact handle "+h+"/"+j);
            }
            strongSwing=true;swingAge=.17f;UpdateHands();
            AssertRoom(Mathf.Abs(Vector3.Distance(handRig.position,offHand.position)-HandGap())<.001f,"joined swing "+h);
            swingAge=1;two=false;
        }
        Debug.Log("BAT CONTACT COMPLETE");
    }
    IEnumerator CheckGallery(){
        saved=new Run();saved.Choose(1);saved.Begin();
        yield return Shot("GalleryTitle");
        OpenGallery();yield return Shot("GalleryEmpty");
        AssertRoom(history.films.Count==0&&panel=="endings","empty history");
        string slot=Path.Combine("Logs","GalleryTest-"+System.Guid.NewGuid().ToString("N"));
        Run Film(int h,string route,bool arrest=false,bool wreck=false){
            var run=new Run();run.Choose(h);run.Begin();
            if(arrest)run.Take(TapeName);
            if(wreck)for(int i=0;i<15;i++)run.Mark("brokentest"+i);
            if(route=="시간 초과")run.left=0;
            run.Finish(route);return run;
        }
        var first=Film(1,"현관");
        first.Save(slot);saved.Save(slot);
        string progress=File.ReadAllText(slot);
        history.Import(slot);
        AssertRoom(history.films.Count==1&&!history.Record(saved)&&!history.Record(first,true),"backup imports only completed films");
        history.Record(Film(2,"지하 운반문"));
        history.Record(Film(1,"시간 초과"));
        history.Record(Film(0,"현관",true,true));
        history.Record(Film(3,"지하 운반문",true));
        history.Record(Film(3,"현관",true));
        history.Record(Film(3,"현관",true));
        history.Write(slot+".gallery");
        history=EndingHistory.Read(slot+".gallery");
        AssertRoom(history.films.Count==6,"unique clips after reload");
        yield return Shot("GalleryList");
        galleryPage=1;yield return Shot("GalleryLast");
        string snapshot=JsonUtility.ToJson(history);
        foreach(var film in history.films){
            ReplayEnding(film);
            AssertRoom(replayingEnding&&panel==""&&r.phase=="end"&&r!=film&&SameFilm(r,film),"private replay");
            bool failed=r.result=="시간 초과";
            if(failed)AssertRoom(haze&&world.name=="house","replay mist");
            elapsed=failed?7.7f:2f;Movie(0);
            AssertRoom(!failed||shoreBuilt,"replay lake");
            if(r.Demolition||HasRecording){
                elapsed=(r.Demolition?DemolitionLength:ArrestEnd)+1;Movie(0);
                AssertRoom(reporting,"replay report");
            }
            elapsed=FilmLength(r)+.1f;Movie(0);yield return null;
            AssertRoom(panel=="endings"&&galleryPage==1&&r.phase=="menu"&&!replayingEnding&&!filmMode,"return to same page");
        }
        ReplayEnding(first);xrSkip=true;Movie(1.1f);xrSkip=false;
        AssertRoom(panel=="endings"&&JsonUtility.ToJson(history)==snapshot&&File.ReadAllText(slot)==progress,"skip and keep state");
        foreach(var suffix in new[]{"",".bak",".gallery"})File.Delete(slot+suffix);
        Debug.Log("GALLERY CHECK COMPLETE");
    }
    IEnumerator CheckStages(){
        void Verify(RoomStage.Id id){
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            AssertRoom(scene.name==id.ToString()&&world.gameObject.scene==scene&&world.gameObject.activeInHierarchy,"active stage "+id);
            foreach(var stage in levels)AssertRoom(stage.gameObject.activeInHierarchy==(stage.role==id),"stage isolation "+stage.role);
        }
        AssertRoom(UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings==5,"five scenes in build");
        Verify(RoomStage.Id.MainMenu);yield return Shot("StageMain");
        BeginNews();Verify(RoomStage.Id.Home);elapsed=6.9f;yield return Shot("StageNews");
        FinishNews();Place(V(2,0,-2.4f),180);yield return Shot("StageHome");
        pick=1;Show("mirror");Preview();yield return Shot("StageCast");ChooseAppearance();
        r.Mark("leave");Place(V(6.17f,0,-.65f),90);Walk(0);
        Verify(RoomStage.Id.Alley);yield return Shot("StageAlley");
        Place(V(0,0,AlleyTrigger+.1f),0);Walk(0);AssertRoom(r.phase=="abduct","alley trigger");
        xrSkip=true;Movie(1.1f);xrSkip=false;
        Verify(RoomStage.Id.EscapeRoom);Play();
        yield return Shot("StageEscape");
        OpenPuzzle(1);yield return Shot("StagePoke");yield return PressPrints("041325");
        AssertRoom(r.Done(1),"PC seal puzzle");
        Show("");r.Take("배터리");r.Take("태엽축");r.Take("황동 분침");
        OpenPuzzle(2);yield return Shot("StageGrab");CheckHitTargets("clock socket");
        Show("");OpenPuzzle(6);yield return Shot("StageStitch");Show("");
        r.Mark("front");Place(V(1.6f,0,-.2f),180);Walk(0);
        Verify(RoomStage.Id.Ending);elapsed=6.35f;Movie(0);yield return Shot("StageEnd");
        elapsed=SuccessLength+.01f;Movie(0);yield return Shot("StageResult");
        Retry();Verify(RoomStage.Id.EscapeRoom);
        r.left=.001f;yield return null;yield return null;
        Verify(RoomStage.Id.Ending);AssertRoom(haze&&world.name=="house","timeout transfers room");
        elapsed=7.1f;Movie(0);Verify(RoomStage.Id.Ending);
        AssertRoom(world.name=="lake","lake belongs to ending");
        Main();Verify(RoomStage.Id.MainMenu);
        Debug.Log("STAGES CHECK COMPLETE");
    }
    IEnumerator CheckRoom(){
        cam.targetTexture=new RenderTexture(1056,594,24);
        canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=.044f;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyStages")>=0){
            yield return CheckStages();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyGallery")>=0){
            yield return CheckGallery();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyXRComfort")>=0){
            var sample=new Run();sample.Choose(1);sample.Begin();LoadRun(sample);
            yield return CheckXRComfort();
            Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyFinale")>=0){
            TestRules();yield return FinaleChecks();yield return CheckDestruction();
            Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyGuide")>=0){
            yield return FurnitureAndEndings();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyWreck")>=0){
            yield return CheckDestruction();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        TestRules();
        AssertRoom(Application.productName=="방탈출","new title");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyBooks")>=0){
            yield return Shot("Title");
            yield return BatChecks();yield return BookChecks();
            Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyPrints")>=0){
            var sample=new Run();sample.Choose(0);sample.Begin();LoadRun(sample);
            yield return DeviceChecks();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyLake")>=0){
            yield return LakeChecks();Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        yield return Shot("Title");
        Show("overwrite");yield return Shot("Overwrite");Show("");
        BeginNews();xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="home"&&r.hero<0&&!viewer&&player.enabled&&subtitle=="화장실이나 가야겠다","skip opening");
        BeginNews();
        elapsed=.52f;Movie(0);yield return Shot("Wake");
        AssertRoom(!cinemaSound.isPlaying,"no jingle before power on");
        elapsed=2.85f;Movie(0);yield return Shot("Remote");
        AssertRoom(cinemaSound.isPlaying&&!voice.isPlaying&&subIndex==-1&&sounds["newsIntro"].length>NewsLead,"TV opening music");
        elapsed=nextLine-.08f;Movie(0);
        AssertRoom(subIndex==-1&&cinemaSound.isPlaying&&!voice.isPlaying,"music before bulletin");
        for(int i=0;i<6;i++){
            elapsed=nextLine+.01f;Movie(0);
            AssertRoom(r.phase=="news"&&subIndex==i&&voice.clip&&voice.clip==script["news"+i].clip&&headline.text==Headlines[i/2],"news "+i);
            if(i%2==0){yield return Shot("News"+i);CheckBedroomTV();}
            if(i==2){
                var normal=cam.targetTexture;
                foreach(var size in new[]{new Vector2Int(1056,792),new Vector2Int(1386,594)}){
                    var targetRT=new RenderTexture(size.x,size.y,24);
                    cam.targetTexture=targetRT;cam.aspect=(float)size.x/size.y;
                    yield return Shot("Bulletin"+size.x);
                    CheckBedroomTV();
                    cam.targetTexture=normal;cam.aspect=16f/9;
                    targetRT.Release();Destroy(targetRT);
                }
            }
        }
        elapsed=nextLine+.01f;Movie(0);yield return Shot("Reaction");
        CheckDialogue();
        AssertRoom(viewer&&!voice.isPlaying&&subtitle==script["reaction"].line&&bedroomPanel.gameObject.activeSelf,"bed reaction");
        elapsed=nextLine+.01f;Movie(0);yield return Shot("IntroGoal");
        AssertRoom(r.phase=="home"&&r.hero<0&&HomeObjective=="화장실로 가서 거울을 확인하기"&&subtitle=="화장실이나 가야겠다","intro objective");
        Place(r.pos,94,15);Walk(0,true);
        AssertRoom(r.phase=="news"&&replayNews&&cinemaSound.isPlaying&&!voice.isPlaying,"replay news with jingle");
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="home"&&player.enabled&&!viewer&&!cinemaSound.isPlaying,"skip stops news jingle");
        int oldMusic=cfg.bgm;cfg.bgm=0;
        BeginNews(true);
        AssertRoom(!cinemaSound.isPlaying,"muted news jingle");
        elapsed=nextLine+.01f;Movie(0);
        AssertRoom(voice.isPlaying&&subIndex==0,"music mute preserves anchor voice");
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;cfg.bgm=oldMusic;
        Debug.Log("NEWS MUSIC COMPLETE");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-onlyNews")>=0){
            Debug.Log("ROOM CHECK COMPLETE");Application.Quit();yield break;
        }
        yield return Shot("Home");
        AssertRoom(settingsGear&&settingsGear.width>=64,"loaded settings gear");
        Intro(.7f);yield return Shot("IntroKeys");
        AssertRoom(subtitle=="CTRL 버튼 / C 버튼으로 웅크릴 수 있습니다","intro keys");
        AssertRoom(introStage==0,"intro keys only once");
        Place(V(4.60f,0,-.65f),90,4);yield return Shot("HomeDoor");Walk(0,true);
        AssertRoom(!r.Has("leave"),"requires mirror");
        r.Choose(0);Hands();subtitle="";Walk(0,true);
        AssertRoom(subtitle=="","exit without narration");
        AssertRoom(tapLoop.clip==sounds["tap"]&&showerLoop.clip==sounds["shower"],"separate water recordings");
        yield return new WaitForSeconds(.65f);
        AssertRoom(props["leave"].progress==1,"animated home door");
        yield return Shot("HomeExit");
        var continuing=JsonUtility.ToJson(r);
        LoadRun(JsonUtility.FromJson<Run>(continuing));AssertRoom(props["leave"].progress==1,"restore open door");
        for(int i=0;i<31;i++)Move(Vector3.right*.055f);Walk(0);AssertRoom(r.phase=="forest","restored entrance pass");
        yield return Shot("Alley");
        var signView=cam.WorldToViewportPoint(shopSign.position);
        AssertRoom(signView.z>0&&Mathf.Abs(signView.x-.5f)<.12f&&signView.y<.87f,"store in view at threshold");
        AssertRoom(signView.z>25&&signView.z<26.1f,"short alley to store");
        for(int i=0;i<90;i++)Move(Vector3.forward*.055f);
        Walk(0);AssertRoom(r.phase=="forest","alley before ambush");yield return Shot("MidAlley");
        for(int i=0;i<87;i++)Move(Vector3.forward*.055f);
        Walk(0);AssertRoom(r.phase=="forest","before side street");yield return Shot("NearPassage");
        for(int i=0;i<3;i++)Move(Vector3.forward*.055f);
        Walk(0);AssertRoom(r.phase=="abduct","abduction on walk to store");
        LoadRun(JsonUtility.FromJson<Run>(continuing));OptionsMenu();edit.bright++;ExitSettings(true);
        AssertRoom(panel=="discard"&&r.phase=="home","settings discard before title");
        FinishSettings();AssertRoom(r.phase=="menu"&&panel=="","back to title");
        LoadRun(JsonUtility.FromJson<Run>(continuing));OptionsMenu();ExitSettings(true);
        AssertRoom(r.phase=="menu"&&panel=="","back to title without changes");
        LoadRun(new Run());
        Place(V(2,0,-2.46f),180);Physics.SyncTransforms();Walk(1);
        yield return Shot("Silhouette");
        AssertRoom(panel==""&&reflectionBody&&reflectedHero==-1,"mirror awaits click");
        Walk(0,true);AssertRoom(panel=="mirror"&&pick==1,"open mirror at normal");yield return Shot("Mirror");
        AssertRoom(dial.shader.isSupported&&glint.shader.isSupported,"mirror dial shader");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-recordLineup")>=0)yield return CaptureLineup();
        ChangeAppearance(-1);AssertRoom(pick==0,"previous portrait");
        ChangeAppearance(-1);AssertRoom(pick==3,"wrap portrait");
        ChangeAppearance(1);AssertRoom(pick==0,"next portrait");
        RenderLineup(.5f);
        AssertRoom(wheelAt==wheelGoal&&lineup[0].gameObject.activeInHierarchy,"rapid portrait changes");
        ChangeAppearance(1);RenderLineup(.097f);yield return Shot("Swap");
        ChangeAppearance(-1);RenderLineup(.5f);
        AssertRoom(pick==0&&lineup[0].gameObject.activeInHierarchy,"reverse portrait change");
        for(int i=0;i<4;i++){
            pick=i;Preview();RenderLineup(1.3f);yield return Shot("Mirror"+i);
            AssertRoom(lineup[i].gameObject.activeInHierarchy&&lineup[i].role==pick,"portrait "+i);
            dragYaw=i==0?90:84;yield return Shot("Side"+i);
            dragYaw=0;RenderLineup(i==1?1.06f:2.68f);yield return Shot("Pose"+i);
        }
        for(int i=0;i<4;i++){
            pick=i;ChooseAppearance();yield return Shot("Reflection"+i);
            AssertRoom(HomeObjective=="편의점 가서 컵라면 사오기"&&subtitle=="어우 배고파","store objective "+i);
            AssertRoom(reflectedHero==i&&reflectionBody.role==i,"reflection "+i);
        }
        Place(V(2.27f,0,-2.51f),193);yield return Shot("ReflectionSide");
        Bend(1,true);yield return Shot("ReflectionLow");Bend(1,true);yield return BathCheck(true);
        r.Choose(3);r.phase="forest";r.pos=Vector3.zero;r.yaw=r.pitch=0;LoadRun(r);
        for(int h=0;h<4;h++){
            r.Choose(h);r.phase="forest";LoadRun(r);
            Place(V(0,0,1),0);
            int sideBefore=shoeSide;
            var walkingView=eye.rotation;
            for(int k=0;k<15;k++){Move(Vector3.forward*(StepLength/15));SmoothStride(1f/60);UpdateHands();}
            AssertRoom(stride>.99f&&sideBefore!=shoeSide&&Quaternion.Angle(walkingView,eye.rotation)<.01f,"walking contact "+h);
            SmoothStride(.22f);AssertRoom(stride==0,"stopped gait");
            yield return Shot("Walk"+h);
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
            AssertRoom(robes[2].position.x>4,"attacker hidden in side street");
            elapsed=.83f;Movie(0);yield return Shot("Rush"+h);
            elapsed=1.27f;Movie(0);yield return Shot("Approach"+h);
            elapsed=1.48f;Movie(0);yield return Shot("Swing"+h);
            elapsed=AmbushLead;Movie(0);
            var head=heroBody.GetComponent<Actor>().bone[4].position;
            var enemyHead=robes[2].GetComponent<Actor>().bone[4].position;
            AssertRoom(Mathf.Abs(cam.WorldToViewportPoint(head).x-cam.WorldToViewportPoint(enemyHead).x)>.105f,"readable strike silhouette "+h);
            var contact=filmProp.InverseTransformPoint(head);
            AssertRoom(contact.y>0&&contact.y<.5f&&new Vector2(contact.x,contact.z).magnitude<.1f,"bat strike "+h+" "+contact);
            yield return Shot("Impact"+h);
            elapsed=AmbushLead+.56f;Abduction(elapsed);yield return Shot("Fall"+h);
            AssertRoom(filmProp.gameObject.activeSelf&&filmCue&&swingCue,"ambush cue "+h);
            elapsed=AmbushLead+1.29f;Abduction(elapsed);yield return Shot("Ground"+h);
            var fallen=heroBody.GetComponent<Actor>().bone;
            AssertRoom(fallen[4].position.y>.07f&&fallen[4].position.y<.19f&&
                Mathf.Abs(fallen[16].position.y-.083f)<.04f,"resting head and ankle "+h);
            if(h==0){
                elapsed=AmbushLead+1.44f;Abduction(elapsed);
                yield return null;yield return new WaitForEndOfFrame();EasyShot("Fall",StreetPoint(-2.25f,1.18f,4.03f),StreetPoint(0,.28f,4.03f),55);
            }
            elapsed=AmbushLead+2.26f;Abduction(elapsed);yield return Shot("Reach"+h);
            elapsed=AmbushLead+3.37f;Abduction(elapsed);yield return Shot("Pull"+h);
            CheckDialogue();
            AssertRoom(!voice.isPlaying&&subtitle=="이번 사람은 탈출에 성공했으면 좋겠는데..","drag caption "+h);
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
        BeginTV();elapsed=.6f;Movie(0);yield return Shot("TV");
        AssertRoom(Run.LimitSeconds==900&&timeText.text=="15:00"&&script["tv5"].line.Contains("15분"),"15 minute clock and voice cue");
        AssertRoom(Vector3.Dot(minute.up,eye.right)>.99f&&Vector3.Dot(second.up,Vector3.up)>.99f,"analog 15:00");
        var broadcastView=eye.rotation;
        AssertRoom(studio&&studio.gameObject.activeInHierarchy&&presenter&&signal.IsCreated(),"TV actor feed");
        AssertRoom(studio.GetComponentsInChildren<Actor>(true).Length==1,"single TV presenter");
        AssertRoom(presenter.bone[4].Find("Hood and mask/Full mask")&&presenter.transform.Find("Robe"+presenter.role),"studio costume");
        AssertRoom(voice.isPlaying&&voice.clip==script["tv0"].clip&&subtitle==script["tv0"].line,"host greeting");
        RenderTexture.active=signal;
        var feed=new Texture2D(signal.width,signal.height,TextureFormat.RGB24,false);
        feed.ReadPixels(new Rect(0,0,signal.width,signal.height),0,0);feed.Apply();RenderTexture.active=null;
        File.WriteAllBytes("Logs/MaskedCast.png",feed.EncodeToPNG());Destroy(feed);
        for(int i=1;i<HostLines.Length;i++){
            elapsed=nextLine+.01f;Movie(0);
            var cue=script[HostLines[i]];
            AssertRoom(r.phase=="tv"&&subIndex==i&&voice.isPlaying&&voice.clip==cue.clip&&subtitle==cue.line,"TV dialogue "+i);
            AssertRoom(Mathf.Abs(nextLine-elapsed-cue.clip.length)<.001f&&r.left==Run.LimitSeconds,"host cue timing "+i);
            if(i==5){elapsed+=.9f;yield return Shot("TV2");}
            if(i==8)yield return Shot("TVStart");
            AssertRoom(Quaternion.Angle(eye.rotation,broadcastView)<.05f,"fixed PC broadcast view");
        }
        elapsed=nextLine+.01f;Movie(0);
        AssertRoom(r.phase=="play"&&!studio.gameObject.activeSelf&&!voice.isPlaying&&r.left==Run.LimitSeconds,"TV stops");yield return Shot("Living");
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
        r.Take("현관 열쇠");Walk(0,true);yield return Shot("KeyInsert");CheckHitTargets("KeyInsert");Activate(controls[0],1);yield return new WaitForSeconds(.46f);yield return Shot("KeySlide");yield return new WaitForSeconds(.405f);yield return Shot("KeyTurn");yield return new WaitForSeconds(1.12f);AssertRoom(props["front"].progress==1,"front door animation");yield return Shot("FrontExit");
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
        Place(V(11.15f,0,3.19f),0,36);
        float priorEnergy=r.energy;r.energy=0;
        for(int i=0;i<8;i++)Walk(0,false,true);
        var breaths=System.Array.FindAll(Resources.FindObjectsOfTypeAll<AudioSource>(),a=>a.clip==sounds["breath"]);
        AssertRoom(breaths.Length==1&&breaths[0].volume<=.106f&&breaths[0].clip.length<.6f,"quiet single breath on repeated exhausted swings");
        r.energy=priorEnergy;
        Walk(0,false,true);AssertRoom(r.Wound("p1")==0,"windup");AdvanceSwing(.21f);
        AssertRoom(r.Wound("p1")>0&&StaminaFraction<1,"impact and stamina");r.Hit("p1",55,28,1);Sync();yield return Shot("Cracks");
        r.Tick(15);AssertRoom(StaminaFraction==1,"stamina recovery");
        r.Hit("p1",55,r.Durability("p1",55),1);Sync();yield return new WaitForSeconds(.33f);yield return Shot("Breaking");
        yield return new WaitForSeconds(.76f);yield return Shot("Debris");
        r.held="";Sync();
        Place(V(13.89f,0,2.4f),90,13);yield return Shot("WardrobeMirror");
        AssertRoom(closetPane&&reflectionBody&&reflectionCam.transform.position.x>15.9f,"closet reflection");
        Warp(13,3.1f,2.6f,-90);yield return Shot("Attic");
        Place(V(9.1f,3.1f,2.4f),92,7);yield return Shot("AtticReading");
        Place(V(10,3.1f,2.5f),195,12);yield return Shot("AtticDesk");
        yield return BookChecks();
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
        yield return FurnitureAndEndings();
        yield return BatChecks();
        yield return CheckDestruction();
        foreach(var spoken in script){
            bool voiced=EndingVoice(spoken.Key)||spoken.Key.StartsWith("powerWalk")||spoken.Key.StartsWith("protest")||spoken.Key.StartsWith("plea")||spoken.Key=="pier"||System.Array.IndexOf(Bulletin,spoken.Key)>=0||System.Array.IndexOf(HostLines,spoken.Key)>=0;
            AssertRoom((spoken.Value.clip!=null)==voiced,"expected recorded dialogue "+spoken.Key);
        }
        for(int h=0;h<4;h++)for(int f=0;f<2;f++){
            var end=new Run();end.Choose(h);end.Begin();LoadRun(end);
            if(h==3||h==1)r.Take("녹음테이프");
            if(h>=2)r.Mark("done11");
            r.left=f==1?0:Run.LimitSeconds-309;r.Finish(f==1?"시간 초과":h%2==0?"현관":"지하 운반문");End();
            if(f==1){
                elapsed=2.45f;Movie(0);if(h==0)yield return Shot("Mist");
                AssertRoom(subtitle==""&&!voice.isPlaying&&haze,"gas without old dialogue");
                elapsed=7.22f;Movie(0);yield return Shot("Pier"+h);
                AssertRoom(shoreBuilt&&heroBody.gameObject.activeSelf&&cuffs&&robes.Length==3,"pier cast");
                elapsed=7.87f;Movie(0);
                AssertRoom(voice.isPlaying&&voice.clip==script["pier"].clip&&subtitle==script["pier"].line&&subIndex==0,"single pier line");
                AssertRoom(elapsed+voice.clip.length<ReleaseTime,"pier line finishes before throw");
                elapsed=9.12f;Movie(0);if(h==1)yield return Shot("Dock");
                elapsed=11.95f;Movie(0);yield return Shot("Throw"+h);
                elapsed=12.59f;Movie(0);if(h==0)yield return Shot("Splash");
                AssertRoom(impact,"water cue");
                AssertRoom(subIndex==0&&EndingTitle()=="배드 엔딩","bad ending after splash");
            }else{
                elapsed=2;Movie(0);if(h==0)yield return Shot("Promise");
                elapsed=9;Movie(0);yield return Shot("End"+h+"-"+f);
                if(h!=0){
                    elapsed=ArrestEnd+6;Movie(0);
                    AssertRoom(reporting&&subtitle==script["arrestReport"].line,"evidence bulletin");
                }
            }
            elapsed=(f==1?FailureLength:SuccessLength)+.1f;Movie(0);
            AssertRoom(r.phase=="result"&&!filmMode&&!voice.isPlaying,"end");
        }
        yield return Shot("Result");
        Retry();Show("bag");r.left=.001f;yield return new WaitForSeconds(.15f);
        AssertRoom(r.phase=="end"&&panel==""&&haze,"timeout closes bag");
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="result"&&!haze&&!voice.isPlaying&&!cinemaSound.isPlaying,"skip during gas");
        Retry();r.left=0;r.Finish("시간 초과");End();elapsed=8.1f;Movie(0);
        xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="result"&&!lakeRoot.gameObject.activeSelf&&!filmMode&&!voice.isPlaying,"skip at pier");
        r=new Run();r.Choose(1);BeginTV();cfg.caption=false;elapsed=.6f;Movie(0);
        AssertRoom(voice.isPlaying&&subtitle==""&&subTime==0,"host audio without captions");
        cfg.caption=true;xrSkip=true;skip=.98f;Movie(.03f);xrSkip=false;
        AssertRoom(r.phase=="play"&&r.left==Run.LimitSeconds&&!voice.isPlaying,"skip TV");
        Debug.Log("STORY CHECK COMPLETE");
        Retry();Collect("방송 엽서");ToggleBag();yield return Shot("Bag");ToggleBag();
        Collect("태엽축");AssertRoom(pickupText=="태엽축을 획득했다.","item particle");
        pickupTime=0;Collect("태엽축");AssertRoom(!ShowPickupNotice,"duplicate notice");
        Collect("예약표");LoadDocuments(r);OpenPuzzle(11);r.digits[11]=Run.Answer[11];Submit();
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
        // Physical swings use the local barrel path, independent of locomotion.
        var gripSample=V(.18f,-.32f,.41f);
        // Test a real OpenXR grip sweep. Rotating locally around Y changes
        // controller forward, but leaves local up unchanged.
        foreach(var direction in new[]{Vector3.right,Vector3.forward,Vector3.left,Vector3.up}){
            var grip=Quaternion.FromToRotation(Vector3.forward,direction);
            var frame=BatFrame(grip,0);
            AssertRoom(Vector3.Dot(frame*Vector3.up,direction)>.9999f,"bat grip direction "+direction);
        }
        AssertRoom((BatFrame(Quaternion.identity,-15)*Vector3.up).y>.25f&&
                   (BatFrame(Quaternion.identity,15)*Vector3.up).y<-.25f,"bat pitch adjustment");
        bool SampleBat(float yaw,float dt=1f/90)=>BatMotion(gripSample,BatFrame(Quaternion.Euler(0,yaw,0),0)*Vector3.up,dt,out _,out _);
        AssertRoom(!SampleBat(0)&&!SampleBat(0)&&!SampleBat(.1f),"no idle VR impact");
        AssertRoom(!SampleBat(3)&&SampleBat(7),"wrist rotation drives VR bat");
        AssertRoom(!SampleBat(94)&&!SampleBat(97,.15f),"reject XR jumps and long gaps");
        ResetBatMotion();
        AssertRoom(!SampleBat(45)&&!SampleBat(45),"no hit on XR resume");
        foreach(int hz in new[]{72,90,120}){
            ResetBatMotion();
            float dt=1f/hz;
            bool strike=false;
            for(int i=0;i<hz/4;i++){
                float seconds=(i-i%2)*dt;
                strike|=BatMotion(gripSample+Vector3.left*seconds,Vector3.up,dt,out _,out _);
            }
            AssertRoom(strike&&motionWind,"free VR swing with duplicate poses "+hz);
            ResetBatMotion();
            for(int i=0;i<hz/3;i++)
                AssertRoom(!BatMotion(gripSample+Vector3.left*(.003f*Mathf.Sin(i)),Vector3.up,dt,out _,out _),"VR hand jitter "+hz);
        }
        ResetBatMotion();
        var divider=new Bounds(V(2,1.4f,5),V(4,2.8f,.11f));
        var glass=new Bounds(V(2,1.5f,8),V(1,1.4f,0));
        AssertRoom(WallHidesPane(divider,glass,V(2,1.6f,2)),"skip hidden pane");
        AssertRoom(!WallHidesPane(divider,glass,V(2,1.6f,6)),"no occlusion within room");
        AssertRoom(!WallHidesPane(divider,glass,V(5.4f,1.6f,2)),"preserve partial doorway reflection");
        AssertRoom(!WallHidesPane(divider,glass,V(2,4.7f,2)),"preserve view over wall");
        var legacy=new Options{comfortVersion=1,teleport=true,turn=0,left=true,vrSpeed=2,vrShade=0};
        legacy.UpgradeComfort();
        AssertRoom(!legacy.teleport&&legacy.turn==3&&legacy.moveRight&&legacy.left&&legacy.vrSpeed==0&&legacy.vrShade==2&&legacy.vrComfort,"migrate VR bindings");
        var controlsVR=new Options{comfortVersion=3};
        controlsVR.UpgradeComfort();
        foreach(int angle in new[]{20,30,45}){
            AssertRoom(controlsVR.SnapAngle==angle,"snap degree "+angle);controlsVR.CycleTurn();
        }
        foreach(int rate in new[]{60,90,120}){
            AssertRoom(controlsVR.SnapAngle==0&&controlsVR.TurnRate==rate,"turn rate "+rate);controlsVR.CycleTurn();
        }
        AssertRoom(controlsVR.turn==6,"physical turn only");controlsVR.CycleTurn();
        AssertRoom(controlsVR.SnapAngle==20,"snap after smooth");
        var savedXR=new Options{comfortVersion=4,left=true,moveRight=false,batTilt=15};
        savedXR.UpgradeComfort();
        AssertRoom(savedXR.PreviewMove&&savedXR.left&&!savedXR.moveRight&&savedXR.batTilt==15,"holo upgrade preserves controls");
        savedXR.CycleMove();savedXR.UpgradeComfort();
        AssertRoom(!savedXR.PreviewMove&&!savedXR.teleport,"continuous preference persists");
        savedXR.CycleMove();AssertRoom(savedXR.teleport&&!savedXR.PreviewMove,"step preference");
        savedXR.CycleMove();AssertRoom(savedXR.PreviewMove,"back to preview");
        var priorSettings=new Options{comfortVersion=2,teleport=true,turn=2,moveRight=false,button=false};
        priorSettings.UpgradeComfort();
        AssertRoom(priorSettings.vrComfort&&priorSettings.turn==3&&priorSettings.teleport&&!priorSettings.moveRight&&!priorSettings.button,"keep custom controls");
        legacy.teleport=true;legacy.turn=1;legacy.moveRight=false;legacy.UpgradeComfort();
        AssertRoom(legacy.teleport&&legacy.turn==1&&!legacy.moveRight,"keep explicit VR options");
        cfg.left=false;cfg.single=false;
        StickAxes(Vector2.up,Vector2.left,out var move,out var turn);
        AssertRoom(move==Vector2.up&&turn==-1,"right stick walks, left turns");
        cfg.left=true;
        StickAxes(Vector2.left,Vector2.up,out move,out turn);
        AssertRoom(move==Vector2.up&&turn==-1,"stick side independent of handedness");
        cfg.moveRight=false;
        StickAxes(Vector2.up,Vector2.right,out move,out turn);
        AssertRoom(move==Vector2.up&&turn==1,"swap walking stick");
        cfg.single=true;
        StickAxes(new Vector2(.76f,.64f),Vector2.zero,out move,out turn);
        AssertRoom(move.y>.6f&&turn>.7f,"diagonal single stick keeps moving");
        cfg.single=false;cfg.left=false;cfg.ComfortDefaults();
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
        AssertRoom(body.position==start&&!scouting,"VR neutral input after menu");
        Frames(Vector2.zero);
        var depart=eye.position;
        Frames(Vector2.up,0,105);
        AssertRoom(scouting&&scoutAvatar.gameObject.activeInHierarchy&&scout.transform.position.x>start.x+.97f,"avatar walks first");
        AssertRoom(body.position==start&&r.pos==start&&eye.position==depart&&edgeGoal==0,"preview does not translate view");
        Frames(Vector2.zero,0,2);Frames(Vector2.up,0,4);
        AssertRoom(scouting&&blinkTime==0,"one dropped input cannot commit");
        var destination=scout.transform.position;
        for(int i=0;i<40;i++){
            var old=eye.position;
            DriveXR(.01f,Vector2.zero,0,false);
            AssertRoom((eye.position-old).sqrMagnitude<.000001f||BlinkAlpha>.99f,"holo move only in blackout");
        }
        AssertRoom(!HoloActive&&Vector3.Distance(body.position,destination)<.01f&&r.pos==body.position,"holo arrival "+body.position+" expected "+destination);
        Place(start,90);Physics.SyncTransforms();ResetXRMove();Frames(Vector2.zero);
        Frames(Vector2.up);ResetXRMove();Frames(Vector2.zero);
        AssertRoom(!scouting&&!scout.gameObject.activeSelf&&body.position==start,"preview cancellation");
        cfg.turn=6;Frames(Vector2.zero,1,80);
        AssertRoom(Mathf.Abs(r.yaw-90)<.01f&&BlinkAlpha==0,"no software turn");
        cfg.turn=3;cfg.holoport=false;
        Frames(Vector2.zero);
        for(int frame=0;frame<90;frame++){
            var old=body.position;
            DriveXR(1f/90,Vector2.up,0,false);
            float step=body.position.x-old.x;
            AssertRoom(BlinkAlpha==0&&step>.0001f&&step<.015f,"smooth VR hold "+frame);
        }
        AssertRoom(Mathf.Abs(body.position.x-start.x-.97f)<.02f,"one second held move");
        var released=body.position;
        eye.localRotation=Quaternion.Euler(0,65,0);
        Frames(Vector2.up,0,6);
        AssertRoom(Mathf.Abs(body.position.z-released.z)<.001f,"looking sideways preserves walking direction");
        eye.localRotation=Quaternion.identity;
        released=body.position;
        Frames(Vector2.zero);
        AssertRoom(body.position==released,"immediate stop at neutral");
        Place(start,90);Physics.SyncTransforms();ResetXRMove();Frames(Vector2.zero);
        cfg.teleport=true;cfg.turn=0;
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
        cfg.teleport=false;cfg.SetComfort(false);
        Frames(Vector2.up*.15f,.13f);
        AssertRoom(body.position==landed&&Mathf.Abs(r.yaw-120)<.01f,"VR stick dead zone");
        Frames(Vector2.zero,1);AssertRoom(edgeGoal>.99f&&r.yaw>130,"VR smooth turn shade");
        Frames(Vector2.zero);AssertRoom(edgeGoal==0,"VR clear at rest");
        var beforeMove=body.position;
        Frames(Vector2.up,0,20);
        AssertRoom(Mathf.Abs((body.position-beforeMove).magnitude-.255f)<.015f,"VR smooth walk speed");
        cfg.ComfortDefaults();cfg.teleport=true;cfg.turn=0;ResetXRMove();Frames(Vector2.zero);
        Place(V(1.6f,0,.66f),180);Physics.SyncTransforms();
        Frames(Vector2.up);AssertRoom(body.position.z>.1f,"VR closed front door");
        cfg.teleport=false;cfg.holoport=true;ResetXRMove();Frames(Vector2.zero);
        Frames(Vector2.up,0,160);Frames(Vector2.zero,0,35);
        AssertRoom(body.position.z>.1f,"preview respects locked door");
        r.Mark("stairs");MoveDoors(1);
        Place(V(12.83f,0,9),90);Physics.SyncTransforms();ResetXRMove();Frames(Vector2.zero);
        Frames(Vector2.up,0,240);Frames(Vector2.zero,0,36);
        AssertRoom(Mathf.Abs(body.position.y+1.4f)<.02f,"holo upper flight "+body.position);
        cfg.holoport=false;
        Place(V(12.91f,0,9),90);Physics.SyncTransforms();ResetXRMove();Frames(Vector2.zero);
        for(int i=0;i<55;i++){
            float height=body.position.y;
            DriveXR(.01f,Vector2.up,0,false);
            AssertRoom(Mathf.Abs(height-body.position.y)<.001f||BlinkAlpha>.99f,"stairs hidden during height change");
        }
        AssertRoom(Mathf.Abs(body.position.y+1.4f)<.02f,"continuous VR stairs reach landing");
        cfg.teleport=true;ResetXRMove();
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
        AssertRoom(!ValidXRPose(Vector3.zero,new Quaternion(0,0,0,0))&&
            !ValidXRPose(V(float.NaN,0,0),Quaternion.identity),"reject invalid tracking samples");
        SetOrigin(Vector3.up*1.59f,true);
        var facing=Quaternion.Euler(3,22,0);
        SetHeadPose(head,facing);
        var previous=eye.position;
        for(int step=1;step<=360;step++){
            var look=Quaternion.Euler(3+32*Mathf.Sin(step*Mathf.Deg2Rad),22+step,0);
            AssertRoom(!JumpedXR(head,look),"continuous head turn across yaw wrap");
            SetHeadPose(head,look);
            AssertRoom((eye.position-previous).sqrMagnitude<.000001f&&
                Quaternion.Angle(eye.localRotation,look)<.1f,"head turn without drift or filter delay");
        }
        for(int i=0;i<10;i++)NextViewport(.01f,1.2f);
        AssertRoom(viewport==1,"ignore GPU spikes");
        for(int i=0;i<500;i++)NextViewport(.01f,1.2f);
        AssertRoom(viewport==.8f,"limit adaptive viewport reduction");
        for(int i=0;i<100;i++)NextViewport(.01f,.5f);
        AssertRoom(viewport==.8f,"avoid viewport oscillation");
        for(int i=0;i<3000;i++)NextViewport(.01f,.5f);
        AssertRoom(viewport==1,"restore viewport with sustained headroom");
        var rebased=head+V(2,-1.2f,.85f);
        AssertRoom(JumpedXR(rebased,facing)&&!JumpedXR(head+V(.01f,0,0),facing),"distinguish tracking discontinuity");
        ResumeXR(rebased,facing);
        AssertRoom((eye.position-previous).sqrMagnitude<.000001f&&waitNeutral,"no room jump after tracking resumes");
        SetHeadPose(rebased+V(.03f,0,0),facing);
        AssertRoom(Mathf.Abs(Vector3.Distance(previous,eye.position)-.03f)<.0001f,"one to one head translation");
        Debug.Log("VR COMFORT CHECK COMPLETE");
    }
}
