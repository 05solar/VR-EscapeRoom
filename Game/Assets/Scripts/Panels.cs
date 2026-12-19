using UnityEngine;

public partial class Spring {
    int playbackIndex=-1,litActor=-1;
    float nextBeat;
    static readonly string[] rehearsalSamples={"step","clap","stageRustle"};
    void SoundDesk(){
        Gallery(13);
        Jewels(new string('1',r.digits[8].Length).PadRight(6,'0'));
        for(int j=0;j<3;j++){
            int actor=j,channel=(j+1)%3;
            float x=(j-1)*.865f;
            var playerToken=Node(caseBody,V(x,.34f,-.243f));
            Pin(playerToken,0,0,0,.539f,.035f,Carbon);
            Emblem(playerToken,j,0,0,-.046f,.475f);
            var light=Disk(playerToken,0,0,.028f,.686f,.022f,"6ffb234");
            motionCues.Add(now=>{
                bool on=litActor==actor&&nextBeat-now>.21f;
                light.gameObject.SetActive(on);
                playerToken.localPosition=V(x,.34f+(on?.12f:0)+.022f*Mathf.Sin(now*2+actor),-.243f);
            });
            var a=new Vector2(x,.22f);var b=new Vector2((channel-1)*.865f,-.763f);
            Link(caseBody,a,b,-.177f-j*.022f,.057f,Carbon);
            Link(caseBody,a,b,-.187f-j*.022f,.03f,j==2?"df8a52":"eed690");
            var button=BrassButton(x,-.83f,.461f,_=>{
                if(playbackIndex>=0)return;
                litActor=(actor+2)%3;nextBeat=Time.unscaledTime+.58f;
                PuzzleFx(rehearsalSamples[litActor]);
                r.digits[8]+=actor;
                if(r.digits[8].Length==Run.Answer[8].Length)Submit();
                rebuild=true;
            });
            Pin(button,0,0,-.079f,.172f,.047f,Brass);
        }
        var play=BrassButton(-1.62f,-.88f,.506f,_=>{
            playbackIndex=0;nextBeat=Time.unscaledTime;
        });
        for(int j=0;j<9;j++)Plate(play,(j-4)*.025f,0,-.078f,.029f,.239f-j*.025f,.017f,Enamel);
        ResetKnob(()=>{playbackIndex=litActor=-1;r.digits[8]="";},1.62f,-.88f);
    }
    void PlayRehearsal(float now){
        if(now<nextBeat)return;
        if(playbackIndex==Run.Rehearsal.Length){litActor=playbackIndex=-1;return;}
        litActor=Run.Rehearsal[playbackIndex++]-'0';
        string clip=rehearsalSamples[litActor];
        PuzzleFx(clip);nextBeat=now+Mathf.Max(.91f,sounds[clip].length+.05f);
    }
    void RelayBoard(){
        Gallery(12);
        var t=caseBody;
        bool walk=r.circuit==511;
        for(int j=0;j<9;j++){
            int cell=j;
            float x=(j%3-1)*.743f,y=.50f-(j/3)*.58f;
            bool visited=walk&&r.nightPath.Contains(j.ToString());
            bool here=walk&&r.nightPath.EndsWith(j.ToString());
            bool lit=(r.circuit&(1<<j))!=0&&!visited;
            var pane=ButtonAt(x,y,.515f,.469f,_=>{
                if(walk){
                    if(!r.VisitWindow(cell)){Reject();return;}
                    PuzzleFx(r.Powered?"snap":"step");
                }else{
                    r.SwitchRelay(cell);PuzzleFx(r.circuit==511?"snap":"remote");
                }
                rebuild=true;
            },false,-.21f);
            Plate(pane,0,0,0,.414f,.389f,.039f,"271d19",.005f);
            Plate(pane,0,0,-.029f,.339f,.332f,.027f,lit?"ffcb70":"3a4240",.003f);
            if(walk&&(here||j==0&&r.nightPath=="")){
                Pulse(Disk(pane,0,0,-.046f,.324f,.016f,"6ffc46a"),.13f,5);
            }
            if(walk&&j==8){
                Plate(pane,0,-.022f,-.066f,.205f,.295f,.021f,"81291b");
                Disk(pane,.056f,-.036f,-.093f,.052f,.016f,"6ffde68");
            }else if(walk?(here||j==0&&r.nightPath==""):lit){
                var figure=Node(pane,V(0,-.086f,-.059f));
                Pin(figure,0,0,0,.163f,.032f,Carbon);
                Pin(figure,0,.101f,0,.116f,.032f,Carbon);
                motionCues.Add(now=>figure.localPosition=V(.06f*Mathf.Sin(now+cell),-.086f,-.059f));
            }
            if(walk)continue;
            Plate(pane,0,0,-.092f,.018f,.365f,.021f,Carbon);
            Plate(pane,0,.056f,-.095f,.363f,.02f,.019f,Carbon);
        }
        Plate(t,1.521f,.343f,-.24f,.754f,.367f,.068f,Carbon);
        meter=Stamp(t,"08:00",1.521f,.343f,-.296f,.208f,Enamel);
        Keycap(t,1.52f,-.073f,.792f,r.lift<0?"시작":r.lift<480?"작동 중":"도착",()=>{
            if(r.lift<0){r.lift=0;PuzzleFx("lift");rebuild=true;}
        },r.lift>=0);
        ResetKnob(()=>{if(walk)r.nightPath="";else r.circuit=Run.InitialCircuit;},1.534f,-.684f);
        Jewels(walk?new string('1',r.nightPath.Length).PadRight(9,'0'):new string('1',CountWindows()).PadRight(9,'0'));
        int CountWindows(){int n=0;for(int bits=r.circuit;bits>0;bits>>=1)n+=bits&1;return n;}
    }
    float balanceAngle;
    void Scales(){
        Gallery(15);
        var t=caseBody;
        r.bowl=2;
        bool second=r.Has("mass/A");
        int delta=(second?70:80)-r.Weight;
        float angle=Mathf.Clamp(delta*.64f,-18,18),start=balanceAngle,at=Time.unscaledTime;
        var beam=Node(t,V(0,.73f,-.248f));
        Plate(t,0,.012f,-.191f,.106f,1.693f,.067f,Brass);
        Plate(beam,0,0,0,2.58f,.073f,.053f,Brass);
        Pin(beam,0,0,-.045f,.211f,.06f,Carbon);
        Link(beam,Vector2.zero,Vector2.up*.351f,-.094f,.039f,"ab3121");
        Disk(t,0,1.143f,-.246f,.108f,.026f,delta==0?"6ffce57":Carbon);
        motionCues.Add(now=>{
            float age=now-at;
            balanceAngle=angle+(start-angle)*Mathf.Exp(-7*age)*Mathf.Cos(11*age);
            beam.localEulerAngles=V(0,0,balanceAngle);
        });
        for(int side=-1;side<=1;side+=2){
            var pan=Node(beam,V(side*1.123f,0,0));
            motionCues.Add(now=>pan.localEulerAngles=V(0,0,-balanceAngle));
            foreach(int sign in new[]{-1,1})Link(pan,Vector2.zero,new Vector2(.49f*sign,-.929f),0,.023f,Brass);
            Plate(pan,0,-.938f,-.028f,1.04f,.076f,.064f,Brass);
            if(side<0){
                Plate(pan,0,-.701f,-.054f,.643f,.386f,.038f,"e1c595");
                foreach(int s in new[]{-1,1})Link(pan,new Vector2(.31f*s,-.516f),new Vector2(0,-.714f),-.087f,.018f,Aged);
                Pin(pan,0,-.729f,-.116f,.201f,.041f,"76271c");
                Stamp(pan,second?"Ⅱ":"Ⅰ",0,-.725f,-.144f,.142f,Enamel);
            }else for(int j=0;j<3;j++)if((r.weights&(1<<j))!=0){
                float x=(j-1)*.246f;
                Plate(pan,x,-.78f,-.057f,.211f,.241f,.071f,Aged);
                Pin(pan,x,-.64f,-.064f,.103f,.054f,Brass);
            }
        }
        for(int i=0;i<3;i++){
            int bit=1<<i;
            var cap=BrassButton((i-1)*.606f,-.948f,.461f,_=>{r.weights^=bit;PuzzleFx("weight",1.09f-.055f*bit);rebuild=true;});
            Stamp(cap,new[]{"20","30","50"}[i],0,0,-.074f,.179f,(r.weights&bit)!=0?"ffb23d":Enamel);
        }
        var wax=BrassButton(0,-.213f,.552f,_=>{
            if(!r.RecordMass()){Reject();return;}
            if(second)Submit();else PuzzleFx("snap");
            rebuild=true;
        });
        Disk(wax,0,0,-.087f,.43f,.049f,delta==0?"6ca3924":"782e23");
        Stamp(wax,second?"Ⅱ":"Ⅰ",0,0,-.121f,.234f,Enamel);
        Jewels(r.Done(10)?"11":second?"10":"00");
    }
    void Receiver(){
        Gallery(16);
        var t=caseBody;
        for(int i=0;i<3;i++){
            int band=i;
            int goal=Run.Answer[11][band]-48,current=r.digits[11][band]-48;
            float y=.319f-i*.566f;
            Plate(t,-.324f,y,-.203f,2.611f,.477f,.037f,"192225");
            float Wave(int j,int phase)=>y+.146f*Mathf.Sin(Mathf.PI*(j*(band+2)/24f+phase*.25f));
            for(int j=0;j<=48;j++){
                float x=-1.524f+j*.05f;
                if(j%2==0)Disk(t,x,Wave(j,goal),-.25f,.042f,.024f,"6f5edcd");
                if(j>0)Link(t,new Vector2(x-.05f,Wave(j-1,current)),new Vector2(x,Wave(j,current)),-.285f,.026f,current==goal?"70efbf":"ef9f45");
            }
            var sweep=Plate(t,0,y,-.305f,.012f,.39f,.014f,"78c7ab");
            motionCues.Add(now=>sweep.localPosition=V(-1.524f+Mathf.Repeat(now*.87f,2.4f),y,-.305f));
            var cap=BrassButton(1.403f,y,.491f,d=>{
                var values=r.digits[11].ToCharArray();values[band]=(char)(48+(values[band]-48+d+8)%8);
                AdvancePuzzle(new string(values),"dial");
            },true);
            float a=current*Mathf.PI/4;
            Link(cap,Vector2.zero,new Vector2(Mathf.Sin(a),Mathf.Cos(a))*.164f,-.083f,.043f,Enamel);
            Disk(cap,0,0,-.108f,.091f,.035f,current==goal?"675e5af":Brass);
        }
    }
}
