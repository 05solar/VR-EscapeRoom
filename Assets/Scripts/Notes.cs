using UnityEngine;

public partial class Spring {
    const string LakeNote="뒤섞인 그림자가 주인을 찾자 호수가 눈을 떴다.\n물가에선 다섯 번 불이 켜졌다.\n물속에선 마지막 불이 맨 먼저 켜졌다.";
    Texture2D oldPaper;
    Material paperStock,noteEdge;
    int openedNoteFrame;
    readonly MeshRenderer[] noteRims=new MeshRenderer[10];
    void UpdateNoteRims(){
        bool exploring=r.phase=="play"&&!Menu;
        for(int i=1;i<noteRims.Length;i++){
            var rim=noteRims[i];
            if(!rim)continue;
            // The controller can reach a note farther away than the headset.
            bool near=exploring&&((rim.transform.position-eye.position).sqrMagnitude<=UseRange*UseRange||
                (target&&rim.transform.parent==target.transform));
            if(rim.enabled!=near)rim.enabled=near;
        }
    }
    void LeaveNotes(){
        if(!noteEdge)noteEdge=new Material(Resources.Load<Shader>("NoteEdge"));
        if(!oldPaper)oldPaper=Resources.Load<Texture2D>("OldPaper");
        if(!paperStock){
            paperStock=new Material(Resources.Load<Shader>("House"));
            paperStock.SetTexture("_Base",oldPaper);
            paperStock.SetFloat("_Map",2);
        }
        void Slip(int index,string owner,float x,float y,float z,float tilt=0){
            var parent=props[owner];
            var memo=PropAt("memo"+index,"쪽지",0,0,0);
            var page=memo.transform;page.SetParent(parent.transform,false);
            page.localPosition=V(x,y,z);page.localRotation=Quaternion.Euler(tilt,0,index%2==0?5:-6);
            var sheet=B(page,0,0,0,.194f,.229f,.005f,Cream);
            sheet.GetComponent<Renderer>().sharedMaterial=paperStock;
            var border=Shape(page,V(0,0,.003f),V(.224f,.259f,1),White,PrimitiveType.Quad,false);
            var rim=noteRims[index]=border.GetComponent<MeshRenderer>();
            rim.sharedMaterial=noteEdge;
            rim.gameObject.layer=PickupLayer;
            rim.enabled=false;
            for(int k=0;k<LakeNote.Split('\n').Length;k++){
                float width=.132f-.013f*((index+k)%3);
                B(page,.067f-width/2,.035f-.028f*k,.003f,width,.003f,.001f,"655345");
            }
            Disk(page,0,.089f,.007f,.017f,.01f,Gold);
            Volume(page,V(0,0,.01f),V(.209f,.235f,.021f));
        }
        Slip(9,"p9",-.453f,1.396f,-.077f);
    }
    string NoteContents(int index)=>index==9&&r.Read(9)?LakeNote:Run.Noise;
    void PaperView(){
        string content=NoteContents(puzzle);
        Box(-600,-500,2800,1900,"090c0c",.71f);
        Box(370,228,880,458,"000000",.41f);
        Box(360,218,880,458,"ffffff",1,oldPaper);
        var lines=content.Split('\n');
        for(int i=0;i<lines.Length;i++)
            Label(lines[i],423,415+(i-(lines.Length-1)*.5f)*71,754,64,35,"2b231d",true);
        // Keep the opening click from going through to the close button.
        CloseNoteButton();
        if(Time.frameCount==openedNoteFrame){pending=null;return;}
        if(pending==null&&(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1)||
            Input.GetKeyDown(cfg.use)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)||xrClick))
            pending=()=>Show("");
    }
    void CloseNoteButton(){
        Btn("×",1163,228,66,66,()=>Show(""),size:43,textOnly:true);
    }
}
