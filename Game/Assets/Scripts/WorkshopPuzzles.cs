using UnityEngine;

public partial class Spring {
    // Decant until either the selected vessel empties or the destination fills.
    static readonly int[] jarCapacity={8,5,3};
    static readonly float[] jarX={-1.16f,-.016f,1.145f};
    int pouredFrom=-1,pouredTo;
    float pourAt=-10;
    string beforePour;
    void Pour(int to){
        var levels=r.digits[4].ToCharArray();
        int from=selectedPiece;
        if(from<0||from==to){
            if(levels[to]=='0'){Reject();return;}
            selectedPiece=from==to?-1:to;PuzzleFx("glassTap",.94f);rebuild=true;return;
        }
        int amount=Mathf.Min(levels[from]-48,jarCapacity[to]-(levels[to]-48));
        if(amount==0){Reject();return;}
        pouredFrom=from;pouredTo=to;pourAt=Time.unscaledTime;beforePour=r.digits[4];
        levels[from]=(char)(levels[from]-amount);levels[to]=(char)(levels[to]+amount);
        selectedPiece=-1;AdvancePuzzle(new string(levels),"waterPour");
    }
    void Specimens(){
        Gallery(8);
        var levels=r.digits[4];
        for(int j=0;j<3;j++){
            int i=j;float x=jarX[i];
            float width=i==1?.656f:.593f;
            ButtonAt(x,.06f,.93f,1.96f,_=>Pour(i));
            var fluid=Node(caseBody,V(x,-.544f,-.201f));
            Plate(fluid,0,.5f,0,width,1,.048f,"235658");
            Plate(fluid,0,.972f,-.033f,width,.045f,.026f,"83c6ae");
            for(int m=1;m<=jarCapacity[i];m++){
                float h=-.544f+.139f*m;
                Plate(caseBody,x-width*.5f+.046f,h,-.256f,.108f,.021f,.012f,Enamel);
                if(m==4){
                    Plate(caseBody,x,h,-.269f,width+.166f,.031f,.018f,"922d1f");
                    Pin(caseBody,x+width*.5f+.084f,h,-.28f,.078f,.033f,Red);
                }
            }
            float y=new[]{1.045f,.978f,1.021f}[i];
            if(i==selectedPiece)Pulse(Disk(caseBody,x,y,-.246f,.148f,.049f,"6ffe29b"),.24f,5);
            motionCues.Add(now=>{
                float fill=levels[i]-48;
                if(pouredFrom>=0)fill=Mathf.Lerp(beforePour[i]-48,fill,Ease(0,.39f,now-pourAt));
                fluid.localScale=V(1,Mathf.Max(.001f,fill*.139f),1);
            });
        }
        if(pouredFrom>=0){
            var drop=Ball(caseBody,0,0,-.359f,.095f,.129f,.088f,Jade);
            motionCues.Add(now=>{
                float t=Mathf.Clamp01((now-pourAt)/.4f);
                drop.gameObject.SetActive(t<1);
                drop.localPosition=V(Mathf.Lerp(jarX[pouredFrom],jarX[pouredTo],t),.58f+2.8f*t*(1-t),-.349f);
            });
        }
        ResetKnob(()=>{pouredFrom=-1;r.digits[4]="800";});
    }

    void Mill(){
        Gallery(9);
        // Nested, counter-driven wooden rings. The brass seam crosses all three.
        Vector2 center=new Vector2(.01f,.264f);
        for(int i=0;i<3;i++){
            int k=i;float radius=1.136f-.329f*i;
            var wheel=Node(caseBody,V(center.x,center.y,-.186f-i*.035f));
            Print(wheel,9,0,0,0,radius*2,radius*2,.502f-radius/4,.573f-radius/2.66f,radius*.5f,2*radius/2.66f,0,.5f);
            Plate(wheel,0,radius-.158f,-.014f,.053f,.294f,.01f,"ebc784");
            Pin(wheel,0,radius-.158f,-.024f,.096f,.018f,"8b3021");
            wheel.localEulerAngles=V(0,0,-45*(r.digits[5][i]-48));
            var control=BrassButton(-.66f+i*.66f,-1.108f,.424f,dir=>{
                var value=r.digits[5].ToCharArray();
                value[k]=(char)(48+(value[k]-48+dir+8)%8);
                if(k<2)value[k+1]=(char)(48+(value[k+1]-48-dir+8)%8);
                AdvancePuzzle(new string(value),"woodSlide");
            },true);
            Pin(control,0,0,-.079f,.294f-i*.088f,.025f,Brass);
        }
        Pin(caseBody,.01f,1.443f,-.188f,.082f,.019f,Red);
        ResetKnob(()=>r.digits[5]="123");
    }

