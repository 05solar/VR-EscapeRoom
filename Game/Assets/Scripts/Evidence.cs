using UnityEngine;

public partial class Spring {
    string exhibit;
    static readonly int[] Apertures={0,2,7,9,14};
    void InstallRecords(){
        var stand=props[CustomDrawer].transform;
        Vector3 pos=stand.TransformPoint(V(.027f,1.082f,.012f));
        var clock=PropAt("shift","멈춘 탁상시계",pos.x,pos.y,pos.z,90).transform;
        StoppedClock(clock);
        Volume(clock,V(0,.164f,0),V(.665f,.324f,.246f));

        // Keep the fuse on the tray until the washer breaks.
        var tray=props["washer"].transform;
        B(tray,0,1.073f,.224f,.416f,.023f,.277f,Dark);
        foreach(int side in new[]{-1,1}){
            B(tray,side*.202f,1.104f,.224f,.015f,.047f,.276f,Oak);
            B(tray,0,1.104f,.224f+side*.132f,.392f,.047f,.014f,Oak);
        }
        Item("세라믹 퓨즈",9.91f,1.177f,11.25f,"washer",1.02f);
    }
    void StoppedClock(Transform root){
        Art(root,"mantel_clock_01",Vector3.zero,V(.685f,.321f,.252f));
        // The local X axis points left on a prop facing the player.
        var dial=Node(root,V(0,.182f,.114f),180);
        dial.localScale=Vector3.one*1.155f;
        Disk(dial,0,0,0,.193f,.009f,Gold);
        Disk(dial,0,0,-.006f,.179f,.006f,"eacfa1");
        for(int j=0;j<12;j++){
            var tick=Node(dial,Vector3.zero);
            tick.localEulerAngles=V(0,0,-30*j);
            B(tick,0,.076f,-.011f,j%3==0?.005f:.003f,j%3==0?.018f:.012f,.003f,Black);
        }
        for(int j=0;j<2;j++){
            var hand=Node(dial,Vector3.zero);
            hand.localEulerAngles=V(0,0,-30*(Run.Answer[2][j]-'0'));
            float length=j==0?.054f:.077f;
            B(hand,0,length*.408f,-.015f-.004f*j,j==0?.011f:.005f,length*1.184f,.003f,j==0?"972313":Black);
        }
        Disk(dial,0,0,-.023f,.014f,.009f,Gold);
        Disk(root,0,.041f,.111f,.061f,.013f,Gold);
        Print(root,14,0,.041f,.119f,.052f,.052f,.346f,.238f,.31f,.534f,0,.5f).localEulerAngles=V(0,180,0);
    }
    void Projector(Prop desk){
        Vector3 at=desk.transform.TransformPoint(V(.19f,.78f,-.012f));
        var device=PropAt("films","라이트박스",at.x,at.y,at.z,0,63,Glass);
        Attach(device,desk.id,.779f);
        var t=device.transform;
        B(t,0,.048f,0,.892f,.096f,.46f,Dark);
        B(t,0,.103f,0,.876f,.017f,.443f,Gold);
        foreach(int side in new[]{-1,1}){
            B(t,.386f*side,.249f,-.08f,.032f,.311f,.077f,Oak);
            Disk(t,.386f*side,.35f,-.025f,.061f,.04f,Gold);
            Disk(t,.34f*side,.049f,.241f,.052f,.036f,Gold);
        }
        B(t,0,.05f,.232f,.323f,.024f,.008f,Black);
        var panelRoot=Node(t,V(0,.391f,0));
        panelRoot.localEulerAngles=V(-23,0,0);
        B(panelRoot,0,0,0,.716f,.523f,.107f,Wood);
        B(panelRoot,0,0,.056f,.667f,.469f,.016f,Gold);
        B(panelRoot,0,0,.069f,.649f,.452f,.014f,Black);
        Print(panelRoot,6,0,0,.078f,.628f,.423f).localEulerAngles=V(0,180,0);
        Volume(t,V(0,.323f,0),V(.878f,.644f,.455f));
    }
    void EvidenceView(){
        if(exhibit=="films"){LightTable(caseBody);return;}
        var preview=Node(caseBody,V(0,-.893f,0),180);
        preview.localScale=Vector3.one*5.64f;
        StoppedClock(preview);
    }
    void LightTable(Transform t){
        const string film="투광 필름";
        if(!r.used.Contains(film)){
            Case(t,2.78f,2.42f,0,false);
            Print(t,6,0,.848f,-.25f,1.76f,.47f,0,.42f,1,.42f);
            Fitting(t,film,0);return;
        }
        Gallery(6);
        // Align both breaks in the lunar mask with the fixed ray at the top.
        bool aligned=r.filterTurn==2&&r.eclipse==1;
        var center=Node(t,V(-.01f,.368f,-.222f));
        for(int j=0;j<2;j++){
            bool outer=j==0;
            var ring=Node(center,V(0,0,-j*.042f));
            ring.localEulerAngles=V(0,0,-90*(outer?r.filterTurn-2:r.eclipse-1));
            float radius=outer?.779f:.498f;
            Pin(ring,0,0,0,radius*2,.033f,outer?Iron:Carbon);
            for(int k=0;k<16;k++){
                float a=k*Mathf.PI/8;
                Pin(ring,(radius-.056f)*Mathf.Sin(a),(radius-.056f)*Mathf.Cos(a),-.025f,.031f,.012f,Brass);
            }
            Plate(ring,0,radius-.124f,-.025f,.068f,.243f,.017f,Enamel);
            var knob=BrassButton(outer?-1.342f:1.342f,.25f,.53f,d=>{
                if(outer)r.filterTurn=(r.filterTurn+d+4)%4;
                else r.eclipse=(r.eclipse+d+4)%4;
                PuzzleFx(r.filterTurn==2&&r.eclipse==1?"snap":"dial");rebuild=true;
            },true);
            Pin(knob,0,0,-.078f,outer?.346f:.209f,.036f,Brass);
            Pin(knob,0,0,-.1f,outer?.271f:.086f,.028f,Carbon);
        }
        Disk(center,0,.919f,0,.117f,.031f,"6ffce71");
        if(aligned)Pulse(Disk(center,0,0,-.138f,.476f,.026f,"6ffdf9d"),.056f);
        for(int i=0;i<5;i++){
            float x=(i-2)*.59f;
            Pin(t,x,-.827f,-.243f,.534f,.036f,Carbon);
            if(aligned)Emblem(t,Run.Answer[3][i]-48,x,-.827f,-.295f,.51f);
        }
    }
}
