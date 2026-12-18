using UnityEngine;

public partial class Spring {
    readonly Prop[] shelves=new Prop[2];
    readonly Transform[] compartments=new Transform[2];
    readonly Transform[] volumes=new Transform[5];
    readonly string[] bindings={"973f36","2b6063","674268","304565","895826"};
    readonly string[][] titles={
        new[]{"일출","정오","황혼","새벽","자정"},
        new[]{"파도","소나기","구름","강물","샘물"}
    };
    static readonly string[][] excerpts={
        new[]{"사번 17   /   야간","사번 09   /   야간","사번 42   /   야간","사번 28   /   결근","사번 63   /   야간"},
        new[]{"유입 84   /   배출 50","유입 31   /   배출 17","유입 17   /   배출 62","유입 50   /   배출 62","유입 17   /   배출 84"}
    };
    static readonly string[] shelfOrder={"4201","1403"};
    static readonly string[] shelfPrize={"황동 분침","투광 필름"};
    int shelfIndex,volumeIndex;
    Transform secretTray;
    int justMoved=-1;
    float bookTime;
    string ShelfCode=>"shelf/"+shelfIndex;
    void Bookcase(int index,float x,float y,float z,float yaw){
        if(index==0)serial++; // Retain the generated IDs of furniture in existing saves.
        var a=shelves[index]=PropAt(index==0?"bedBooks":"atticBooks","책장",x,y,z,yaw,92);
        var t=a.transform;
        Volume(t,V(0,1,0),V(1.42f,2,.45f));Shade(t,1.42f,.46f);
        B(t,0,1,-.188f,1.42f,2,.048f,Dark);
        foreach(int side in new[]{-1,1})B(t,.69f*side,1,0,.054f,2,.432f,Wood);
        for(int row=0;row<=5;row++){
            float h=.065f+row*.382f;
            B(t,0,h,0,row==0||row==5?1.49f:1.36f,.061f,.46f,Oak);
            if(row==0||row==5)continue;
            int count=row==3?5:14;
            for(int j=0;j<count;j++){
                float w=1.25f/count,bh=.257f+.018f*((j*3+row)%4);
                float bx=(j-(count-1)*.5f)*w;
                B(t,bx,h+.031f+bh/2,.014f,w-.008f,bh,.32f,bindings[(j+row+2)%5]);
                B(t,bx,h+.08f,.176f,w-.012f,.007f,.008f,Gold);
                if(row==3)Ink(t,titles[index][4-j],bx,h+.203f,.179f,.064f);
            }
        }
        var tray=compartments[index]=Node(t,V(0,0,r.Has("shelf/"+index)?.19f:0));
        B(tray,0,.25f,0,1.317f,.302f,.427f,Wood);
        B(tray,0,.26f,.221f,1.21f,.203f,.029f,Dark);
        B(tray,0,.258f,.26f,.29f,.027f,.063f,Gold);
    }
    void AtticFurniture(){
        Bookcase(1,12.34f,3.1f,4.67f,180);
        var desk=Furn("atticDesk",9.88f,.62f,1.92f,.78f,.82f,0,3.1f,"table",Oak);
        Art(desk.transform,"desk_lamp_arm_01",V(-.66f,.78f,.03f),V(.238f,.67f,.43f),127);
        Art(desk.transform,"mantel_clock_01",V(.55f,.78f,-.136f),V(.425f,.39f,.204f));
        Art(desk.transform,"paper-envelope",V(-.04f,.79f,.138f),V(.27f,.185f,.018f)).localEulerAngles=V(-90,18,0);
        Furn("atticChair",9.97f,1.36f,.46f,.49f,.46f,161,3.1f,"chair");
        Furn("atticChest",7.61f,.46f,1.39f,1.06f,.59f,0,3.1f);
        Furn("atticTrunk",14.19f,.51f,1.27f,.76f,.69f,0,3.1f);
        int storedIndex=0;
        Prop Stored(string key,float x,float z,float yaw,Vector3 size){
            var owner=PropAt("atticItem"+storedIndex++,"",x,3.1f,z,yaw,key=="chesterfield-sofa"?135:68);
            var t=owner.transform;Shade(t,size.x,size.z);
            Art(t,key,Vector3.zero,size);Volume(t,Vector3.up*size.y*.5f,size);return owner;
        }
        Stored("chesterfield-sofa",12.28f,.62f,0,V(2.135f,.959f,.858f));
        Stored("modern-floor-lamp",13.52f,.53f,0,V(.37f,1.76f,.37f));
        var wardrobe=PropAt("atticWardrobe","",14.55f,3.1f,4.49f,180,130);
        Cabinet(wardrobe,V(1.76f,2.15f,.74f),0,0);
        Volume(wardrobe.transform,V(0,1.07f,0),V(1.76f,2.14f,.736f));
        Art(wardrobe.transform,"wooden_crate_01",V(-.08f,2.15f,.05f),V(.616f,.357f,.47f),-171);
        Volume(wardrobe.transform,V(-.08f,2.33f,.05f),V(.62f,.36f,.47f));
        Stored("barrel_03",6.61f,.6f,0,V(.58f,.85f,.58f));
        Stored("industrial_storage_cart",15.44f,.87f,-90,V(.75f,1.02f,.51f));
        var side=Furn("atticSide",11.23f,4.57f,.62f,.68f,.53f,180,3.1f);
        Art(side.transform,"bedside-table-lamp",V(0,.681f,0),V(.34f,.526f,.34f));
        Ball(side.transform,0,1.04f,0,.14f,.14f,.14f,Lamp);
        var trunk=props["atticChest"].transform;
        Art(trunk,"vintage-crt-television",V(-.135f,1.06f,0),V(.738f,.58f,.412f),-13);
        Art(trunk,"postcard_set_01",V(.39f,1.076f,.068f),V(.276f,.201f,.004f)).localEulerAngles=V(-90,8,0);
        var pile=Stored("wooden_crate_01",7.66f,4.45f,8,V(.78f,.65f,.69f));
        Stored("cardboard_box_01",8.49f,4.36f,-15,V(.6f,.47f,.52f));
        Art(pile.transform,"cardboard_box_01",V(-.02f,.65f,0),V(.55f,.47f,.49f),-21);
        Volume(pile.transform,V(0,.88f,0),V(.55f,.47f,.49f));
        Rug(10.88f,2.67f,3.75f,1.47f,3.1f);
    }
    void ShelfView(){
        int k=shelfIndex;
        if(volumeIndex>=0){
            var book=Node(caseBody,Vector3.zero);
            Plate(book,0,.15f,0,3.65f,2.3f,.21f,bindings[volumeIndex]);
            foreach(int side in new[]{-1,1}){
                var page=Node(book,V(side*.86f,.15f,-.17f),side*6);
                Plate(page,0,0,0,1.705f,2.15f,.12f,"d7c197");
                Plate(page,0,0,-.07f,1.665f,2.11f,.029f,Enamel);
                Stamp(page,side<0?titles[k][volumeIndex]:k==0?"야간 출근부":"수로 대장",0,.62f,-.1f,.147f,"6c352a");
                var text=side<0?excerpts[k][volumeIndex]:k==0?
                    "밤의 문턱을 넘은 넷.\n먼저 온 손부터\n도장을 찍었다.\n빈자리는 말이 없다.":
                    "네 굽이를 돈 물은\n어디로 흘렀을까.\n한 물길이 끝나는 곳에\n다음 물길이 열린다.";
                if(side<0)Stamp(page,k==0?"졸업 작품  /  야간조":"실험실  /  배수 설계",0,-.49f,-.1f,.089f,"7b4234");
                Stamp(page,text,0,-.041f,-.099f,.103f,"352a23");
                Stamp(page,"–  "+(volumeIndex*2+(side<0?1:2))+"  –",0,-.82f,-.1f,.084f,"623f2a");
            }
            Keycap(caseBody,-.75f,-1.315f,1.23f,"덮기",()=>{volumeIndex=-1;Fx("paper");rebuild=true;});
            Keycap(caseBody,.75f,-1.315f,1.23f,k==0?"누르기":"빼기",MoveBook,true);
            return;
        }
        Plate(caseBody,0,.06f,.28f,3.93f,2.81f,.24f,"422a21");
        Plate(caseBody,0,.45f,.122f,3.63f,1.75f,.134f,"201718");
        for(int j=0;j<5;j++){
            int i=j;
            var spine=volumes[i]=Node(caseBody,V((i-2)*.664f,.395f,-.25f));
            float h=1.5f-.062f*((i*3)%4);
            Plate(spine,0,0,0,.636f,h,.604f,bindings[i]);
            Plate(spine,0,0,-.283f,.614f,h,.13f,bindings[i]);
            foreach(int side in new[]{-1,1})foreach(float y in new[]{.066f,.122f})
                Plate(spine,0,side*(h*.5f-y),-.356f,.578f,.017f,.012f,Brass);
            Stamp(spine,string.Join("\n",titles[k][i].ToCharArray()),0,0,-.362f,.18f,Enamel);
            Touch(spine,.63f,h,-.36f,_=>{volumeIndex=i;rebuild=true;Fx("paper");});
        }
        secretTray=Node(caseBody,V(0,-.91f,-.085f));
        Plate(secretTray,0,0,0,3.59f,.85f,.41f,Aged);
        Plate(secretTray,0,0,-.22f,3.35f,.66f,.09f,"513527");
        if(r.Has(ShelfCode)){
            Plate(secretTray,0,0,-.299f,3.21f,.54f,.06f,Enamel);
            string item=shelfPrize[k];
            bool available=!r.bag.Contains(item)&&!r.used.Contains(item)&&!r.drops.Exists(d=>d.item==item);
            Stamp(secretTray,available?item:"반출 완료",-.38f,0,-.349f,.178f,"452d23");
            if(available){
                var prize=DetailItem(secretTray,item,.88f,0,2.91f,()=>{Collect(item);Show("");});
                Highlight(prize);
            }
        }else{
            for(int i=0;i<4;i++)Pin(secretTray,(i-1.5f)*.31f,0,-.29f,.117f,.08f,r.shelfInput[k].Length>i?Jade:Carbon);
        }
    }
    void MoveBook(){
        string seq=shelfOrder[shelfIndex];
        if(!r.Has(ShelfCode)){
            string order=r.shelfInput[shelfIndex];
            if(order.Contains(volumeIndex.ToString())){
                // A second press returns a selected volume to the shelf.
                order=order.Replace(volumeIndex.ToString(),"");Fx("drawerClose");
            }else{
                order+=volumeIndex;Fx("drawer");
                justMoved=volumeIndex;bookTime=Time.unscaledTime;
            }
            if(order.Length==seq.Length){
                if(order==seq){r.Mark(ShelfCode);Fx("snap");}
                else{Reject();order="";}
            }
            r.shelfInput[shelfIndex]=order;
        }
        volumeIndex=-1;rebuild=true;
    }
    void AnimateShelf(float dt){
        if(volumeIndex>=0)return;
        for(int i=0;i<volumes.Length;i++){
            var book=volumes[i];
            bool moved=r.shelfInput[shelfIndex].IndexOf((char)('0'+i))>=0;
            float amount=!moved?0:justMoved==i?Ease(0,.32f,Time.unscaledTime-bookTime):1;
            book.localEulerAngles=V((shelfIndex==0?-7:18)*amount,0,0);
            book.localPosition+=Vector3.forward*((shelfIndex==0?.14f:-.36f)*amount);
        }
        if(r.Has(ShelfCode)){
            secretTray.localPosition=Vector3.MoveTowards(secretTray.localPosition,V(0,-.91f,-.59f),dt*1.6f);
            compartments[shelfIndex].localPosition=Vector3.forward*.19f;
        }
    }
}
