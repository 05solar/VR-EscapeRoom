using UnityEngine;
using System.Linq;
public partial class Spring {
    void Living(){
        HandmadeDresser();
        Bed(7.47f,2.5f,-90,true);Rug(4.76f,2.48f,2.54f,2.86f);
        Furn("coffee",5.06f,2.43f,1.69f,.51f,.78f,90,0,"table",Oak);
        Item("초",5.22f,.645f,2.62f,"coffee",.49f);Item("야구방망이",7.04f,.45f,4.03f);
        Furn("tvBase",.42f,2.38f,1.88f,.64f,.65f,90);
        var tv=PropAt("tv","",.42f,.64f,2.38f,90,68,Glass);
        Attach(tv,"tvBase",.62f);var t=tv.transform;
        screen=Art(t,"vintage-crt-television",Vector3.zero,V(1.49f,1.15f,.66f));
        Volume(t,V(0,.57f,0),V(1.49f,1.14f,.66f));
        Television(t);
        clockBase=Node(world,V(.155f,1.65f,3.68f),90);
        Dial(clockBase,.57f,true);B(clockBase,0,-.389f,0,.6f,.192f,.135f,Black);
        timeText=Ink(clockBase,Run.Clock(r.left),0,-.384f,.072f,.159f);
        Furn("console",3.45f,.4f,1.72f,.92f,.53f,0,0,"table");
        var alarm=PropAt("p2",Run.Names[2],3.45f,.92f,.41f,0,Run.Hp[2],Steel,2);
        Attach(alarm,"console",.88f);t=alarm.transform;
        B(t,0,.28f,0,.69f,.54f,.35f,Wood,true);Disk(t,0,.53f,0,.67f,.349f,Wood);
        Dial(Node(t,V(0,.43f,.18f)),.459f,false);
        bird=Node(t,V(0,.8f,.1f));Ball(bird,0,.04f,0,.165f,.14f,.18f,Gold);
        B(bird,0,.042f,.11f,.044f,.036f,.087f,Oak);
        Window(5.69f,1.68f,.081f,0);
        var stand=PropAt("lamp","",7.34f,0,.69f,0,62,Steel).transform;
        Art(stand,"modern-floor-lamp",Vector3.zero,V(.49f,1.78f,.49f));
        Volume(stand,V(0,.85f,0),V(.31f,1.7f,.31f));
    }
    void Dial(Transform t,float w,bool timer){
        Disk(t,0,0,0,w,.092f,Dark);Disk(t,0,0,.055f,w*.93f,.029f,Gold);Disk(t,0,0,.072f,w*.86f,.022f,Cream);
        for(int i=0;i<60;i++){
            var tick=Node(t,Vector3.zero);tick.localEulerAngles=V(0,0,i*6);
            B(tick,0,w*.371f,.087f,i%5==0?.013f:.004f,i%5==0?.039f:.012f,.004f,Black);
        }
        Transform m=Node(t,Vector3.zero),s=Node(t,Vector3.zero);
        B(m,0,w*.119f,.09f,.018f,w*.3f,.008f,Black);
        B(s,0,w*.14f,.101f,.008f,w*.43f,.006f,Red);Disk(t,0,0,.11f,.035f,.017f,Gold);
        if(timer){minute=m;second=s;SetClockHands();}else {m.localEulerAngles=V(0,0,-30);s.localEulerAngles=V(0,0,100);}
    }
    void Chest(int p,float x,float z,float rot,float floor=0){
        var a=PropAt("p"+p,Run.Names[p],x,floor,z,rot,Run.Hp[p],p==3||p==11?Steel:Wood,p);
        var t=a.transform;
        float h=p==10?.25f:p==11?.41f:p==3?1.21f:.96f,w=p==10?.49f:p==11?.86f:p==9?1.46f:1.18f,d=p==9?.28f:p==10?.41f:.58f;
        if(p==4||p==5||p==6||p==9)Volume(t,V(0,h+.47f,-d*.45f),V(w,.56f,.045f));
        if(p==10)Attach(a,"dining",.73f);if(p==11)Attach(a,"shelf",.67f);
        if(p==1||p==5||p==6||p==9||p==4||p==7){
            Volume(t,V(0,h/2,-.025f),V(w,h,d-.05f));
            Drawers(a,V(w,h,d));
            if(p==7)return;
        }else{
            B(t,0,h/2,0,w,h,d,a.mat,true);
            B(t,0,h-.03f,0,w+.035f,.064f,d+.03f,p==3?Green:Oak);
            a.panel=Node(t,V(0,h*.55f,d/2));
            B(a.panel,0,0,0,w*.92f,h*.64f,.045f,Dark);
            B(a.panel,0,0,.026f,w*.87f,h*.56f,.03f,p==3?Green:Wood);
            B(a.panel,0,-h*.14f,.072f,w*.25f,.036f,.075f,Gold);
            for(int i=-1;i<=1;i++)Disk(a.panel,i*w*.19f,h*.07f,.062f,Mathf.Min(.15f,h*.34f),.056f,Gold);
            if(p==10)Rod(t,0,h+.05f,0,.31f,.08f,Cream);return;
        }
        if(p==1)return;
        B(t,0,h+.47f,-d*.45f,w,.56f,.045f,Green);
        for(int i=-1;i<=1;i++){
            float j=i*w*.29f;
            if(p==4||p==5){Rod(t,j,h+.147f,0,p==4?.19f-i*.035f:.15f,.29f,p==4?Cream:i==0?Red:Gold);Volume(t,V(j,h+.147f,0),V(.18f,.29f,.18f));}
            else {B(t,j,h+.47f,-d*.45f+.04f,.28f,.39f,.05f,Gold);B(t,j,h+.47f,-d*.45f+.071f,.24f,.35f,.02f,i==1?Cream:i==0?Green:Red);}
        }
    }
    void Item(string s,float x,float y,float z,string support="",float fall=0){
        var a=PropAt("i"+s,s,x,y,z);Attach(a,support,fall);var t=a.transform;
        if(s=="야구방망이"){Bat(t);Volume(t,Vector3.zero,V(.19f,1.04f,.19f));}
        else {Model(t,s);Volume(t,Vector3.zero,V(.26f,.264f,.22f));}
        Highlight(t);
        foreach(var part in t.GetComponentsInChildren<Renderer>())part.gameObject.layer=PickupLayer;
    }
    void Bat(Transform t){
        Art(t,"athlete11",Vector3.zero,V(.069f,.069f,.89f)).localEulerAngles=V(-90,0,0);
    }
    // Separate drops from the parent before it disappears. The same saved
    // coordinates survive a reload, a second pickup, or a broken support.
    void Salvage(){
        void Loose(string origin,string item,float side,float forward){
            if(!r.Has("broken"+origin)||r.used.Contains(item)||r.bag.Contains(item)||r.drops.Exists(d=>d.item==item))return;
            var owner=props[origin];
            var spot=owner.home+owner.transform.forward*forward+owner.transform.right*side;
            spot.y=(owner.home.y>3?3.1f:owner.home.y<0?-2.8f:0)+.16f;
            r.drops.Add(new Run.Drop{item=item,p=spot});
        }
        Loose("bedBooks",shelfPrize[0],0,.65f);
        Loose("atticBooks",shelfPrize[1],0,.65f);
        Loose("heat","태엽축",0,.82f);
        Loose("p2",Run.Rewards[2],0,.7f);
        Loose("p3",Run.Rewards[3],-.29f,.69f);
        Loose("p3",Run.Rewards[8],.29f,.69f);
        Loose("p10",Run.Rewards[10],0,.81f);
        Loose("p11",Run.Rewards[11],0,.71f);
    }
    void Sync(bool init=false){
        if(props.ContainsKey("p1"))Salvage();
        for(int i=1;i<=10;i++){
            if(!r.Done(i)||props.ContainsKey("i"+Run.Rewards[i]))continue;
            if(!props.TryGetValue(i==8?"p3":"p"+i,out var box))continue;
            if(r.used.Contains(Run.Rewards[i])||r.bag.Contains(Run.Rewards[i]))continue;
            Vector3 point=box.home;
            Item(Run.Rewards[i],point.x,point.y,point.z);
        }
        foreach(var d in r.drops)if(!props.ContainsKey("i"+d.item))Item(d.item,d.p.x,d.p.y,d.p.z);
        UpdateMountedItems();
        foreach(var a in props.Values){
            bool smashed=r.Has("broken"+a.id);
            if(a.hp>0&&a.gameObject.activeSelf)DamageStage(a,smashed,init);
            if(a.door&&init){a.progress=r.Has(a.id)?1:0;PositionDoor(a);}
            if(a.panel&&a.p!=11){
                if(a.panel.parent==a.transform){if(r.Done(a.p))a.panel.localPosition=V(0,a.panel.localPosition.y,.53f);}
                else a.panel.gameObject.SetActive(!r.Done(a.p));
            }
            if(!string.IsNullOrEmpty(a.support))a.transform.position=a.home-Vector3.up*(r.Has("broken"+a.support)?a.fall:0);
            if(a.id.StartsWith("i")){
                var drop=r.drops.Find(d=>d.item==a.label);
                int reward=System.Array.IndexOf(Run.Rewards,a.label);
                if(drop!=null)a.transform.position=drop.p;
                else if(reward>0&&reward<=10&&r.Done(reward)){
                    var owner=props[reward==8?"p3":"p"+reward];
                    bool broken=r.Has("broken"+owner.id);
                    float front=broken?(reward==10?.23f:.732f):reward==9?.31f:reward==2||reward==10?.285f:.465f;
                    float level=broken?.14f:reward==10?.19f:reward==2?.26f:reward==3?.84f:reward==8?.41f:.716f;
                    a.transform.position=owner.transform.TransformPoint(V(0,level,front));
                    a.transform.rotation=owner.transform.rotation;
                }
                a.gameObject.SetActive(!r.bag.Contains(a.label)&&!r.used.Contains(a.label)&&(a.label!="태엽축"||r.wax>=3));
            }
        }
        foreach(var a in leaves)RefreshLeaf(a,init);
        if(props.ContainsKey("loop")){
            props["loop"].gameObject.SetActive(!r.Has("loop"));ladder.gameObject.SetActive(r.Has("loop"));
            bird.gameObject.SetActive(r.Done(2));SwitchBroadcast(r.phase=="tv");
        }
        if(handRig){club.gameObject.SetActive(r.held=="야구방망이");}
    }
}
