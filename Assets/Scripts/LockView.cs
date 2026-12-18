using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Spring {
    const int DetailLayer=27;
    const string Brass="b98749", Aged="765033", Chrome="b1bdbe", Iron="293336", Carbon="11191b", Jade="488677", Enamel="efe1be";
    Camera detailCam;
    RenderTexture detailTexture;
    Transform mechanism,shackle,caseBody,keyTurn;
    readonly Dictionary<string,Material> metalFinish=new Dictionary<string,Material>();
    class Control {
        public Transform pivot;
        public BoxCollider hit;
        public Action<int> turn;
        public int wheel;
        public Vector3 rest;
    }
    readonly List<Control> controls=new List<Control>();
    readonly Transform[] barrels=new Transform[7];
    readonly float[] angles=new float[7];
    readonly int[] notches=new int[7];
    float releasedAt=-20,rejectedAt=-20,pressedAt=-20;
    Control pressed;
    bool rebuild;
    Prop keyDoor;
    TextMesh meter;
    Transform waxModel,inserting,rewardModel;
    float fittedAt;
    string lockKey;
    bool IsDetail=>panel=="deck"||panel=="evidence"||panel=="books"||panel=="puzzle"||panel=="heat"||panel=="lift"||panel=="key";
    void DisposeDetail(){
        if(mechanism){mechanism.gameObject.SetActive(false);Destroy(mechanism.gameObject);}
        lever=spilledWax=waxSpindle=null;
        mechanism=null;shackle=caseBody=keyTurn=waxModel=inserting=rewardModel=null;meter=null;
        controls.Clear();pressed=null;Array.Clear(barrels,0,barrels.Length);
    }
    void ResetDetail(){
        DisposeDetail();rebuild=true;releasedAt=rejectedAt=-20;playbackIndex=-1;
    }
    Material Finish(string col){
        if(!metalFinish.TryGetValue(col,out var m)){
            m=new Material(Resources.Load<Shader>("Brass"));m.color=C(col);
            m.SetFloat("_Polish",col=="46494a"?.12f:col==Carbon||col==Iron?.35f:1);metalFinish[col]=m;
        }
        return m;
    }
    Transform Machined(Transform parent,Mesh mesh,Vector3 pos,string col){
        var t=Node(parent,pos);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Finish(col);return t;
    }
    Mesh PlaqueMesh(float w,float h,float d,float radius){
        string name=$"plate/{w}/{h}/{d}/{radius}";
        if(forms.TryGetValue(name,out var mesh))return mesh;
        var verts=new List<Vector3>();var tris=new List<int>();
        const int sides=36;
        float bevel=Mathf.Min(d*.31f,radius*.48f);
        for(int row=0;row<6;row++){
            float inset=row==0||row==5?bevel:row==1||row==4?bevel*.27f:0;
            float z=(row<3?-1:1)*(d*.5f-(row==2||row==3?bevel:row==1||row==4?.23f*bevel:0));
            for(int i=0;i<sides;i++){
                int c=i/9;float theta=(c+(i%9)/8f)*Mathf.PI*.5f;
                verts.Add(V((c==0||c==3?1:-1)*(w*.5f-radius)+(radius-inset)*Mathf.Cos(theta),
                    (c<2?1:-1)*(h*.5f-radius)+(radius-inset)*Mathf.Sin(theta),z));
                if(row==0)continue;
                int a=row*sides+i,b=row*sides+(i+1)%sides;
                tris.AddRange(new[]{a-sides,b-sides,b,b,a,a-sides});
            }
        }
        for(int i=0;i<2;i++){
            int start=verts.Count;
            for(int k=0;k<sides;k++)verts.Add(verts[i*5*sides+k]);
            for(int k=1;k<sides-1;k++)tris.AddRange(new[]{start,start+k+1-i,start+k+i});
        }
        mesh=new Mesh{name=name,vertices=verts.ToArray(),triangles=tris.ToArray()};
        mesh.RecalculateNormals();return forms[name]=mesh;
    }
    Transform Plate(Transform t,float x,float y,float z,float w,float h,float d,string c,float rad=.055f){
        return Machined(t,PlaqueMesh(w,h,d,Mathf.Min(rad,Mathf.Min(w,h)*.49f)),V(x,y,z),c);
    }
    Transform Pin(Transform t,float x,float y,float z,float width,float depth,string c){
        var o=Disk(t,x,y,z,width,depth,c);o.GetComponent<Renderer>().sharedMaterial=Finish(c);return o;
    }
    TextMesh Stamp(Transform t,string label,float x,float y,float z,float height,string color){
        var ink=Ink(t,label,x,y,z,height,color);ink.transform.localRotation=Quaternion.identity;
        return ink;
    }
    void Touch(Transform obj,float width,float height,float z,Action<int> action,int wheel=-1){
        var b=obj.gameObject.AddComponent<BoxCollider>();b.isTrigger=true;b.size=V(width,height,.06f);b.center=V(0,0,z);
        controls.Add(new Control{hit=b,pivot=obj,rest=obj.localPosition,turn=action,wheel=wheel});
    }
    Transform Keycap(Transform t,float x,float y,float w,string text,Action action,bool active=false,float z=-.27f){
        var button=Node(t,V(x,y,z));
        Plate(button,0,0,0,w,.314f,.094f,Carbon,.068f);
        Plate(button,0,0,-.06f,w-.035f,.279f,.076f,active?Jade:Aged,.062f);
        Stamp(button,text,0,.006f,-.105f,.192f,Enamel);Touch(button,w,.33f,-.113f,_=>action());
        return button;
    }
    Mesh Bow(){
        if(forms.TryGetValue("padlock hoop",out var mesh))return mesh;
        var v=new List<Vector3>();var tri=new List<int>();
        for(int i=-1;i<=41;i++){
            float a=Mathf.Clamp(i,0,40)*Mathf.PI/40;
            float x=.56f*Mathf.Cos(a),y=.73f+.56f*Mathf.Sin(a);
            if(i==-1)y=-.05f;if(i==41)y=.09f;
            for(int j=0;j<24;j++){
                float b=j*Mathf.PI/12,rad=.098f*Mathf.Cos(b);
                v.Add(V(x+rad*Mathf.Cos(a),y+rad*Mathf.Sin(a),.098f*Mathf.Sin(b)));
                if(i==-1)continue;
                int p=(i+1)*24+j,q=(i+1)*24+(j+1)%24;tri.AddRange(new[]{p-24,p,q,q,q-24,p-24});
            }
        }
        mesh=new Mesh{name="Hardened steel",vertices=v.ToArray(),triangles=tri.ToArray()};mesh.RecalculateNormals();
        return forms["padlock hoop"]=mesh;
    }
    // Use the same castings on the drawer and in the inspection camera.
    Transform LockCasting(Transform t,int p,float w,float y){
        string shell=p==1?Brass:p==4?"246869":p==5?"872f2a":p==6?"40526a":p==7?"a76223":"d6ba85";
        float radius=p==4?.61f:p==9?.38f:p==5?.22f:p==6?.05f:.13f;
        if(p==4){
            Pin(t,0,y+.04f,.05f,1.945f,.41f,Chrome);
            Pin(t,0,y+.04f,-.032f,1.865f,.32f,shell);
        }
        if(p==9)foreach(int side in new[]{-1,1}){
            Pin(t,.91f*side,y,.015f,1.415f,.399f,Aged);
            Pin(t,.91f*side,y,-.047f,1.284f,.301f,Brass);
        }
        if(p==5||p==6||p==7)foreach(float side in new[]{-1,1}){
            float x=(w*.5f-(p==6?.08f:.028f))*side;
            if(p==5){
                Plate(t,x,y,.01f,.324f,1.29f,.37f,Brass).localEulerAngles=V(0,0,side*14);
            }else if(p==6){
                Plate(t,x,y,0,.289f,1.71f,.56f,Iron);
                for(int j=-3;j<=3;j++)Plate(t,x,y+j*.193f,-.287f,.263f,.092f,.058f,Chrome,.02f);
            }else{
                for(int j=-4;j<=4;j++)Plate(t,x,y+j*.163f,0,.29f-.033f*Mathf.Abs(j),.139f,.42f,j%2==0?Iron:Chrome);
            }
        }
        Plate(t,0,y,0,w,1.47f,.39f,shell,radius);
        Plate(t,0,y,-.195f,w-.09f,1.365f,.048f,p==4||p==6?Chrome:Aged,radius*.84f);
        Plate(t,0,y,-.221f,w-.14f,1.315f,.039f,p==9?"392131":Iron,radius*.78f);
        var hinge=Node(t,V(.56f,.015f,0));
        var arc=Node(hinge,V(-.56f,0,0));
        if(p==6||p==7){
            float h=p==7?.79f:1.12f;
            foreach(float side in new[]{-1,1})Plate(arc,side*.56f,h*.5f,0,.194f,h,.21f,Chrome);
            Plate(arc,0,h,0,1.32f,.233f,.21f,p==7?Iron:Chrome,.089f);
            if(p==7)Plate(arc,0,h,-.107f,.89f,.112f,.043f,Brass);
        }else{
            var loop=Machined(arc,Bow(),Vector3.zero,p==5||p==9?Brass:Chrome);
            loop.localScale=V(1,p==4?.81f:p==5?1.13f:1,1);
            if(p==9)Pin(arc,0,.924f,0,.315f,.105f,Brass);
        }
        foreach(float x in new[]{-.56f,.56f}){
            var collar=Rod(t,x,.248f,0,.256f,.075f,Aged);collar.GetComponent<Renderer>().sharedMaterial=Finish(Aged);
        }
        return hinge;
    }
    void Case(Transform t,float w,float h,float y,bool hoop){
        if(hoop){
            shackle=LockCasting(t,puzzle,w,y);
            Touch(shackle.GetChild(0),1.39f,1.06f,0,_=>Submit());
            controls[controls.Count-1].hit.center=V(0,.84f,0);
        }else{
            Plate(t,0,y,0,w,h,.39f,Brass,.15f);
            Plate(t,0,y,-.195f,w-.09f,h-.105f,.048f,Aged,.116f);
            Plate(t,0,y,-.221f,w-.14f,h-.155f,.039f,Iron,.09f);
        }
        foreach(int s in new[]{-1,1})foreach(int k in new[]{-1,1}){
            float u=s*(w*.5f-.164f),v=y+k*(h*.5f-.155f);
            Pin(t,u,v,-.25f,.076f,.022f,Brass);
            Plate(t,u,v,-.264f,.048f,.01f,.006f,Carbon).localEulerAngles=V(0,0,33*s*k);
        }
    }
    string Legend(int p,int v){
        if(p==5)return new[]{"□","△","○"}[v];
        return Run.Symbols[p]==null?v.ToString():Run.Symbols[p][v];
    }
    void Wheel(int index,float x,float y,float width){
        int p=puzzle,total=Run.Symbols[p]==null?10:9;
        var frame=Node(caseBody,V(x,y,-.254f));
        Plate(frame,0,0,0,width+.018f,.79f,.067f,Carbon);
        var axis=barrels[index]=Node(frame,V(0,0,.003f));
        int value=r.digits[p][index]-48;
        notches[index]=value;angles[index]=-360f*value/total;
        for(int n=0;n<total;n++){
            var tile=Node(axis,Vector3.zero);
            tile.localEulerAngles=V(360f*n/total,0,0);
            float h=.755f*Mathf.Tan(Mathf.PI/total);
            Plate(tile,0,0,-.365f,width-.018f,h-.006f,.027f,"46494a",.012f);
            Stamp(tile,Legend(p,n%(total==10?10:3)),0,-.012f,-.383f,total==10?.212f:width<.5f?.126f:.154f,Enamel);
        }
        foreach(float side in new[]{-1,1}){
            Plate(frame,0,side*.323f,-.316f,width+.01f,.125f,.078f,Aged,.02f);
            for(int m=-2;m<=2;m++)Plate(frame,m*width*.156f,.323f*side,-.36f,.017f,.086f,.014f,Brass);
        }
        Touch(frame,width,.77f,-.405f,k=>DialInput(index,k),index);
    }
    void Dials(){
        int p=puzzle;bool pad=p!=2&&p!=11&&p!=3;
        int count=r.digits[p].Length;
        float gap=count==7?.451f:count==5?.489f:count==4?.516f:Run.Symbols[p]==null?.528f:.69f;
        float mid=pad?-.491f:0;
        float width=gap*count+(pad?.55f:.89f);
        if(p==2)ClockHousing(caseBody);
        else if(p==3)SafeHousing(caseBody);
        else Case(caseBody,width,pad?1.47f:1.99f,mid,pad);
        for(int i=0;i<count;i++){
            float x=(i-(count-1)*.5f)*gap;
            if(p==2)x+=i<2?-.105f:.105f;
            if(p==11)x+=i<3?-.159f:.124f;
            Wheel(i,x,mid+.1f,gap-.056f);
        }
        if(p==2)Stamp(caseBody,":",0,.11f,-.44f,.27f,Brass);
        if(p==11){Stamp(caseBody,"FM  ·  MHz",-.99f,.68f,-.27f,.2f,Enamel);Stamp(caseBody,"24 H",.82f,.68f,-.27f,.2f,Enamel);}
        Keycap(caseBody,0,mid-.47f,1.07f,p==2?"종":p==11?"▶":p==9?"꽂기":"열기",Submit);
    }
    static int LinkDirection(int p)=>p==5||p==9?1:p==6||p==7?-1:0;
    void DialInput(int i,int delta){
        int p=puzzle;if(r.Done(p))return;
        var digits=r.digits[p].ToCharArray();int count=Run.Symbols[p]==null?10:3;
        void Turn(int index,int by){
            notches[index]+=by;
            digits[index]=(char)('0'+(digits[index]-'0'+count+by)%count);
        }
        Turn(i,delta);
        if(i+1<digits.Length&&LinkDirection(p)!=0)Turn(i+1,delta*LinkDirection(p));
        r.digits[p]=new string(digits);Fx("dial");
        if(r.digits[p]==Run.Answer[p])Submit();
    }
    void Submit(){
        if(r.Done(puzzle))return;
        if(r.Solve(puzzle)){
            ClickOpen();
            if(puzzle==3&&r.bag.Contains(Run.Rewards[3]))NotifyPickup(Run.Rewards[3]);
            if(puzzle==8)playbackIndex=-1;
            if(puzzle==11){PlayRadioMemo();NotifyPickup(Run.Rewards[11]);}
            Sync();
        }else{
            Reject();
            if(puzzle==8)r.digits[8]="";
        }
    }
    void ClickOpen(){releasedAt=Time.unscaledTime;Fx("snap");StartCoroutine(LatchSound());}
    System.Collections.IEnumerator LatchSound(){
        yield return new WaitForSecondsRealtime(.123f);Fx("clack");
    }
    void Reject(){rejectedAt=Time.unscaledTime;Fx("reject");}
}
