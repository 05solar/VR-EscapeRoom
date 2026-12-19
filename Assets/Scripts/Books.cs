using UnityEngine;

public partial class Spring {
    readonly Prop[] shelves=new Prop[2];
    readonly Transform[] compartments=new Transform[2];
    readonly Prop[] readableBooks=new Prop[2];
    static readonly string[] wornCovers={"64463c","98805c","414846","75604b","514740","384a51","773e35","38473b"};
    static readonly string[] shelfPrize={"황동 분침","투광 필름"};
    bool IsShelfBook(Prop p)=>p&&(p==readableBooks[0]||p==readableBooks[1]);
    void ShelfBook(int index,Transform shelf,float y){
        // A slightly pulled-out hardback is the only readable volume on this shelf.
        var spine=Node(shelf,V(0,y+.16f,.151f));
        var book=readableBooks[index]=spine.gameObject.AddComponent<Prop>();
        spine.name=book.id=index==0?"bedBook":"atticBook";
        book.label="책";
        string cover=index==0?"983e30":"266564";
        B(spine,0,0,-.01f,.115f,.305f,.29f,"c7ac80");
        foreach(int side in new[]{-1,1})
            B(spine,side*.061f,0,0,.009f,.32f,.32f,cover);
        B(spine,0,0,.142f,.13f,.32f,.035f,cover);
        Rod(spine,0,0,.158f,.13f,.32f,cover).localScale=V(.13f,.16f,.038f);
        Volume(spine,V(0,0,.089f),V(.132f,.32f,.18f));
    }
    void Bookcase(int index,float x,float y,float z,float yaw){
        if(index==0)serial++; // Retain the generated IDs of furniture in existing saves.
        var a=shelves[index]=PropAt(index==0?"bedBooks":"atticBooks","",x,y,z,yaw,92);
        var t=a.transform;
        Volume(t,V(0,1,0),V(1.42f,2,.45f));Shade(t,1.42f,.46f);
        B(t,0,1,-.188f,1.42f,2,.048f,Dark);
        foreach(int side in new[]{-1,1})B(t,.69f*side,1,0,.054f,2,.432f,Wood);
        for(int row=0;row<=5;row++){
            float h=.065f+row*.382f;
            B(t,0,h,0,row==0||row==5?1.49f:1.36f,.061f,.46f,Oak);
            if(row==0||row==5)continue;
            bool readingRow=row==3;
            if(readingRow)ShelfBook(index,t,h+.031f);
            int count=readingRow?12:14;
            float width=(1.25f-(readingRow?.15f:0))/count;
            for(int j=0;j<count;j++){
                float bh=.257f+.018f*((j*3+row)%4);
                float bx=(j-(count-1)*.5f)*width;
                if(readingRow)bx+=Mathf.Sign(bx)*.075f;
                int style=(j*3+row*5+index+j/5)%wornCovers.Length;
                float inset=((style+j*j)%6)*.007f;
                B(t,bx,h+.031f+bh/2,.014f-inset,width-.005f,bh,.32f,wornCovers[style]);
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
        Projector(desk);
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
    int shelfIndex;
    Transform secretTray;
    float bookTime=-10;
    int lastTile=-1,lastCargo=-1,conflict;
    float sailAt=-10,warningAt=-10,slideAt=-10;
    string ShelfCode=>"shelf/"+shelfIndex;
    void OpenBook(int index){
        shelfIndex=index;
        lastTile=lastCargo=-1;conflict=0;
        bookTime=sailAt=warningAt=slideAt=-10;
        PuzzleFx("pageTurn");Show("books");
    }
    void OpenBookDrawer(){
        if(!r.Mark(ShelfCode))return;
        bookTime=Time.unscaledTime;PuzzleFx("snap",latch:true);
        compartments[shelfIndex].localPosition=Vector3.forward*.19f;
        rebuild=true;
    }
    void ShelfView(){
        illustrated=true;secretTray=null;
        var t=caseBody;
        // Stitched leather covers, a gilt page block and two curved leaves.
        Plate(t,0,0,.09f,4.58f,3.31f,.196f,shelfIndex==0?"6f3021":"264d4b",.115f);
        Plate(t,0,0,-.023f,4.46f,3.17f,.09f,Brass);
        for(int j=0;j<3;j++)Plate(t,0,.016f*j,-.08f-.019f*j,4.39f-.027f*j,3.08f-.027f*j,.029f,j%2==0?"c49d63":"654b31");
        foreach(int s in new[]{-1,1}){
            Plate(t,1.051f*s,.041f,-.149f,2.113f,2.984f,.045f,"ead3a1");
            Plate(t,2.064f*s,.024f,-.179f,.012f,2.848f,.012f,Aged);
            for(int y=-1;y<=1;y+=2)Plate(t,2.053f*s,1.405f*y+.041f,-.189f,.087f,.087f,.016f,Aged).localEulerAngles=V(0,0,45);
        }
        Plate(t,0,.04f,-.174f,.024f,2.971f,.014f,Aged);
        Plate(t,0,.069f,-.185f,3.985f,2.651f,.024f,Dark);
        if(r.Has(ShelfCode)){
            if(shelfIndex==1&&Time.unscaledTime-bookTime<LightHold){
                MirrorPage();
                controls.Clear();
                motionCues.Add(now=>{if(now-bookTime>=LightHold)rebuild=true;});
                return;
            }
            Print(t,shelfIndex==0?2:6,0,.069f,-.203f,3.93f,2.598f);
            BookReward();
        }else if(shelfIndex==0)CagePage();
        else if(r.riverState!=15||Time.unscaledTime-sailAt<.529f)FerryPage();
        else MirrorPage();
    }
    void BookReward(){
        string item=shelfPrize[shelfIndex];
        secretTray=Node(caseBody,V(0,-1.08f,-.349f));
        Plate(secretTray,0,0,0,3.155f,.76f,.164f,Dark);
        Plate(secretTray,0,.028f,-.086f,3.041f,.632f,.047f,Brass);
        Plate(secretTray,0,.028f,-.118f,2.99f,.566f,.03f,"34251f");
        if(r.bag.Contains(item)||r.used.Contains(item)||r.drops.Exists(d=>d.item==item))return;
        Stamp(secretTray,item,-.52f,.028f,-.169f,.18f,Enamel);
        var prize=DetailItem(secretTray,item,.69f,.024f,2.85f,()=>{Collect(item);Show("");});
        Highlight(prize);
    }
    const float LightHold=.85f;
    void AnimateShelf(){
        if(!secretTray)return;
        float k=Ease(.025f,.61f,Time.unscaledTime-bookTime-(shelfIndex==1?LightHold:0));
        secretTray.localPosition=V(0,-1.01f+.439f*k,-.349f-.222f*k);
    }
    static Vector2 PagePoint(int i)=>new Vector2((i%3-1)*1.308f,.069f+(1-i/3)*.863f);
    void CagePage(){
        if(!r.PageRestored){
            for(int j=0;j<9;j++){
                int slot=j,art=r.pagePieces[j]-48;
                var p=PagePoint(j);
                var tile=ButtonAt(p.x,p.y,1.274f,.834f,_=>{
                    float now=Time.unscaledTime;
                    if(now-slideAt<.125f)return;
                    int hole=r.pagePieces.IndexOf('8');
                    if(!r.SlidePage(slot)){Reject();return;}
                    slideAt=now;lastTile=hole;PuzzleFx("woodSlide",1.09f);
                    if(r.PageRestored)PuzzleFx("snap",latch:true);
                    rebuild=true;
                },false,-.239f);
                if(art==8){
                    Plate(tile,0,0,0,1.27f,.824f,.02f,"271f1b");
                    continue;
                }
                var slab=Node(tile,Vector3.zero);
                Plate(slab,0,0,0,1.30f,.856f,.046f,Brass,.022f);
                Print(slab,2,0,0,-.031f,1.274f,.829f,art%3/3f,(2-art/3)/3f,1/3f,1/3f);
                if(j==lastTile){
                    Vector2 delta=PagePoint(r.pagePieces.IndexOf('8'))-p;
                    motionCues.Add(now=>slab.localPosition=V(delta.x,delta.y,-.036f)*(1-Ease(0,.13f,now-slideAt)));
                }
            }
            ResetKnob(()=>{lastTile=-1;r.pagePieces=Run.TornPage;},1.807f,-1.409f);
            return;
        }
        var t=caseBody;
        Print(t,2,0,.069f,-.207f,3.93f,2.598f);
        // The moon comes loose from the paper and fits the silhouette on the cage.
        int stage=r.cageStep;
        var moon=ButtonAt(1.53f,.967f,.56f,.591f,_=>CageAction(0));
        Pin(moon,0,0,0,.537f,.049f,"182524");
        if(stage==0){
            Emblem(moon,2,0,0,-.036f,.499f);
            Pulse(moon,.045f,3);
        }
        var lockFace=ButtonAt(-.605f,-.093f,.77f,.881f,_=>CageAction(1));
        if(stage<2){
            Pin(lockFace,0,0,0,.501f,.046f,Brass);
            Pin(lockFace,0,0,-.03f,.435f,.032f,Carbon);
            Disk(lockFace,0,0,-.055f,.298f,.024f,Enamel);
            Disk(lockFace,-.058f,.034f,-.073f,.273f,.024f,Carbon);
            if(stage==1)Pulse(lockFace,.047f,4);
        }else{
            var gate=Node(t,V(-.99f,.062f,-.283f));
            for(int i=0;i<5;i++)Plate(gate,.183f*i,0,0,.024f,.74f,.016f,Brass);
            foreach(float sign in new[]{-1,1})Plate(gate,.361f,sign*.37f,0,.74f,.027f,.021f,Brass);
            motionCues.Add(now=>gate.localEulerAngles=V(0,122*Ease(0,.48f,now-slideAt),0));
            if(stage==2){
                var seed=Ball(lockFace,0,0,-.052f,.199f,.304f,.094f,"6f3c45a");
                seed.localEulerAngles=V(0,0,-31);Pulse(seed,.092f);
            }
        }
        var raven=ButtonAt(.795f,.241f,.836f,.787f,_=>CageAction(2));
        if(stage==3){
            var glint=Disk(raven,.257f,.047f,0,.052f,.024f,"6ffca63");
            Pulse(glint,.4f,5);
        }
        if(stage==4){
            var feather=ButtonAt(.843f,-.755f,.737f,.721f,_=>CageAction(3));
            Plate(feather,0,0,0,.028f,.698f,.024f,Brass);
            for(int j=0;j<8;j++)foreach(int side in new[]{-1,1}){
                float length=.173f-.015f*Mathf.Abs(j-3);
                Link(feather,new Vector2(0,-.192f+j*.058f),new Vector2(length*side,-.085f+j*.058f),-.018f,.05f,"efc171");
            }
            motionCues.Add(now=>{
                float k=Ease(0,.826f,now-slideAt);
                feather.localEulerAngles=V(0,0,-32+9*Mathf.Sin(5*now));
                feather.localPosition=V(.843f+.228f*Mathf.Sin(k*Mathf.PI*2),.164f-.919f*k,-.434f);
            });
        }
        if(stage==1||stage==3){
            Pin(t,0,-1.337f,-.286f,.421f,.035f,Brass);
            if(stage==1)Emblem(t,2,0,-1.337f,-.331f,.395f);
            else Ball(t,0,-1.337f,-.332f,.165f,.251f,.082f,"6f3c45a").localEulerAngles=V(0,0,-31);
        }
    }
    void CageAction(int action){
        if(action!=new[]{0,1,1,2,3}[r.cageStep]){Reject();return;}
        if(action==3){OpenBookDrawer();return;}
        r.cageStep++;slideAt=Time.unscaledTime;rebuild=true;
        PuzzleFx(r.cageStep==2?"clack":r.cageStep==4?"stageRustle":"pickup");
    }
    static readonly int[] ferryIcons={0,3,1};
    void FerryPage(){
        Print(caseBody,5,0,.069f,-.211f,3.93f,2.598f);
        float bank=r.RightBank(3)?1:-1;
        for(int j=0;j<3;j++){
            int item=j;
            float side=r.RightBank(item)?1:-1;
            var token=ButtonAt(1.534f*side,.903f-j*.649f,.608f,.61f,_=>{
                if(Time.unscaledTime-sailAt<.529f)return;
                if(r.RightBank(item)!=r.RightBank(3)){Reject();return;}
                selectedPiece=item==selectedPiece?-1:item;conflict=0;PuzzleFx("pickup");rebuild=true;
            });
            bool danger=(conflict&(1<<j))!=0;
            if(danger)Pulse(Disk(token,0,0,.034f,.627f,.023f,"6ed4e2c"),.056f,9);
            if(j==selectedPiece)Disk(token,0,0,.037f,.628f,.035f,"6fff0a1");
            Emblem(token,ferryIcons[j],0,0,0,.544f);
            if(item==lastCargo)motionCues.Add(now=>token.gameObject.SetActive(now-sailAt>=.529f));
        }
        var boat=ButtonAt(bank*.772f,-.854f,1.208f,.608f,_=>{
            float now=Time.unscaledTime;
            if(now-sailAt<.529f)return;
            conflict=r.CrossRiver(selectedPiece);
            if(conflict!=0){warningAt=now;Reject();}
            else{
                sailAt=now;lastCargo=selectedPiece;selectedPiece=-1;
                PuzzleFx("waterPour",.91f);
                if(r.riverState==15)PuzzleFx("clack",latch:true);
            }
            rebuild=true;
        });
        var hull=Node(boat,Vector3.zero);
        for(int j=0;j<4;j++)Plate(hull,0,-.179f+.058f*j,0,.726f+j*.118f,.063f,.08f,j==3?Brass:j%2==0?"563622":"94603b");
        var oar=Node(hull,V(0,.012f,-.124f));
        Plate(oar,0,0,0,.742f,.041f,.026f,Brass);
        Plate(oar,.371f,0,0,.247f,.108f,.036f,Aged);
        Pin(hull,0,-.036f,-.167f,.088f,.038f,Brass);
        if(selectedPiece>=0)Emblem(hull, ferryIcons[selectedPiece],0,.17f,-.057f,.399f);
        else if(lastCargo>=0){
            var cargo=Node(hull,V(0,.17f,-.057f));
            Emblem(cargo,ferryIcons[lastCargo],0,0,0,.399f);
            motionCues.Add(now=>cargo.gameObject.SetActive(now-sailAt<.529f));
        }
        motionCues.Add(now=>{
            float k=Ease(0,.529f,now-sailAt);
            boat.localPosition=V(bank*.772f*(2*k-1),-.854f+.036f*Mathf.Sin(3*now),-.412f);
            oar.localEulerAngles=V(0,0,-bank*(28+32*Mathf.Sin(k*6.283f)));
            if(conflict!=0&&now-warningAt>.9f){conflict=0;rebuild=true;}
            if(r.riverState==15&&k>=1)rebuild=true;
        });
        // Two paired carvings on the binding indicate which neighbours cannot be left alone.
        for(int j=0;j<2;j++){
            float x=(j*2-1)*.522f;
            for(int n=0;n<2;n++)Emblem(caseBody,ferryIcons[j+n],x+(n*2-1)*.184f,-1.374f,-.266f,.302f);
            for(int sign=-1;sign<=1;sign+=2)
                Link(caseBody,new Vector2(x-.06f,-1.374f+.081f*sign),new Vector2(x+.06f,-1.374f-.081f*sign),-.339f,.027f,"ab2d19");
        }
        ResetKnob(()=>{r.riverState=0;conflict=0;lastCargo=-1;sailAt=-10;});
    }
    // From the left edge, reflect a continuous ray through all eight pieces into the moon.
    static readonly Vector2Int[] facets={
        new(0,1),new(1,1),new(2,1),new(3,1),new(0,0),new(3,0),new(1,-1),new(2,-1)
    };
    static Vector2 FacetPoint(Vector2Int p)=>new Vector2((p.x-1.5f)*.774f,.09f+p.y*.789f);
    void MirrorPage(){
        var t=caseBody;
        Print(t,6,0,.069f,-.208f,3.93f,2.598f);
        int result=TraceMirrors(t);
        bool hitMoon=(result&256)!=0;
        int lit=result&255;
        Disk(t,-1.803f,.09f,-.319f,.245f,.027f,"6ffcd58");
        Pin(t,1.803f,.09f,-.311f,.321f,.026f,Brass);
        Disk(t,1.803f,.09f,-.337f,.276f,.034f,hitMoon?"6ffde82":Carbon);
        string bits="";
        for(int j=0;j<8;j++){
            int cell=j;var p=FacetPoint(facets[cell]);
            bool bright=(lit&(1<<j))!=0;
            bits+=bright?"1":"0";
            var mirror=BrassButton(p.x,p.y,.521f,_=>{
                r.mirrorBits^=1<<cell;lastTile=cell;slideAt=Time.unscaledTime;
                PuzzleFx("glassTap");rebuild=true;
                if(TraceMirrors()==511)OpenBookDrawer();
            });
            var glass=Plate(mirror,0,0,-.083f,.448f,.097f,.039f,bright?"ffd485":"99b6bf");
            float angle=(r.mirrorBits&(1<<cell))==0?45:-45;
            if(lastTile==cell)motionCues.Add(now=>glass.localEulerAngles=V(0,0,angle*(2*Ease(0,.16f,now-slideAt)-1)));
            else glass.localEulerAngles=V(0,0,angle);
        }
        Jewels(bits);
        if(!r.Has(ShelfCode))ResetKnob(()=>{r.mirrorBits=Run.DimMirrors;lastTile=-1;});
    }
    int TraceMirrors(Transform t=null){
        var rayAt=new Vector2Int(-1,0);
        var dir=Vector2Int.right;
        var origin=new Vector2(-1.803f,.09f);
        int lit=0;
        bool hitMoon=false;
        for(int step=0;step<32;step++){
            rayAt+=dir;
            bool outside=rayAt.x<0||rayAt.x>3||Mathf.Abs(rayAt.y)>1;
            int n=System.Array.IndexOf(facets,rayAt);
            if(!outside&&n<0)continue;
            Vector2 end=FacetPoint(rayAt);
            end.x=Mathf.Clamp(end.x,-1.803f,1.803f);end.y=Mathf.Clamp(end.y,-1.181f,1.32f);
            if(t)Link(t,origin,end,-.257f,.061f,"c88842");
            if(t)Link(t,origin,end,-.277f,.022f,"ffe49a");
            if(outside){hitMoon=rayAt==new Vector2Int(4,0);break;}
            origin=end;lit|=1<<n;
            int slope=(r.mirrorBits&(1<<n))==0?1:-1;
            dir=new Vector2Int(slope*dir.y,slope*dir.x);
        }
        return lit|(hitMoon?256:0);
    }
}
