using UnityEngine;
using System;
[Serializable] public class Options {
    public int bright=50,quality=1,master=80,dialog=100,fx=80,bgm=60,sens=50,text=0,turn=3,width=1600,height=900;
    public bool full,toggle,caption=true,soundText,left,teleport,button=true,single,moveRight=true;
    public bool vrComfort=true,holoport=true;
    public bool PreviewMove=>holoport&&!teleport;
    public string MoveName=>teleport?"한 걸음 순간이동":PreviewMove?"홀로포트":"연속 이동";
    public void CycleMove(){
        if(teleport){teleport=false;holoport=true;}
        else if(holoport)holoport=false;
        else teleport=true;
    }
    public int comfortVersion,vrSpeed,vrShade=2,batTilt;
    // Indices 0, 1 and 2 retain the previous 30, 45 and smooth settings.
    const int CurrentComfort=5;
    public float WalkRate=>vrSpeed==0?1f:vrSpeed==1?1.5f:2f;
    public int SnapAngle=>turn==3?20:turn==0?30:turn==1?45:0;
    public int TurnRate=>turn==4?90:turn==5?120:60;
    public string TurnName=>turn==6?"직접 몸 돌리기":SnapAngle>0?SnapAngle+"°씩":"연속 회전  ·  초당 "+TurnRate+"°";
    public void CycleTurn()=>turn=turn switch {3=>0,0=>1,1=>2,2=>4,4=>5,5=>6,_=>3};
    public void SetComfort(bool enabled){
        vrComfort=enabled;turn=enabled?3:4;holoport=enabled;teleport=false;
        vrSpeed=enabled?0:1;vrShade=enabled?2:1;
    }
    public void UpgradeComfort(){
        if(comfortVersion>=CurrentComfort)return;
        if(comfortVersion<2){teleport=false;moveRight=true;}
        // Preserve explicit teleport, handedness and controller preferences.
        // Replace the old continuous comfort profile once on upgrade.
        holoport=!teleport;
        vrComfort=true;turn=3;vrSpeed=0;vrShade=2;
        comfortVersion=CurrentComfort;
    }
    public void ComfortDefaults(){
        teleport=false;moveRight=true;SetComfort(true);comfortVersion=CurrentComfort;
    }
    public KeyCode use=KeyCode.X;
}
public partial class Spring {
    Options cfg,edit;
    int tab;
    bool binding,returnToTitle;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("advapi32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,ExactSpelling=true)]
    static extern int RegGetValueW(IntPtr hive,string subkey,string name,uint flags,IntPtr type,[System.Runtime.InteropServices.Out] byte[] data,ref uint bytes);
#endif
    void LoadPreferences(){
        if(PlayerPrefs.HasKey("prefs")){
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("prefs"),cfg);
            return;
        }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        try{
            // Unity's Windows PlayerPrefs key for "prefs" in the previous build.
            var bytes=new byte[4096];
            uint length=(uint)bytes.Length;
            var currentUser=new IntPtr(unchecked((int)0x80000001));
            if(RegGetValueW(currentUser,@"Software\Studio 946\마지막 태엽","prefs_h187012439",8,
                IntPtr.Zero,bytes,ref length)!=0)return;
            string json=System.Text.Encoding.UTF8.GetString(bytes,0,(int)length).TrimEnd('\0');
            JsonUtility.FromJsonOverwrite(json,cfg);
            PlayerPrefs.SetString("prefs",json);
            PlayerPrefs.Save();
        }catch(System.Exception e){Debug.LogWarning(e.Message);}
#endif
    }
    void OptionsMenu(){edit=JsonUtility.FromJson<Options>(JsonUtility.ToJson(cfg));tab=0;binding=false;Show("settings");}
    void CloseOptions()=>ExitSettings(false);
    void ExitSettings(bool title){
        returnToTitle=title;
        if(JsonUtility.ToJson(edit)!=JsonUtility.ToJson(cfg))Show("discard");
        else FinishSettings();
    }
    void FinishSettings(){
        if(!returnToTitle){Show("");return;}
        Save();Main();
    }
    void Defaults(){
        var d=new Options();
        switch(tab){
            case 0:edit.bright=50;edit.quality=1;edit.full=false;edit.width=1600;edit.height=900;break;
            case 1:edit.master=80;edit.dialog=100;edit.fx=80;edit.bgm=60;break;
            case 2:edit.sens=50;edit.toggle=false;edit.left=edit.single=false;edit.button=true;edit.batTilt=0;edit.use=d.use;break;
            case 3:edit.text=0;edit.caption=true;edit.soundText=false;break;
            case 4:edit.ComfortDefaults();break;
        }
    }
    void Settings(){
        if(panel=="discard"){
            Card("지금 닫으면 변경한 설정이 저장되지 않는다.",false);
            Btn("계속 수정",449,452,310,64,()=>Show("settings"));
            Btn(returnToTitle?"변경을 취소하고 처음 화면으로":"저장 안 하고 닫기",786,452,432,64,FinishSettings);return;
        }
        Box(240,110,1120,680,"000000",.7f);Label("게임 설정",282,112,540,65,31);
        Btn("×",1278,117,54,51,CloseOptions,false,true,31);
        Box(241,178,1118,1,"ffffff",.5f);Box(241,718,1118,1,"ffffff",.5f);
        string[] tabs={"화면","소리","조작","인터페이스","VR 편의"};
        for(int i=0;i<5;i++){int j=i;Btn(tabs[i],271,222+i*56,205,52,()=>{tab=j;binding=false;},i==tab,true);}
        Label(tabs[tab],541,210,703,54,26);int y=293;
        void Row(string label,string value,Action change){
            Label(label,545,y,377,53,21);Btn(value,937,y,361,53,change);y+=tab==4?60:73;
        }
        void Range(string name,int val,Action<int> fn){
            int yy=y;Label(name,545,y,321,54,21);
            Btn("－",919,y,55,53,()=>fn(Math.Max(0,val-5)));Btn("+",1246,y,53,53,()=>fn(Math.Min(100,val+5)));
            Box(992,y+38,235,3,Muted,.54f);Box(992,y+38,val*2.35f,3);
            Label(val+"%",994,y-6,235,40,18,Ivory,true);
            if(Hover(991,yy,236,52)&&(Input.GetMouseButton(0)||xrHeldClick))fn(Mathf.Clamp((int)((pointer.x-992)/2.35f),0,100));y+=73;
        }
        string State(bool b)=>b?"켬":"끔";
        switch(tab){
            case 0:
                if(!vr){
                    Row("화면 모드",edit.full?"전체 화면":"창",()=>edit.full=!edit.full);
                    Row("해상도",edit.width+" × "+edit.height,()=>{
                        edit.width=edit.width==1600?1920:edit.width==1920?1280:1600;edit.height=edit.width*9/16;
                    });
                }
                Row("그래픽 품질",new[]{"낮음","중간","높음"}[edit.quality],()=>edit.quality=(edit.quality+1)%3);
                Range("밝기",edit.bright,v=>edit.bright=v);break;
            case 1:
                Range("전체",edit.master,v=>edit.master=v);Range("방송·악당 음성",edit.dialog,v=>edit.dialog=v);
                Range("효과",edit.fx,v=>edit.fx=v);Range("배경음",edit.bgm,v=>edit.bgm=v);break;
            case 2:
                if(vr){
                    Row("도구를 쥐는 손",edit.left?"왼손":"오른손",()=>edit.left=!edit.left);
                    Row("트리거로도 휘두르기",State(edit.button),()=>edit.button=!edit.button);
                    Row("한 손 조작",State(edit.single),()=>edit.single=!edit.single);
                    Label("방망이 각도",545,y,265,53,21);
                    Btn("위로",855,y,104,53,()=>edit.batTilt=Math.Max(-60,edit.batTilt-5));
                    Btn(edit.batTilt==0?"기본 0°":(edit.batTilt<0?"위 ":"아래 ")+Math.Abs(edit.batTilt)+"°",970,y,201,53,()=>edit.batTilt=0);
                    Btn("아래로",1182,y,116,53,()=>edit.batTilt=Math.Min(60,edit.batTilt+5));
                    y+=63;
                    Label("왼손 "+(leftPad.live?"연결됨":"추적 대기")+"     오른손 "+(rightPad.live?"연결됨":"추적 대기"),545,y,753,38,19,Muted);
                    Label(ActionKey+" 상호작용·선택    "+BagKey+" 가방    "+BackKey+" 뒤로·길게 눌러 영상 건너뛰기",545,y+38,753,38,19,Muted);
                    Label(SingleXR?PlayHand+" 그립 + "+BackKey+" 설정    "+PlayHand+" 그립 + "+ActionKey+" 양손 전환":ToolKey+" 도구 넣기·방망이 꺼내기    "+SupportHand+" 그립 양손 잡기",545,y+76,753,38,19,Muted);
                }else{
                    Range("마우스 감도",edit.sens,v=>edit.sens=Math.Max(5,v));
                    Row("조사 · 줍기",binding?"사용할 키를 누른다.":edit.use.ToString(),()=>binding=true);
                    if(binding)for(KeyCode k=KeyCode.A;k<=KeyCode.Z;k++)if(Input.GetKeyDown(k)&&!"WASDQCE".Contains(k.ToString())){edit.use=k;binding=false;}
                    Row("양손 자세",edit.toggle?"전환":"유지",()=>edit.toggle=!edit.toggle);
                    Label("E 키나 Tab 키를 누르면 가방을 열고 닫을 수 있다.",545,y,753,50,19,Muted);
                }break;
            case 3:
                Row("글자 크기",(100+25*edit.text)+"%",()=>edit.text=(edit.text+1)%3);
                Row("방송·악당 자막",State(edit.caption),()=>edit.caption=!edit.caption);
                Row("효과음 자막",State(edit.soundText),()=>edit.soundText=!edit.soundText);break;
            case 4:
                Row("멀미 완화",State(edit.vrComfort),()=>edit.SetComfort(!edit.vrComfort));
                if(!edit.single)Row("스틱 배치",edit.moveRight?"오른손 이동 · 왼손 회전":"왼손 이동 · 오른손 회전",()=>edit.moveRight=!edit.moveRight);
                Row("이동",edit.MoveName,edit.CycleMove);
                Row("회전",edit.TurnName,edit.CycleTurn);
                Row(edit.PreviewMove?"캐릭터 이동 속도":"연속 이동 속도",new[]{"느리게  ·  1.0 m/s","보통  ·  1.5 m/s","빠르게  ·  2.0 m/s"}[edit.vrSpeed],()=>edit.vrSpeed=(edit.vrSpeed+1)%3);
                Row("연속 이동 시 주변부 어둡기",new[]{"끔","약하게","강하게"}[edit.vrShade],()=>edit.vrShade=(edit.vrShade+1)%3);
                if(edit.PreviewMove)Label("스틱을 밀어 캐릭터를 옮기고 놓으면 따라간다.",240,532,284,110,18,Muted,true);
                if(vr)Row("기준 높이","재설정",Recenter);
                else Label("VR로 실행할 때 적용된다.",545,y,753,50,19,Muted);
                break;
        }
        Btn("기본값",267,731,148,46,Defaults);
        if(r.phase!="menu")Btn("처음 화면으로",439,731,236,46,()=>ExitSettings(true));
        Btn("취소",963,731,161,46,()=>Show(""));
        Btn("적용",1144,731,171,46,()=>{cfg=edit;PlayerPrefs.SetString("prefs",JsonUtility.ToJson(cfg));PlayerPrefs.Save();Apply(true);Show("");},true);
    }
}
