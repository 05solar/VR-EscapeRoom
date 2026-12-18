using UnityEngine;

public partial class Spring {
    int playbackIndex=-1;
    float nextBeat;
    TextMesh rehearsalLine;
    static readonly string[] rehearsalSamples={"step","clap","curtain"};
    void SoundDesk(){
        Case(caseBody,3.834f,2.258f,0,false);
        Plate(caseBody,0,.618f,-.267f,2.924f,.459f,.073f,Carbon);
        rehearsalLine=Stamp(caseBody,playbackIndex<0?"시연 녹음":"재생 중",0,.624f,-.314f,.202f,Enamel);
        for(int i=0;i<Run.Answer[8].Length;i++){
            Pin(caseBody,(i-2.5f)*.349f,.181f,-.284f,.146f,.069f,r.digits[8].Length>i?Jade:Carbon);
        }
        for(int i=0;i<3;i++){
            int channel=i;
            Keycap(caseBody,(i-1)*1.083f,-.219f,1.015f,Run.Symbols[8][i],()=>{
                if(playbackIndex>=0)return;
                r.digits[8]+=channel;Fx(rehearsalSamples[channel]);
                if(r.digits[8].Length==Run.Answer[8].Length)Submit();
                if(!r.Done(8))rebuild=true;
            });
        }
        Keycap(caseBody,-.695f,-.736f,1.182f,"재생",()=>{
            playbackIndex=0;nextBeat=Time.unscaledTime;
        },true);
        Keycap(caseBody,.695f,-.736f,1.182f,"지우기",()=>{
            playbackIndex=-1;r.digits[8]="";Fx("remote");rebuild=true;
        });
    }
    void PlayRehearsal(float now){
        if(now<nextBeat)return;
        if(playbackIndex==Run.Rehearsal.Length){
            playbackIndex=-1;rehearsalLine.text="시연 녹음";return;
        }
        int c=Run.Rehearsal[playbackIndex]-'0';
        Fx(rehearsalSamples[c]);
        rehearsalLine.text=(playbackIndex+1)+" / 6      "+Run.Symbols[8][c];
        nextBeat=now+Mathf.Max(.91f,sounds[rehearsalSamples[c]].length+.05f);
        playbackIndex++;
    }
    void RelayBoard(){
        var t=caseBody;
        Case(t,3.88f,3.206f,0,false);
        Stamp(t,"운반기   /   배전반",0,1.224f,-.279f,.219f,Enamel);
        for(int j=0;j<9;j++){
            int cell=j;
            float x=-.625f+(j%3-1)*.816f,y=.646f-(j/3)*.732f;
            bool lit=(r.circuit&(1<<j))!=0;
            var key=Node(t,V(x,y,-.276f));
            Plate(key,0,0,0,.722f,.649f,.121f,Carbon);
            Plate(key,0,0,-.086f,.665f,.595f,.116f,lit?"6cb998":"514036");
            Pin(key,.225f,.198f,-.143f,.085f,.034f,lit?Enamel:Carbon);
            Stamp(key,(j+1).ToString(),0,0,-.152f,.241f,lit?Carbon:Enamel);
            Touch(key,.712f,.649f,-.169f,_=>{
                r.SwitchRelay(cell);Fx(r.Powered?"snap":"dial");rebuild=true;
            });
        }
        Plate(t,.958f,.492f,-.272f,1.158f,.466f,.063f,Carbon);
        meter=Stamp(t,"08:00",.958f,.491f,-.319f,.226f,Enamel);
        Keycap(t,.959f,-.074f,1.095f,r.lift<0?"시작":r.lift<480?"작동 중":"도착",()=>{
            if(r.lift<0){r.lift=0;Fx("lift");rebuild=true;}
        },r.lift>=0);
        Keycap(t,.959f,-.747f,1.095f,"초기화",()=>{r.circuit=Run.InitialCircuit;Fx("remote");rebuild=true;});
        Stamp(t,"전원",.96f,.956f,-.282f,.166f,Brass);
    }
}
