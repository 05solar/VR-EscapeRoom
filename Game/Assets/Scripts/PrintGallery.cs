using UnityEngine;
using System;
using System.Collections.Generic;

public partial class Spring {
    readonly Material[] plates=new Material[4];
    readonly List<Action<float>> motionCues=new List<Action<float>>();
    bool illustrated;
    int selectedPiece=-1,cardMismatch=-1;
    float mismatchAt;
    // Four 3:2 woodcuts per sheet, counted from the upper left.
    Transform Print(Transform t,int id,float x,float y,float z,float w,float h,
        float u=0,float v=0,float uw=1,float vh=1,float inner=0,float outer=2,float flutter=0){
        int n=(id-1)/4,cell=(id-1)%4;
        if(!plates[n])plates[n]=new Material(Resources.Load<Shader>("Etching")){
            mainTexture=Resources.Load<Texture2D>("Woodcut"+(n+1))
        };
        var tile=Shape(t,V(x,y,z),V(w,h,1),White,PrimitiveType.Quad,false);
        var rend=tile.GetComponent<Renderer>();rend.sharedMaterial=plates[n];
        var propsBlock=new MaterialPropertyBlock();
        propsBlock.SetVector("_Crop",new Vector4(.5f*(cell%2+.004f+.992f*u),.5f*(1-cell/2+.006f+.988f*v),.496f*uw,.494f*vh));
        propsBlock.SetVector("_Cut",new Vector4(inner,outer,flutter,outer<=.5f?outer-.008f:0));
        rend.SetPropertyBlock(propsBlock);
        return tile;
    }
    void Gallery(int id){
        illustrated=true;
        var t=caseBody;
        Plate(t,0,0,.079f,4.39f,3.28f,.23f,"44281f",.12f);
        Plate(t,0,0,-.051f,4.31f,3.18f,.052f,Brass);
        Plate(t,0,0,-.086f,4.25f,3.12f,.05f,"22211b");
        Plate(t,0,.069f,-.118f,4.07f,2.74f,.032f,Aged,.02f);
        Print(t,id,0,.069f,-.142f,4,2.66f);
        foreach(int s in new[]{-1,1}){
            foreach(int k in new[]{-1,1}){
                Pin(t,2.068f*s,1.47f*k,-.14f,.086f,.044f,Brass);
                Plate(t,2.068f*s,1.47f*k,-.168f,.058f,.012f,.008f,Carbon).localEulerAngles=V(0,0,41*k*s);
            }
        }
    }
    void Emblem(Transform t,int id,float x,float y,float z,float size){
        Pin(t,x,y,z,size,.044f,Brass);
        if(id<=2)Print(t,14,x,y,z-.025f,size*.9f,size*.9f,.013f+id*.333f,.238f,.31f,.534f,0,.5f);
        else Print(t,id==3?3:5,x,y,z-.025f,size*.9f,size*.9f,.1667f,0,.6666f,1,0,.5f);
    }
    Transform Link(Transform t,Vector2 a,Vector2 b,float z,float width,string tint){
        var d=b-a;var mid=(a+b)*.5f;
        var line=Plate(t,mid.x,mid.y,z,d.magnitude,width,.018f,tint);
        line.localEulerAngles=V(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);return line;
    }
    Transform ButtonAt(float x,float y,float w,float h,Action<int> press,bool reverse=false,float depth=-.39f){
        var pivot=Node(caseBody,V(x,y,depth));Touch(pivot,w,h,0,press,reverse);
        return pivot;
    }
    Transform BrassButton(float x,float y,float d,Action<int> press,bool reverse=false){
        var cap=ButtonAt(x,y,d,d,press,reverse);
        Pin(cap,0,0,0,d,.069f,Brass);Pin(cap,0,0,-.042f,d*.82f,.046f,Carbon);
        return cap;
    }
    void ResetKnob(Action reset,float x=1.781f,float y=-1.082f){
        var knob=BrassButton(x,y,.31f,_=>{selectedPiece=-1;reset();rebuild=true;PuzzleFx("remote",.91f);});
        for(int j=0;j<12;j++){
            float a=j*.422f;
            Pin(knob,.076f*Mathf.Sin(a),.076f*Mathf.Cos(a),-.069f,.028f,.014f,Enamel);
        }
        Link(knob,new Vector2(-.08f,0),new Vector2(-.12f,-.04f),-.084f,.023f,Enamel);
        Link(knob,new Vector2(-.08f,0),new Vector2(-.04f,-.04f),-.084f,.023f,Enamel);
    }
    void Pulse(Transform t,float strength,float speed=3){
        var rest=t.localScale;
        motionCues.Add(now=>t.localScale=rest*(1+strength*Mathf.Sin(now*speed)));
    }
    void Jewels(string bits){
        for(int i=0;i<bits.Length;i++){
            float x=(i-(bits.Length-1)*.5f)*.264f;
            Pin(caseBody,x,-1.415f,-.18f,.127f,.042f,Brass);
            Disk(caseBody,x,-1.415f,-.203f,.088f,.024f,bits[i]=='1'?"6ffbe58":Carbon);
        }
    }
    void AdvancePuzzle(string value,string fx){
        r.digits[puzzle]=value;PuzzleFx(fx);rebuild=true;
        if(value==Run.Answer[puzzle])Submit();
    }
    void PuzzleScene(int id){
        switch(id){
            case 1:Laundry();break;
            case 2:BirdClock();break;
            case 3:NightVault();break;
            case 4:Specimens();break;
            case 5:Mill();break;
            case 6:Stitch();break;
            case 7:Nails();break;
            case 8:SoundDesk();break;
            case 10:Scales();break;
            case 11:Receiver();break;
        }
    }
    void Laundry(){
        Gallery(1);
        var pattern=r.digits[1];
        const string faces="210120";
        for(int i=0;i<6;i++){
            int n=i;
            var seal=ButtonAt((i%3-1)*.957f+.017f,.306f-.446f*(i/3),.587f,.426f,_=>{
                if(cardMismatch>=0||r.digits[1][n]=='1')return;
                if(selectedPiece==n){selectedPiece=-1;PuzzleFx("threadPull",.93f);}
                else if(selectedPiece<0){selectedPiece=n;PuzzleFx("threadPull");}
                else if(faces[selectedPiece]==faces[n]){
                    var bits=r.digits[1].ToCharArray();bits[n]=bits[selectedPiece]='1';selectedPiece=-1;
                    AdvancePuzzle(new string(bits),"pickup");
                }else{cardMismatch=n;mismatchAt=Time.unscaledTime;PuzzleFx("threadPull",.87f);}
                rebuild=true;
            },false,-.23f);
            if(pattern[i]=='1'||i==selectedPiece||i==cardMismatch){
                Emblem(seal,faces[i]-48,0,0,0,.374f);
                if(pattern[i]=='1')Disk(seal,.201f,0,-.036f,.053f,.024f,"6ffcd65");
            }else{
                Pin(seal,0,0,0,.307f,.043f,"792b22");Pin(seal,0,0,-.028f,.222f,.031f,"ab4938");
                Pin(seal,0,0,-.05f,.083f,.018f,Dark);
            }
        }
        Jewels(pattern);
        if(cardMismatch>=0)motionCues.Add(now=>{
            if(now-mismatchAt<.84f)return;
            cardMismatch=selectedPiece=-1;PuzzleFx("threadPull");rebuild=true;
        });
    }
    static Vector2 Bearing(int hour,float radius){
        float angle=hour*Mathf.PI/6;
        return new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*radius;
    }
    void BirdClock(){
        Gallery(4);
        var dial=Node(caseBody,V(0,-.022f,-.21f));
        for(int j=0;j<12;j++){
            var a=Bearing(j,.48f);var b=Bearing(j,j%3==0?.394f:.426f);
            Link(dial,a,b,0,.019f,Dark);
        }
        for(int i=0;i<2;i++){
            int hand=i;
            float len=i==0?.32f:.464f;
            int value=r.digits[2][i]-48;
            var tip=Bearing(value,len);
            Link(dial,-tip*.16f,tip,-.025f-i*.027f,i==0?.061f:.032f,i==0?"862e21":Iron);
            Pin(dial,tip.x,tip.y,-.061f,.064f,.026f,i==0?Red:Carbon);
            var button=BrassButton((i*2-1)*1.249f,-.452f,.504f,d=>{
                var hands=r.digits[2].ToCharArray();
                hands[hand]=(char)(48+(hands[hand]-48+d+12)%12);
                AdvancePuzzle(new string(hands),"tick");
            },true);
            Link(button,Vector2.zero,Vector2.up*(hand==0?.108f:.176f),-.084f,hand==0?.061f:.031f,hand==0?"e26a44":Enamel);
            Pin(button,0,0,-.091f,.056f,.02f,Brass);
        }
        Pin(dial,0,0,-.105f,.082f,.055f,Brass);
        var pendulum=Node(caseBody,V(0,-.672f,-.226f));
        Plate(pendulum,0,-.198f,0,.025f,.394f,.026f,Brass);
        Pin(pendulum,0,-.392f,-.012f,.224f,.036f,Brass);
        motionCues.Add(now=>pendulum.localEulerAngles=V(0,0,21*Mathf.Sin(4*now)));
    }
    void NightVault(){
        Gallery(7);
        var safe=Node(caseBody,V(.007f,.246f,-.209f));
        string marks=r.digits[3];
        for(int n=0;n<5;n++){
            float a=(n-2)*.63f;
            var p=new Vector2(Mathf.Sin(a),Mathf.Cos(a))*.72f;
            Pin(safe,p.x,p.y,0,.328f,.058f,Carbon);
            if(n<marks.Length)Emblem(safe,marks[n]-48,p.x,p.y,-.045f,.309f);
        }
        var hub=Pin(safe,0,0,-.094f,.42f,.092f,Brass);Pulse(hub,.046f);
        for(int j=0;j<3;j++){
            int key=j;
            var cap=BrassButton((j-1)*.614f,-.777f,.548f,_=>{
                r.digits[3]+=key;PuzzleFx("dial",.86f);
                if(r.digits[3].Length==5)Submit();
                rebuild=true;
            });
            Emblem(cap,j,0,0,-.079f,.453f);
        }
        ResetKnob(()=>r.digits[3]="");
    }
}
