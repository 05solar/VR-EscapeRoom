using UnityEngine;
using System;
[Serializable] public class Options {
    public int bright=50,quality=1,master=80,dialog=100,fx=80,bgm=60,sens=50,text=0,turn=0,width=1600,height=900;
    public bool full,toggle,caption=true,soundText,left,teleport=true,button=true,single;
    public int comfortVersion,vrSpeed=1,vrShade=1;
    public void ComfortDefaults(){
        comfortVersion=1;teleport=true;turn=0;vrSpeed=1;vrShade=1;
    }
    public KeyCode use=KeyCode.X;
}
public partial class Spring {
    Options cfg,edit;
    int tab;
    bool binding,returnToTitle;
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
            case 2:edit.sens=50;edit.toggle=false;edit.left=edit.single=false;edit.button=true;edit.use=d.use;break;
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
            Label(label,545,y,377,53,21);Btn(value,937,y,361,53,change);y+=73;
        }
        void Range(string name,int val,Action<int> fn){
            int yy=y;Label(name,545,y,321,54,21);
            Btn("－",919,y,55,53,()=>fn(Math.Max(0,val-5)));Btn("+",1246,y,53,53,()=>fn(Math.Min(100,val+5)));
            Box(992,y+38,235,3,Muted,.54f);Box(992,y+38,val*2.35f,3);
            Label(val+"%",994,y-6,235,40,18,Ivory,true);
            if(Hover(991,yy,236,52)&&(Input.GetMouseButton(0)||xrClick))fn(Mathf.Clamp((int)((pointer.x-992)/2.35f),0,100));y+=73;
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
                    Row("주손",edit.left?"왼손":"오른손",()=>edit.left=!edit.left);
                    Row("버튼 휘두르기",State(edit.button),()=>edit.button=!edit.button);
                    Row("한 손 조작",State(edit.single),()=>edit.single=!edit.single);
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
                Row("이동",edit.teleport?"순간이동":"연속 이동",()=>edit.teleport=!edit.teleport);
                Row("회전",new[]{"30°씩","45°씩","연속 회전"}[edit.turn],()=>edit.turn=(edit.turn+1)%3);
                Row("연속 이동 속도",new[]{"느리게","보통","빠르게"}[edit.vrSpeed],()=>edit.vrSpeed=(edit.vrSpeed+1)%3);
                Row("이동 중 주변부 어둡기",new[]{"끔","약하게","강하게"}[edit.vrShade],()=>edit.vrShade=(edit.vrShade+1)%3);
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
