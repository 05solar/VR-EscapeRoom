using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Spring {
    const string Ivory="f3eddc",Muted="bacac5",Accent="f6c176",BG="101919";
    Canvas canvas;RectTransform ui;
    List<Text> texts=new List<Text>();List<RawImage> boxes=new List<RawImage>();
    readonly List<Shadow> labelEffects=new List<Shadow>(2);
    int tn,bn,uiFocus=-1,choices,lastCount;
    bool redraw,pin;
    Vector2 pointer;
    Action pending;
    string[] quotes={"뭐, 자물쇠 하나쯤이야. 일단 문제부터 볼까?","이게 다 무슨 글자야? 어, 저기 방망이 있네.","앞부분은 알겠는데, 뒤에는 뭐라는 거지?","읽는 거야 자신 있지. 근데 이 방망이, 원래 이렇게 무겁나?"};
    string[] skills={"모든 쪽지 판독   /   매우 강한 힘","쪽지 판독 불가   /   강한 힘","일부 쪽지 판독   /   보통 힘","모든 쪽지 판독   /   약한 힘"};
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
        a.font=serif?titleFont:font;a.color=C(c);a.text=s;a.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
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
            string tint=panel=="settings"?"ffffff":Accent;
            if(!plain||hover||focus||on)Box(x,y,w,h,on?tint:"ffffff",on?.19f:hover||focus?.175f:.068f);
            if(on||hover||focus)Box(x,y,3,h,tint);
            Label(s,x+9,y,w-18,h,size,hover||focus||on?tint:Ivory,!plain);
        }
        if((hover&&(Input.GetMouseButtonDown(0)||xrClick))||(focus&&(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))))pending=act;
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
        else if(panel=="overwrite"){
            Card("새 게임");Center("새 게임을 시작하면 기존 저장 기록을 덮어쓴다.",348);
            Btn("취소",490,538,285,60,()=>Show(""));Btn("새로 시작",820,538,285,60,()=>LoadRun(new Run()));
        }else if(panel=="mirror")Mirror();
        else if(panel=="bag")Bag();
        else if(panel=="meal")MealScreen();
        else if(panel=="bath")BathChoice();
        else if(panel=="bathFilm")BathScreen();
        else if(panel!="")Device();
        else if(r.phase=="menu")Title();
        else if(r.phase=="result")Result();
        else if(Free){
            Gear();
            StaminaBar();
            if(target&&target.id=="mirror"&&!vr){
                Label("인물 선택    ·    왼쪽 클릭 또는 "+cfg.use+" 키",535,645,530,44,22,"ffffff",true,outline:true);
            }else if(target&&target.label!=""&&!vr){
                Vector3 q=cam.WorldToViewportPoint(focus);
                float f=Mathf.Min(Screen.width/1600f,Screen.height/900f);
                float x=800+(q.x-.5f)*Screen.width/f,y=Mathf.Clamp(450+(.5f-q.y)*Screen.height/f,42,805);
                if(target.id.StartsWith("i")||target is MealProp)y=y<126?y+103:y-87;
                Label(target.label,x-185,y-36,370,35,22,"ffffff",true,outline:true);
                Label(cfg.use.ToString(),x-170,y,340,31,19,"ffffff",true,outline:true);
            }
        }else{
            Box(-500,-250,2600,327,"090e10");Box(-500,823,2600,327,"090e10");
            Label(vr?"보조 버튼을 1초간 누르면 건너뛸 수 있다.":"space 를 길게 눌러 건너뛰기",1070,837,508,41,17,Muted,true);
            if(skip>0)Box(1315,881,216*skip,2);
        }
        if(subTime>0&&(!Menu||r.phase=="menu"&&panel==""||panel=="puzzle"&&puzzle==11&&r.Done(11))&&subtitle!="")Label(subtitle,110,ShowPickupNotice&&panel==""?623:729,1380,80,27,"ffffff",true,outline:true);
        if(ShowPickupNotice)PickupNotice();
        if(vr&&Menu&&panel!="bathFilm"&&panel!="bath"&&panel!="meal")Box(pointer.x-4,pointer.y-4,9,9,Accent);
        if(!vr&&fade>0)Box(-800,-600,3200,2100,"030505",Mathf.Min(1,fade*2.8f));
        for(int i=tn;i<texts.Count;i++)if(texts[i].gameObject.activeSelf)texts[i].gameObject.SetActive(false);
        for(int i=bn;i<boxes.Count;i++)if(boxes[i].gameObject.activeSelf)boxes[i].gameObject.SetActive(false);
        lastCount=choices;redraw=false;
        if(pending!=null){Fx("tick");pending();Save();}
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
        Box(122,169,54,2,Accent);Label("미스터리   /   방 탈출",195,146,360,45,18,Accent);
        Label("마지막 태엽",114,192,600,133,94,Ivory,false,true);
        Label("T H E    L A S T    S P R I N G",123,322,486,36,19,Muted);
        int y=438;
        void Entry(string s,Action cb){Btn(s,119,y,293,60,cb,false,true,26);y+=70;}
        Entry("새 게임",()=>{if(saved==null)LoadRun(new Run());else Show("overwrite");});
        if(saved!=null)Entry("이어하기",()=>LoadRun(saved));
        Entry("설정",OptionsMenu);Entry("종료",()=>Application.Quit());
        Box(123,784,372,1,Muted,.42f);
        Label(vr?"트리거를 누르면 선택할 수 있다.":"WASD로 이동하고 마우스로 둘러본다. "+cfg.use+" 키로 조사하고 E 키로 가방을 연다.",124,795,850,46,17,Muted);
    }
    void Center(string s,int y,int size=26,string c=Ivory,int h=76)=>Label(s,355,y,890,h,size,c,true);
    void Card(string title,bool close=true){
        Box(295,148,1010,598,BG,.97f);Box(295,148,1010,3,Accent);
        Label(title,344,169,793,70,32,Ivory);Box(344,249,905,1,Muted,.5f);
        if(close)Btn("×",1189,171,65,56,()=>Show(""),false,false,30);
    }
    void Mirror(){
        if(!testing&&portrait){
            BasePose(portrait.GetComponent<Actor>(),Time.time);
            if(!vr&&Input.GetMouseButton(0)&&Hover(223,102,598,696))
                portrait.Rotate(0,-Input.GetAxisRaw("Mouse X")*4,0);
            previewCam.Render();
        }
        Box(194,73,1212,754,BG,.969f);
        Box(223,102,598,696,"ffffff",1,previewRT);
        if(!vr)Label("드래그하면 인물을 돌려 볼 수 있다.",244,752,552,31,17,"ceddd8",true);
        Label("인물 선택",879,120,489,72,41,Ivory,false,true);
        int delta=Input.GetKeyDown(KeyCode.RightArrow)?1:Input.GetKeyDown(KeyCode.LeftArrow)?-1:0;
        if(delta!=0){pick=(pick+delta+4)%4;Preview();}
        for(int i=0;i<4;i++){
            int j=i;Btn(Run.Level[i]+"    /    "+Run.Jobs[i],873,221+i*75,476,63,()=>{pick=j;Preview();},pick==i,true,23);
        }
        Label(quotes[pick],882,528,465,89,22);
        Label(skills[pick],882,620,465,56,18,Accent);
        Btn("취소",873,712,135,61,()=>Show(""));Btn("이 모습으로",1020,712,325,61,ChooseAppearance,true);
    }
    void ChooseAppearance(){
        r.Choose(pick);Hands();Show("");introStage=0;
        r.Mark("crouchIntro");
        Tell("이제 현관으로 나갈 수 있다.");
    }
    void Result(){
        Card(EndingTitle(),false);Center(Run.Jobs[r.hero]+"    /    "+r.result,273,34,Accent);
        Center("소요 시간     "+Run.Clock(1800-r.left),366);
        Center("녹음테이프    "+(r.bag.Contains("녹음테이프")?"확보":"—")+"          방송 메모    "+(r.Done(11)?"확보":"—"),453,22,Muted);
        Btn("다시 도전",351,602,248,67,Retry);Btn("거울에서 다시 선택",620,602,363,67,()=>{LoadRun(new Run{pos=V(2,0,-2.46f)});pick=1;Show("mirror");Preview();});
        Btn("메인으로",1004,602,245,67,Main);
    }
}