    // A house drawn in a single continuous stitch. Any Euler trail is accepted.
    static readonly Vector2[] seams={new(-.49f,-.851f),new(.49f,-.851f),new(-.49f,.197f),new(.49f,.197f),new(0,.933f)};
    static readonly string[] stitches={"01","02","03","12","13","23","24","34"};
    void ThreadTo(int i){
        string path=r.threadPath;
        if(path.Length==0){r.threadPath=i.ToString();PuzzleFx("pickup",1.1f);rebuild=true;return;}
        int last=path[path.Length-1]-48;
        if(last==i){
            if(path.Length>1){
                int prev=path[path.Length-2]-48;
                int undo=System.Array.IndexOf(stitches,Mathf.Min(prev,last).ToString()+Mathf.Max(prev,last));
                var edges=r.digits[6].ToCharArray();edges[undo]='0';r.digits[6]=new string(edges);
            }
            r.threadPath=path.Substring(0,path.Length-1);rebuild=true;PuzzleFx("threadPull",.9f);return;
        }
        int edge=System.Array.IndexOf(stitches,Mathf.Min(last,i).ToString()+Mathf.Max(last,i));
        if(edge<0||r.digits[6][edge]=='1'){Reject();return;}
        var marks=r.digits[6].ToCharArray();marks[edge]='1';r.threadPath+=i;
        AdvancePuzzle(new string(marks),"threadPull");
    }
    void Stitch(){
        Gallery(10);
        for(int j=0;j<stitches.Length;j++){
            var a=seams[stitches[j][0]-48];var b=seams[stitches[j][1]-48];
            if(r.digits[6][j]=='1')Link(caseBody,a,b,-.22f-j*.004f,.039f,"a32c1d");
            else for(int s=0;s<11;s++)Link(caseBody,Vector2.Lerp(a,b,s/11f),Vector2.Lerp(a,b,(s+.52f)/11),-.207f,.017f,"503722");
        }
        for(int j=0;j<seams.Length;j++){
            int i=j;var p=seams[i];var pin=BrassButton(p.x,p.y,.222f,_=>ThreadTo(i));
            if(r.threadPath.EndsWith(i.ToString())){
                Pulse(Disk(pin,0,0,-.069f,.127f,.027f,"6ff9646"),.12f,6);
                Link(pin,new Vector2(.008f,.01f),new Vector2(.21f,.34f),-.08f,.026f,Chrome);
            }
        }
        ResetKnob(()=>{r.digits[6]="00000000";r.threadPath="";});
    }

    static readonly Vector2Int[] nailSites={
        new(0,2),new(-1,1),new(0,1),new(1,1),new(-2,0),new(-1,0),new(0,0),
        new(1,0),new(2,0),new(-1,-1),new(0,-1),new(1,-1),new(0,-2)};
    int Jumped(int from,int to){
        if(from<0||r.digits[7][to]!='0')return -1;
        var distance=nailSites[to]-nailSites[from];
        if(distance.sqrMagnitude!=4)return -1;
        int mid=System.Array.IndexOf(nailSites,nailSites[from]+distance/2);
        return mid>=0&&r.digits[7][mid]=='1'?mid:-1;
    }
    void Hammer(int target){
        var state=r.digits[7].ToCharArray();
        if(state[target]=='1'){
            selectedPiece=target==selectedPiece?-1:target;PuzzleFx("weight",1.1f);rebuild=true;return;
        }
        int jumped=Jumped(selectedPiece,target);
        if(jumped<0){Reject();return;}
        r.nailHistory+=r.digits[7];
        state[selectedPiece]=state[jumped]='0';state[target]='1';selectedPiece=-1;
        AdvancePuzzle(new string(state),"clack");
    }
    void Nails(){
        Gallery(11);
        for(int j=0;j<nailSites.Length;j++){
            int i=j;var p=(Vector2)nailSites[i]*.529f;
            var nail=ButtonAt(p.x,p.y,.47f,.47f,_=>Hammer(i));
            bool here=r.digits[7][i]=='1';
            Pin(nail,0,0,0,.339f,.038f,i==6?"ba4931":Iron);
            Pin(nail,0,0,-.033f,.248f,.048f,Carbon);
            if(here){
                float z=selectedPiece==i?-.19f:-.083f;
                Pin(nail,0,0,z*.5f,.128f,-z,Chrome);
                Pin(nail,0,0,z,.242f,.065f,Brass);
                Plate(nail,0,0,z-.038f,.143f,.023f,.012f,Dark).localEulerAngles=V(0,0,i*41);
            }else if(Jumped(selectedPiece,i)>=0)Pulse(Disk(nail,0,0,-.064f,.103f,.011f,"6ffd172"),.28f,5);
        }
        if(r.nailHistory.Length>=13)Keycap(caseBody,-1.581f,-1.074f,.723f,"취소",()=>{
            int index=r.nailHistory.Length-13;r.digits[7]=r.nailHistory.Substring(index);
            r.nailHistory=r.nailHistory.Substring(0,index);selectedPiece=-1;rebuild=true;PuzzleFx("weight",1.1f);
        });
        ResetKnob(()=>{r.nailHistory="";r.digits[7]=Run.NailStart;});
    }
}
