using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Prop:MonoBehaviour {
    public string id,label,mat;
    public int hp,p;
    public Transform door,panel,crack;
    public Vector3 offset,home;
    public string support;
    public float fall;
    public float progress;
}
public partial class Spring {
    const string Wood="1744934",Oak="1a36d42",Dark="1433029",Black="242526",Gold="8daa45f",Cream="e9dbc1",Steel="8677370",Green="355650",White="f2efe3",Glass="889a7ac",Lamp="6ffd697",Red="9e4234";
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static Color C(string color){ColorUtility.TryParseHtmlString("#"+color.Substring(color.Length-6),out Color c);return c;}
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    readonly Dictionary<string,Prop> props=new Dictionary<string,Prop>();
    Transform world,minute,second,screenFace,weight,ladder,bird,heroBody,handRig,offHand,club,body,screen,clockBase;
    Transform[] robes=new Transform[3];
    TextMesh timeText;
    int serial;
    Material Mat(string s){
        if(mats.TryGetValue(s,out var m))return m;
        m=new Material(Resources.Load<Shader>("House"));m.color=C(s);
        m.SetFloat("_Kind",s.Length==7?s[0]-48:0);m.enableInstancing=true;
        FinishMaterial(m,s);return mats[s]=m;
    }
    Transform Node(Transform parent,Vector3 pos,float angle=0){
        Transform t=new GameObject("·").transform;t.SetParent(parent,false);t.localPosition=pos;t.localEulerAngles=V(0,angle,0);return t;
    }
    Transform Shape(Transform t,Vector3 pos,Vector3 scale,string col,PrimitiveType shape,bool solid){
        var g=GameObject.CreatePrimitive(shape);
        var a=g.transform;a.SetParent(t,false);a.localPosition=pos;
        if(shape==PrimitiveType.Cylinder)scale.y/=2;
        a.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=Mat(col);
        if(!solid)g.GetComponent<Collider>().enabled=false;
        return a;
    }
    Transform B(Transform t,float x,float y,float z,float w,float h,float d,string c,bool solid=false)=>Shape(t,V(x,y,z),V(w,h,d),c,PrimitiveType.Cube,solid);
    Transform Ball(Transform t,float x,float y,float z,float w,float h,float d,string c)=>Shape(t,V(x,y,z),V(w,h,d),c,PrimitiveType.Sphere,false);
    Transform Rod(Transform t,float x,float y,float z,float w,float h,string c)=>Shape(t,V(x,y,z),V(w,h,w),c,PrimitiveType.Cylinder,false);
    Transform Disk(Transform t,float x,float y,float z,float w,float d,string c){
        var a=Rod(t,x,y,z,w,d,c);a.localEulerAngles=V(90,0,0);return a;
    }
    void Volume(Transform t,Vector3 pos,Vector3 size){
        var col=t.gameObject.AddComponent<BoxCollider>();col.center=pos;col.size=size;
    }
    TextMesh Ink(Transform t,string s,float x,float y,float z,float size,string color="fff0bd"){
        Transform a=Node(t,V(x,y,z),180);
        var tm=a.gameObject.AddComponent<TextMesh>();
        tm.font=font;tm.fontSize=64;tm.characterSize=size/64*10;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;
        tm.color=C(color);tm.text=s;
        tm.GetComponent<Renderer>().sharedMaterial=letter;
        return tm;
    }
    Prop PropAt(string id,string label,float x,float y,float z,float rot=0,int hp=0,string mat=Wood,int p=0){
        var t=Node(world,V(x,y,z),rot);t.name=id;
        var a=t.gameObject.AddComponent<Prop>();a.home=t.position;a.id=id;a.label=label;a.hp=hp;a.mat=mat;a.p=p;props.Add(id,a);
        return a;
    }
    void Attach(Prop a,string support,float fall){a.support=support;a.fall=fall;}
    void Floor(float x,float z,float w,float d,float y,string c,float h=2.65f){
        B(world,x,y-.055f,z,w,.11f,d,c,true);
        B(world,x,y+h+.04f,z,w,.08f,d,"818280",true);
    }
    void Wall(float x,float z,float len,bool side=false,float y=0,string c="3829080",float h=2.86f){
        if(y<0)h=2.67f;
        if(vr)mirrorWalls.Add(new Bounds(V(x,y+h*.5f,z),side?V(.11f,h,len):V(len,h,.11f)));
        var t=Node(world,V(x,y,z),side?90:0);
        if(world.name=="home"){
            B(t,0,h/2,0,len,h,.11f,c=="3829080"?"ede6da":c,true);
            B(t,0,.05f,0,len,.1f,.132f,"e3e1d8");
            B(t,0,h-.065f,0,len,.13f,.14f,"f3eee7");
            return;
        }
        B(t,0,h/2,0,len,h,.11f,c,true);
        B(t,0,.075f,0,len,.15f,.155f,Dark);
        B(t,0,h-.08f,0,len,.13f,.16f,Wood);
        B(t,0,.83f,0,len,.038f,.133f,Wood);
    }
    void PositionDoor(Prop a){
        float amount=Mathf.SmoothStep(0,1,a.progress);
        if(a.id=="front"||a.id=="leave"){
            Vector3 pivot=V((a.offset.x-.04f)*.5f,0,0);
            var turn=Quaternion.Euler(0,-94*amount,0);
            a.door.localRotation=turn;
            a.door.localPosition=pivot-turn*pivot;
        }else a.door.localPosition=a.offset*amount;
    }
    void Door(string id,string name,float x,float z,float w,float rot=0,float y=0,bool fixedDoor=false){
        var a=Node(world,V(x,y,z),rot);
        foreach(int k in new[]{-1,1})B(a,k*(w/2+.036f),1.09f,0,.072f,2.18f,.19f,Dark);
        B(a,0,2.2f,0,w+.2f,.11f,.2f,Wood);
        B(a,0,y<0?2.46f:2.55f,0,w,y<0?.46f:.63f,.11f,world.name=="home"?"ede6da":"3829080",true);
        if(id=="")return;
        var b=PropAt(id,name,x,y,z,rot,fixedDoor?0:95,fixedDoor?Steel:Wood);
        var t=b.door=Node(b.transform,Vector3.zero);
        b.offset=V(w+.04f,0,0);
        if(id=="leave"||id=="front"){
            string veneer=id=="leave"?Oak:Wood;
            B(t,0,1.08f,0,w,2.16f,.078f,veneer,true);
            foreach(float k in new[]{-1f,1f}){
                for(int j=0;j<3;j++){
                    float cy=j==2?1.63f:.37f+j*.58f, height=j==2?.80f:.47f;
                    B(t,0,cy,k*.042f,w-.215f,height,.019f,Dark);
                    B(t,0,cy,k*.054f,w-.237f,height-.024f,.018f,Oak);
                    B(t,0,cy,k*.065f,w-.284f,height-.07f,.014f,veneer);
                }
                B(t,-w*.39f,1.025f,k*.083f,.088f,.263f,.027f,Gold);
                Disk(t,-w*.39f,1.09f,k*.115f,.069f,.056f,Gold);
                B(t,-w*.334f,1.09f,k*.151f,.174f,.03f,.038f,Gold);
                Disk(t,-w*.39f,.96f,k*.099f,.031f,.02f,Black);
                Disk(t,0,1.63f,k*.08f,.038f,.025f,Gold);
                Disk(t,0,1.63f,k*.097f,.022f,.016f,Black);
            }
            return;
        }
        string color=fixedDoor?"354346":Wood;
        B(t,0,1.08f,0,w,2.16f,.077f,color,true);
        foreach(int k in new[]{-1,1}){
            for(int i=0;i<2;i++){
                B(t,0,.54f+1.05f*i,k*.042f,w-.19f,.86f,.016f,Dark);
                B(t,0,.54f+1.05f*i,k*.052f,w-.245f,.81f,.02f,fixedDoor?Green:Oak);
            }
            Disk(t,-w*.34f,1,k*.07f,.106f,.085f,Gold);
            B(t,-w*.29f,1,k*.13f,.164f,.036f,.04f,Gold);

        }
    }
    void Light(float x,float z,float y=2.65f){
        Art(world,"pendant-ceiling-light",V(x,y-.46f,z),V(.38f,.46f,.38f));
        Ball(world,x,y-.442f,z,.139f,.085f,.139f,Lamp);
    }
    void Window(float x,float y,float z,float rot,float w=1.55f){
        var t=Node(world,V(x,y,z),rot);
        B(t,0,0,0,w,1.26f,.1f,Dark);
        B(t,0,0,.055f,w,1.26f,.03f,"0e1010");
        for(int i=0;i<7;i++){
            var plank=Node(t,V(0,.562f-i*.187f,.096f+.009f*(i%2)));
            plank.localEulerAngles=V(0,0,Mathf.Sin(13*i+x)*1.35f);
            B(plank,0,0,0,w+.129f+.037f*Mathf.Sin(i*8),.196f,.047f,i%3==0?Dark:i%3==1?Oak:Wood);
            foreach(int side in new[]{-1,1}){
                Disk(plank,side*(w*.5f-.028f),side*.046f,.025f,.022f,.008f,Steel);
                Disk(plank,side*(w*.5f-.045f),-side*.04f,.025f,.019f,.008f,Steel);
            }
        }
        B(t,0,0,.155f,w*1.21f,.128f,.046f,Wood).localEulerAngles=V(0,0,32);
    }
    void Rug(float x,float z,float w,float d,float y=0){
        for(int i=0;i<5;i++)B(world,x,y+.006f+.001f*i,z,w-.061f*i,.01f,d-.061f*i,i%2==0?"5834335":"5c0976a");
        for(int i=-2;i<=2;i++)B(world,x+i*w*.15f,y+.013f,z,.23f,.01f,.23f,"5c0976a").localEulerAngles=V(0,45,0);
    }
    Prop Furn(string id,float x,float z,float w,float h,float d,float yaw=0,float floor=0,string kind="cab",string c=Wood,int hp=110){
        // Keep the original save IDs for furniture that previously used generic meshes.
        bool useSerial=id==null||id=="entry"||id=="vanity"||id=="reading"||id=="wardrobe"||id=="utilityShelf"||id=="kitchenWest";
        var a=PropAt(useSerial?"f"+serial++:id,"",x,floor,z,yaw,hp,c);
        var t=a.transform;
        Volume(t,V(0,h/2,0),V(w,h,d));Shade(t,w,d);
        if(DressFurniture(a,id,kind,w,h,d))return a;
        foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1})
            B(t,j*(w*.5f-.067f),h*.47f,k*(d*.5f-.068f),.083f,h*.94f,.083f,c);
        B(t,0,h-.04f,0,w,.08f,d,c);
        if(kind=="cab"||kind=="shelf"){
            B(t,0,h*.5f,-d/2+.035f,w,h-.1f,.067f,Dark);
            B(t,0,.12f,0,w,.08f,d,c);
            int rows=Mathf.Max(1,(int)(h/.35f));
            for(int i=0;i<rows;i++){
                float dh=(h-.2f)/rows,yy=.15f+dh*(i+.5f);
                if(kind=="cab"){
                    B(t,0,yy,0,w-.03f,dh-.018f,d,c);
                    B(t,0,yy,d/2+.024f,.16f,.035f,.05f,Gold);
                }else{
                    B(t,0,yy-dh/2,0,w,.042f,d,c);
                    for(int j=0;j<w*8;j++)B(t,-w/2+.14f+.088f*j,yy-dh*.13f,0,.078f,dh*.7f,d*.68f,new[]{Green,Red,Oak,Cream,Dark}[(j+i*2)%5]);
                }
            }
        }
        if(kind=="chair")B(t,0,h+.22f,-d*.43f,w,.48f,.05f,c,true);
        return a;
    }
    void Bed(float x,float z,float yaw,bool sofa=false){
        var a=Furn(null,x,z,sofa?2.5f:1.6f,.32f,sofa?.91f:2.08f,yaw,0,"bed",Dark,140);a.mat="cloth";
        var t=a.transform;
        Art(t,sofa?"chesterfield-sofa":"double-bed-with-headboard",Vector3.zero,sofa?V(2.46f,1.01f,.89f):V(1.59f,1.03f,2.07f));
        Volume(t,V(0,.49f,0),sofa?V(2.46f,.79f,.89f):V(1.59f,.56f,2.07f));
    }

}
