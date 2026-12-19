using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Spring {
    const string Ivory="f3eddc",Muted="bacac5",BG="101919";
    Canvas canvas;RectTransform ui;
    List<Text> texts=new List<Text>();List<RawImage> boxes=new List<RawImage>();
    readonly List<Shadow> labelEffects=new List<Shadow>(2);
    int tn,bn,uiFocus=-1,choices,lastCount;
    bool redraw,pin;
    Vector2 pointer;
    Action pending;
    string[] quotes={"여고생 1명의 전투력은 전차 1대와 맞먹는다.","이게 다 무슨 글자야? 어, 저기 방망이 있네.","앞부분은 알겠는데, 뒤에는 뭐라는 거지?","읽는 거야 자신 있지. 근데 이 방망이, 원래 이렇게 무겁나?"};
    Texture2D settingsGear;
    void InitUI(){
        settingsGear=Resources.Load<Texture2D>("SettingsGear");
        canvas=new GameObject("화면",typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode=vr?RenderMode.WorldSpace:RenderMode.ScreenSpaceOverlay;
        ui=new GameObject("Frame",typeof(RectTransform)).GetComponent<RectTransform>();ui.SetParent(canvas.transform,false);ui.sizeDelta=new Vector2(1600,900);
        if(vr){
            canvas.gameObject.layer=ui.gameObject.layer=5;
            var a=(RectTransform)canvas.transform;a.sizeDelta=ui.sizeDelta;a.localScale=Vector3.one*.00152f;canvas.worldCamera=cam;pin=true;
        }
    }
    T Widget<T>(List<T> pool,int index,float x,float y,float w,float h)where T:Graphic{
        T a;
        if(index==pool.Count){
            a=new GameObject(typeof(T).Name,typeof(RectTransform)).AddComponent<T>();
            if(vr)a.gameObject.layer=5;
            pool.Add(a);a.raycastTarget=false;a.transform.SetParent(ui,false);
        }else a=pool[index];
        if(!a.gameObject.activeSelf)a.gameObject.SetActive(true);
        var q=a.rectTransform;
        q.anchoredPosition=new Vector2(x+w*.5f-800,450-y-h*.5f);q.sizeDelta=new Vector2(w,h);
        if(redraw||Menu||r.phase!="play"||ShowPickupNotice)q.SetAsLastSibling();
        return a;
    }
    RawImage Box(float x,float y,float w,float h,string c=Ivory,float alpha=1,Texture texture=null){
        var a=Widget(boxes,bn++,x,y,w,h);Color col=C(c);col.a=alpha;a.color=col;a.texture=texture;return a;
    }
    void Label(string s,float x,float y,float w,float h,int size=24,string c=Ivory,bool center=false,bool serif=false,bool shadow=false,bool outline=false){
        if(string.IsNullOrEmpty(s))return;
        var a=Widget(texts,tn++,x,y,w,h);
        a.font=font;a.color=C(c);a.text=s;a.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        a.fontSize=serif?size:Mathf.RoundToInt(size*(1+cfg.text*.25f));
        a.resizeTextForBestFit=true;a.resizeTextMaxSize=a.fontSize;a.resizeTextMinSize=11;
        // Pooled labels can switch between a drop shadow, an outline and plain text.
        // Outline derives from Shadow, so match the effect type before reusing it.
        a.GetComponents(labelEffects);
        bool matched=false;
        foreach(var effect in labelEffects){
            effect.enabled=effect is Outline?outline:shadow;
            matched|=effect.enabled;
        }
        if(!matched&&(outline||shadow)){
            Shadow effect=outline?a.gameObject.AddComponent<Outline>():a.gameObject.AddComponent<Shadow>();
            effect.effectColor=outline?Color.black:new Color(0,0,0,.89f);
            effect.effectDistance=outline?new Vector2(1.8f,-1.8f):new Vector2(1.6f,-1.7f);
        }
    }
    bool Hover(float x,float y,float w,float h)=>new Rect(x,y,w,h).Contains(pointer);
    void Btn(string s,float x,float y,float w,float h,Action act,bool on=false,bool plain=false,int size=22,bool textOnly=false){
        bool hover=Hover(x,y,w,h),focus=choices++==uiFocus;
        if(textOnly){
            Label(s,x,y,w,h,size+(hover||focus?4:0),"ffffff",true,outline:true);
        }else{
            bool active=hover||focus;
            if(!plain||active||on)Box(x,y,w,h,"ffffff",active?.24f:on?.15f:.068f);
            Label(s,x+9,y,w-18,h,size,active||on?"ffffff":Ivory,!plain);
        }
        if((hover&&(Input.GetMouseButtonDown(0)||xrClick))||(focus&&(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))))pending=act;
    }
    const string MissionColor="ff982e";
    const string SkipPrompt="SPACE 를 길게 눌러 건너뛰기";
    // Keep HUD text at the display edges even when the centre canvas is letterboxed.
    Vector2 HudMargin=>vr?Vector2.zero:new Vector2(
        Mathf.Max(0,Screen.width/ui.localScale.x-1600)*.5f,
        Mathf.Max(0,Screen.height/ui.localScale.y-900)*.5f);
    void Mission(string objective){
        var extra=HudMargin;
        Label(objective,42-extra.x,25-extra.y,1080,55,29,MissionColor,outline:true);
    }
    void SkipHint(float progress){
        var extra=HudMargin;
        float right=1560+extra.x,bottom=878+extra.y;
        Label(vr?BackKey+" 버튼을 길게 눌러 건너뛰기":SkipPrompt,right-460,bottom-45,460,45,22,"ffffff",outline:true);
        texts[tn-1].alignment=TextAnchor.MiddleRight;
        if(progress>0)Box(right-230,bottom,230*Mathf.Clamp01(progress),3);
    }
    void Interface(){
        if(vr)VRPointer();
        else{
            float scale=testing?.66f:Mathf.Min(Screen.width/1600f,Screen.height/900f);
            ui.localScale=Vector3.one*scale;
            pointer=new Vector2(800+(Input.mousePosition.x-Screen.width*.5f)/scale,450-(Input.mousePosition.y-Screen.height*.5f)/scale);
            if(Cursor.lockState==CursorLockMode.Locked)pointer=Vector2.one*-500;
        }
        tn=bn=choices=0;pending=null;
        if(Menu&&lastCount>0){
            if(Input.GetKeyDown(KeyCode.Tab)&&panel!="bag"||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.UpArrow))
                uiFocus=(uiFocus+(Input.GetKey(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.UpArrow)?-1:1)+lastCount)%lastCount;
        }
        if(vr&&filmMode)Box(0,0,1600,900,"ffffff",1,filmRT);
        if(panel=="settings"||panel=="discard")Settings();
        else if(panel=="endings")Gallery();
        else if(panel=="overwrite"){
            Card("새 게임");Center("게임을 새로 시작하면 기존 저장 기록을 덮어 씁니다.",348);
            Btn("취소",490,538,285,60,()=>Show(""));Btn("새로 시작",820,538,285,60,()=>BeginNews());
        }else if(panel=="mirror")Mirror();
        else if(panel=="bag")Bag();
        else if(panel=="screening")ScreeningView();
        else if(panel=="meal"){MealScreen();SkipHint(mealSkip);}
        else if(panel=="bath")BathChoice();
        else if(panel=="bathFilm")BathScreen();
        else if(panel!="")Device();
        else if(r.phase=="menu")Title();
        else if(r.phase=="result")Result();
        else if(Free){
            Gear();
            StaminaBar();
            if(r.phase=="home"||r.phase=="forest")Mission(HomeObjective);
            if(target&&target.id=="mirror"&&!vr){
                Label("인물 선택    ·    왼쪽 클릭 또는 "+cfg.use+" 키",535,645,530,44,22,"ffffff",true,outline:true);
            }else if(target&&target.label!=""&&!vr){
                Vector3 q=cam.WorldToViewportPoint(focus);
                float f=Mathf.Min(Screen.width/1600f,Screen.height/900f);
                float x=800+(q.x-.5f)*Screen.width/f,y=Mathf.Clamp(450+(.5f-q.y)*Screen.height/f,42,805);
                if(target.id.StartsWith("memo")){
                    float top=y,bottom=y;
                    for(int i=0;i<4;i++){
                        var corner=target.transform.TransformPoint(V(i%2==0?-.097f:.097f,i<2?-.115f:.115f,0));
                        float edge=450+(.5f-cam.WorldToViewportPoint(corner).y)*Screen.height/f;
                        top=Mathf.Min(top,edge);bottom=Mathf.Max(bottom,edge);
                    }
                    y=top>101?top-48:Mathf.Min(805,bottom+50);
                }else if(IsShelfBook(target)||target.id.StartsWith("i")||target is MealProp)y=y<126?y+103:y-87;
                Label(target.label,x-185,y-36,370,35,22,"ffffff",true,outline:true);
                Label(cfg.use.ToString(),x-170,y,340,31,19,"ffffff",true,outline:true);
            }
        }else SkipHint(skip);
        if(subTime>0&&(!Menu||r.phase=="menu"&&panel==""||panel=="puzzle"&&puzzle==11&&r.Done(11))&&subtitle!=""){
            if(spokenSubtitle||!Free&&!Menu)Label(subtitle,70,Free?728:753,1460,74,29,"ffffff",true,outline:true);
            else Label(subtitle,110,ShowPickupNotice&&panel==""?623:729,1380,80,27,"ffffff",true,outline:true);
        }
        if(ShowPickupNotice&&!scouting)PickupNotice();
        if(vr&&scouting){
            float meters=Vector3.Distance(body.position,scout.transform.position);
            Label($"스틱 놓기  ·  {meters:0.0} m 이동      {BackKey}  취소",284,695,1032,52,22,"ffffff",true,outline:true);
        }
        if(vr&&tracked&&!controllersReady)Label("컨트롤러 추적 대기 중   ·   손을 앞으로 뻗고 버튼을 누르세요",245,790,1110,55,23,"ffffff",true,outline:true);
        if(vr&&controllersReady&&Menu&&!DirectBoard&&panel!="bathFilm"&&panel!="meal"&&panel!="screening"){
            string buttons=ActionKey+" 선택";
            if(panel!=""&&panel!="overwrite")buttons+="    "+BackKey+" 닫기";
            if(IsDetail&&!SingleXR&&controls.Exists(c=>c.reverse))buttons+="    "+ToolKey+" 역회전";
            Label(buttons,50,850,1500,44,22,"ffffff",true,outline:true);
            Box(pointer.x-7,pointer.y-7,14,14,"080b0f");
            Box(pointer.x-5,pointer.y-5,10,10,"ffffff");
        }
        if(!vr&&fade>0)Box(-800,-600,3200,2100,"030505",Mathf.Min(1,fade*2.8f));
        for(int i=tn;i<texts.Count;i++)if(texts[i].gameObject.activeSelf)texts[i].gameObject.SetActive(false);
        for(int i=bn;i<boxes.Count;i++)if(boxes[i].gameObject.activeSelf)boxes[i].gameObject.SetActive(false);
        lastCount=choices;redraw=false;
        if(pending!=null){
            if(!IsDetail&&panel!="bath"&&panel!="bag")Fx("ui");
            pending();Save();
        }
    }
    float StaminaFraction=>r.hero<0?1:Mathf.Clamp01(r.energy/Run.Max[r.hero]);
    void StaminaBar(){
        float amount=StaminaFraction;
        string color=r.hero<0?"b9bfbc":amount<.25f?"ed815d":"abd8bd";
        Box(609,847,382,39,BG,.88f);
        Box(625,862,350,9,"40504b");
        Box(625,862,350*amount,9,color);
    }
    void Gear(){
        if(Hover(1534,14,52,52)&&(Input.GetMouseButtonDown(0)||xrClick))pending=OptionsMenu;
        Box(1543,25,36,36,"000000",.68f,settingsGear);
        Box(1542,22,36,36,"ffffff",1,settingsGear);
    }
    void Title(){
        for(int i=0;i<75;i++)Box(-750+22*i,-600,22.15f,2100,"070f10",.97f*Mathf.SmoothStep(1,0,Mathf.InverseLerp(340,885,-750+22*i)));
        Label("방탈출",114,183,600,142,113,Ivory,false,true);
        int y=438;
        void Entry(string s,Action cb){Btn(s,119,y,293,60,cb,false,true,26);y+=70;}
        Entry("새 게임",()=>{if(saved==null)BeginNews();else Show("overwrite");});
        if(saved!=null)Entry("이어하기",()=>LoadRun(saved));
        Entry("엔딩 다시보기",OpenGallery);
        Entry("설정",OptionsMenu);Entry("종료",()=>Application.Quit());
    }
    void Center(string s,int y,int size=26,string c=Ivory,int h=76)=>Label(s,355,y,890,h,size,c,true);
    void Card(string title,bool close=true){
        Box(295,148,1010,598,BG,.97f);
        Label(title,344,169,793,70,32,Ivory);Box(344,249,905,1,Muted,.5f);
        if(close)Btn("×",1189,171,65,56,()=>Show(""),false,false,30);
    }
    void Mirror(){
        if(Input.GetKeyDown(KeyCode.RightArrow))ChangeAppearance(1);
        else if(Input.GetKeyDown(KeyCode.LeftArrow))ChangeAppearance(-1);
        if(!vr&&Input.GetMouseButton(0)&&Hover(312,102,420,696))
            dragYaw-=Input.GetAxisRaw("Mouse X")*4;
        RenderLineup(Time.deltaTime);
        Box(194,73,1212,754,BG,.969f);
        Box(223,102,598,696,"ffffff",1,previewRT);
        Btn("◀",232,401,80,98,()=>ChangeAppearance(-1),size:36,textOnly:true);
        Btn("▶",732,401,80,98,()=>ChangeAppearance(1),size:36,textOnly:true);
        if(!vr)Label("드래그하면 인물을 돌려 볼 수 있다.",244,752,552,31,17,"ceddd8",true);
        Label("인물 선택",876,128,245,42,22,Muted);
        float slide=vr?0:Mathf.Sign(wheelGoal-wheelFrom)*38*(1-Ease(.04f,.35f,swapAge));
        Label(Run.Level[pick],876+slide,205,473,46,26,Ivory);
        Label(Run.Jobs[pick],872+slide,251,473,84,55,Ivory,false,true);
        Label("“"+quotes[pick]+"”",876+slide,342,470,87,22,Muted);
        Box(876,454,466,1,Muted,.5f);
        void Stat(string title,int y,float value,string detail){
            Label(title,876,y,161,42,21,Ivory);
            Box(1048,y+19,185,6,"40504b");
            float delay=(y-486)*.00085f;
            float fill=vr?1:Ease(.04f+delay,.32f+delay,swapAge);
            if(value>0&&fill>0)Box(1048,y+19,185*value*fill,6,Ivory);
            Label(detail,1250,y,94,42,22,Ivory,true);
        }
        Stat("스태미너",486,(float)Run.Max[pick]/Run.Max[0],Run.Max[pick].ToString());
        Stat("양손 타격력",546,(float)Run.BatPower(pick)/Run.BatPower(0),Run.BatPower(pick).ToString());
        int grade=Run.Reading[pick];
        Stat("쪽지 판독",606,grade/3f,grade==0?"불가":grade==3?"전체":"일부");
        Btn("취소",873,712,135,61,()=>Show(""));Btn("이 모습으로",1020,712,325,61,ChooseAppearance,true);
    }
    void ChooseAppearance(){
        r.Choose(pick);Hands();Show("");introStage=0;
        if(vr&&mirrorPane)PrepareReflectionBody();
        if(vr&&cfg.PreviewMove)PrepareHoloport();
        r.Mark("crouchIntro");
        Say("hungry");
    }
    void Result(){
        Card(EndingTitle(),false);Center(Run.Jobs[r.hero]+"    /    "+r.result,273,34,Ivory);
        Center("소요 시간     "+Run.Clock(Run.LimitSeconds-r.left),366);
        if(r.phase=="result"&&r.result!="시간 초과")Center(r.Demolition?"부순 가구    "+r.FurnitureCount:HasRecording?"112 신고 후 세 명이 체포됐다.":"무사히 밖으로 빠져나왔다.",453,22,Muted);
        if(r.result=="시간 초과")Center("대학원생 셋은 졸업 작품 시연에 쓸 다음 행인을 찾아 다시 골목으로 향했다.",517,21,Ivory);
        Btn("다시 도전",351,602,248,67,Retry);Btn("거울에서 다시 선택",620,602,363,67,()=>{LoadRun(new Run{pos=V(2,0,-2.46f)});pick=1;Show("mirror");Preview();});
        Btn("메인으로",1004,602,245,67,Main);
    }
}
