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
        float h=p==3?1.21f:.96f,w=p==9?1.46f:1.18f,d=p==9?.28f:.58f;
        if(p==10){Attach(a,"dining",.779f);TableScale(t);return;}
        if(p==11){Attach(a,"shelf",.719f);RadioCase(t);return;}
        if(p==1||p==5||p==6||p==9||p==4||p==7){
            Volume(t,V(0,h/2,-.025f),V(w,h,d-.05f));
            Drawers(a,V(w,h,d));
            if(p==9){
                Volume(t,V(0,h+.406f,-.112f),V(w,.751f,.058f));
                B(t,0,h+.406f,-.112f,w,.751f,.058f,Dark);
                B(t,.187f,h+.406f,-.076f,1.05f,.716f,.031f,Gold);
                FramedLake(t,V(.187f,h+.406f,-.054f),.985f);
            }else DressPuzzleTop(Node(t,V(0,h,0)),p);
            return;
        }
        B(t,0,h/2,0,w,h,d,a.mat,true);
        B(t,0,h-.03f,0,w+.035f,.064f,d+.03f,Green);
        a.panel=Node(t,V(0,h*.55f,d/2));
        B(a.panel,0,0,0,w*.92f,h*.64f,.045f,Dark);
        B(a.panel,0,0,.026f,w*.87f,h*.56f,.03f,Green);
        B(a.panel,0,-h*.14f,.072f,w*.25f,.036f,.075f,Gold);
        for(int i=-1;i<=1;i++)Disk(a.panel,i*w*.19f,h*.07f,.062f,Mathf.Min(.15f,h*.34f),.056f,Gold);
    }
    void TableScale(Transform t){
        // Leave clearance for the reward that slides out in front of the base.
        B(t,0,.064f,0,.43f,.128f,.32f,Dark);
        B(t,0,.118f,0,.447f,.021f,.333f,Gold);
        B(t,0,.061f,.166f,.37f,.078f,.015f,Oak);
        Disk(t,0,.06f,.183f,.051f,.023f,Gold);
        Rod(t,0,.323f,0,.042f,.394f,Gold);
        Rod(t,0,.152f,0,.109f,.045f,Gold);
        Ball(t,0,.533f,0,.055f,.054f,.055f,Gold);
        B(t,0,.471f,0,.464f,.021f,.027f,Gold);
        Disk(t,0,.471f,.024f,.063f,.028f,Gold);
        Disk(t,0,.471f,.042f,.034f,.01f,Red);
        foreach(int s in new[]{-1,1}){
            var pan=Node(t,V(.213f*s,.47f,0));
            foreach(int angle in new[]{0,120,240}){
                var stringRoot=Node(pan,Vector3.zero,angle);
                Rod(stringRoot,.055f,-.119f,0,.006f,.265f,Gold).localEulerAngles=V(0,0,25);
            }
            Rod(pan,0,-.246f,0,.239f,.021f,Gold);
            Rod(pan,0,-.234f,0,.219f,.008f,"9b683c");
        }
        Volume(t,V(0,.279f,0),V(.648f,.558f,.332f));
    }
    void RadioCase(Transform t){
        B(t,0,.216f,0,.825f,.398f,.336f,Wood);
        foreach(float side in new[]{-1,1}){
            B(t,side*.335f,.021f,0,.093f,.042f,.302f,Black);
            B(t,side*.403f,.219f,.168f,.014f,.376f,.02f,Gold);
        }
        B(t,0,.216f,.172f,.777f,.339f,.019f,Dark);
        B(t,.188f,.217f,.185f,.336f,.281f,.016f,"352f29");
        for(int i=0;i<11;i++)B(t,.188f,.094f+i*.025f,.201f,.348f,.012f,.014f,Oak);
        B(t,-.18f,.292f,.19f,.331f,.112f,.019f,Gold);
        B(t,-.18f,.292f,.201f,.315f,.093f,.009f,"690693a");
        for(int i=-8;i<=8;i++)B(t,-.18f+i*.017f,.305f,.208f,.003f,i%4==0?.058f:.032f,.004f,Black);
        B(t,-.124f,.292f,.212f,.007f,.087f,.005f,Red);
        for(int j=0;j<3;j++){
            float x=-.18f+(j-1)*.112f;
            Disk(t,x,.143f,.211f,.091f,.039f,Gold);
            Disk(t,x,.143f,.235f,.073f,.02f,Black);
            B(t,x,.165f,.249f,.007f,.023f,.005f,Cream);
        }
        foreach(int s in new[]{-1,1})B(t,0,.417f,s*.055f,.353f,.006f,.017f,Black);
        Volume(t,V(0,.213f,.024f),V(.834f,.421f,.409f));
    }
    // These props belong to the drawer. Their colliders use the same puzzle id and
    // the fragments disappear with the cabinet if the player takes the bat route.
    void DressPuzzleTop(Transform t,int id){
        if(id==1){
            // A folded linen stack and a small wooden box of wax seals.
            for(int i=0;i<3;i++){
                var cloth=Node(t,V(.207f,.034f+i*.064f,-.035f),6-4*i);
                B(cloth,0,0,0,.445f,.067f,.302f,i==1?"5738784":"5e3d6ba");
                B(cloth,0,.009f,.153f,.43f,.006f,.005f,"5a89771");
                B(cloth,-.105f,0,.152f,.036f,.068f,.01f,"5813432");
                B(cloth,-.105f,.035f,0,.036f,.005f,.31f,"5813432");
            }
            Volume(t,V(.207f,.102f,-.035f),V(.46f,.205f,.315f));
            var box=Node(t,V(-.275f,0,.042f),-8);
            B(box,0,.069f,0,.338f,.138f,.226f,Dark,true);
            B(box,0,.146f,0,.35f,.024f,.24f,Oak);
            B(box,0,.113f,.119f,.056f,.063f,.014f,Gold);
            Rod(box,0,.164f,0,.087f,.013f,"86291d");
            return;
        }
        if(id==4){
            // A decanter set on a single tray. The two bands mark equal levels.
            B(t,0,.019f,0,.98f,.038f,.385f,Dark);
            foreach(int side in new[]{-1,1})B(t,side*.474f,.047f,0,.019f,.056f,.38f,Gold);
            for(int i=0;i<3;i++){
                float x=(1-i)*.302f,h=.34f-i*.066f,w=.214f-i*.019f;
                var jar=Node(t,V(x,.038f,0));
                string tint=i==0?"8336865":i==1?"89e9476":"85d8077";
                Rod(jar,0,h/2,0,w,h,tint);
                Rod(jar,0,.016f,0,w+.009f,.027f,Glass);
                Ball(jar,0,h,0,w,.083f,w,tint);
                Rod(jar,0,h+.044f,0,w*.55f,.063f,tint);
                Rod(jar,0,h+.074f,0,w*.65f,.016f,Gold);
                Rod(jar,0,h+.097f,0,w*.475f,.035f,Oak);
                if(i<2)Rod(jar,0,.174f,0,w+.006f,.012f,"9c3426");
                Volume(jar,V(0,h*.5f+.056f,0),V(w,h+.112f,w));
            }
            return;
        }
        if(id==5){
            var stand=Node(t,V(.15f,0,-.043f),-6);
            B(stand,0,.035f,0,.545f,.07f,.284f,Dark);
            B(stand,0,.186f,-.066f,.112f,.31f,.072f,Oak);
            var wheel=Node(stand,V(0,.324f,.036f));
            for(int i=0;i<12;i++){
                var bar=Node(wheel,Vector3.zero);bar.localEulerAngles=V(0,0,30*i);
                B(bar,0,.117f,0,.018f,.234f,.041f,Oak);
                B(bar,0,.223f,0,.123f,.027f,.113f,Wood);
                Disk(bar,0,.224f,.061f,.013f,.011f,Gold);
            }
            Disk(wheel,0,0,0,.11f,.151f,Steel);
            Disk(wheel,0,0,.086f,.061f,.04f,Gold);
            Volume(stand,V(0,.293f,0),V(.551f,.586f,.255f));
            Art(t,"small_oil_can_01",V(-.305f,0,.032f),V(.199f,.24f,.11f),-22);
            Volume(t,V(-.305f,.116f,.032f),V(.183f,.232f,.112f));
            return;
        }
        if(id==6){
            var sewing=Node(t,V(.136f,0,0),-5);
            B(sewing,0,.092f,0,.687f,.184f,.349f,Dark,true);
            B(sewing,0,.174f,0,.708f,.033f,.37f,Oak);
            B(sewing,0,.134f,.178f,.08f,.061f,.014f,Gold);
            for(int j=0;j<4;j++){
                float x=(j-1.5f)*.154f,h=j==1?.216f:.163f;
                Rod(sewing,x,.19f+h/2,0,.107f,h,new[]{"5863227","5e4ceb2","5355e61","5844233"}[j]);
                foreach(int k in new[]{0,1})Rod(sewing,x,.195f+k*h,0,.138f,.017f,Oak);
                Rod(sewing,x,h+.211f,0,.029f,.027f,Dark);
            }
            Volume(sewing,V(0,.302f,0),V(.63f,.222f,.142f));
            Ball(t,-.337f,.069f,.077f,.223f,.139f,.194f,"5862526");
            Volume(t,V(-.337f,.077f,.077f),V(.226f,.154f,.198f));
            for(int j=-2;j<=2;j++){
                Rod(t,-.337f+j*.026f,.154f,.076f,.004f,.097f,Steel);
                Ball(t,-.337f+j*.026f,.201f,.076f,.016f,.016f,.016f,Gold);
            }
            return;
        }
        Art(t,"metal_toolbox",V(.207f,0,-.046f),V(.467f,.326f,.337f),6);
        Volume(t,V(.207f,.163f,-.046f),V(.467f,.326f,.337f));
        var tray=Node(t,V(-.269f,0,.053f),-12);
        B(tray,0,.031f,0,.391f,.062f,.329f,Steel,true);
        foreach(var hole in nailSites){
            float x=.069f*hole.x,z=.057f*hole.y;
            Rod(tray,x,.063f,z,.043f,.008f,Black);
            if(hole!=Vector2Int.zero)continue;
            Rod(tray,x,.133f,z,.025f,.14f,Gold);
            Rod(tray,x,.203f,z,.059f,.022f,Gold);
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
            if(a.panel){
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
