using UnityEngine;

public partial class Spring {
    static readonly string[] scraps={
        "",
        "세 장의 수건, 저마다 다른 수의 황동 고리.\n첫째와 둘째, 둘째와 셋째, 셋째와 첫째.\n둘씩 손을 잡다가 끝에 가선 셋이 모인다.",
        "밤을 지킨 이들이 퇴근하기 서른다섯 분 전,\n새가 운다.\n긴 바늘은 제 몸에 새긴 만큼 앞서 간다.",
        "야간조의 첫 발자국이 빛의 문을 연다.\n그의 사번에 필름의 눈을 맞추면\n다섯 그림자가 제 번호대로 줄을 선다.",
        "빈 잔이 무거울수록 먼저 건배한다.\n잔은 두고, 마신 것만 장부에 남긴다.\n마지막엔 모두 마신 양의 끝자리만 남는다.",
        "윗줄의 짝수들은 맨 오른쪽부터 돌아온다.\n마중 나온 홀수는 왼쪽 끝부터 단둘뿐이다.",
        "작은 잔부터 큰 잔까지, 빈 몸의 무게가 곧 자리다.\n아랫단에 세 무늬가 찍히자\n둘째와 첫째가 차례로 제 자리를 다시 밟았다.",
        "벤치 등받이 한가운데에 첫 발자국을 남겼다.\n왼쪽으로 한 칸, 위로 한 칸, 오른쪽으로 한 칸.\n출발점에 돌아오니 발자국은 다섯이었다.",
        "끝난 시연이 거꾸로 흐른다.\n박수를 치니 막이 내리고, 막을 내리니 박수가 난다.\n발소리만은 제 소리를 잃지 않았다.",
        "1996년부터 2002년까지, 정원의 다섯 순간.\n연도 끝의 두 숫자가 서로 자리를 바꿨다.\n가장 오래된 기억이 맨 앞에 선다.",
        "같은 그릇에 담긴 두 통의 편지.\nA는 205 g, B는 195 g이었다.\n그릇의 무게를 지우자 두 봉투의 속내가 드러났다.",
        "전파는 한 걸음에 0.2 MHz를 건넌다.\n본방송이 닿는 곳과 릴이 돌기 시작한 시각.\n하루를 한 바퀴 도는 시계가 둘을 기억한다.",
        "촛불은 제 발밑에 네 번의 열기를 새겼다.\n마지막 불씨가 먼저 타오르는 밤,\n가장 여린 불과 가장 센 불이 자리를 바꾼다.",
        "부른 지 여덟 분이 지나야 길이 닿는다.\n한 집의 불을 뒤집으면 동서남북 이웃도 따라 한다.\n아홉 집이 모두 밝혀져야 문이 열린다."
    };
    Texture2D oldPaper;
    Material paperStock,noteEdge;
    int openedNoteFrame;
    readonly MeshRenderer[] noteRims=new MeshRenderer[scraps.Length];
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
            for(int k=0;k<scraps[index].Split('\n').Length;k++){
                float width=.132f-.013f*((index+k)%3);
                B(page,.067f-width/2,.035f-.028f*k,.003f,width,.003f,.001f,"655345");
            }
            Volume(page,V(0,0,.01f),V(.209f,.235f,.021f));
        }
        Slip(1,"p1",-.384f,.968f,.08f,-84);
        Slip(2,"p2",.501f,.019f,.083f,-88);
        Slip(3,"p3",.374f,1.084f,.336f);
        Slip(4,"p4",.396f,1.416f,-.22f);
        Slip(5,"p5",-.38f,1.408f,-.22f);
        Slip(6,"p6",.414f,1.391f,-.176f);
        Slip(7,"p7",.381f,.971f,.06f,-85);
        Slip(8,"p3",-.397f,1.081f,.336f);
        Slip(9,"p9",-.453f,1.396f,-.027f);
        Slip(10,"p10",.435f,.014f,.083f,-85);
        Slip(11,"p11",.287f,.429f,.061f,-85);
        Slip(12,"heat",.512f,.015f,.038f,-85);
        Slip(13,"lift",-.812f,1.725f,.333f);
    }
    string NoteContents(int index)=>r.Read(index<=11?index:1)?scraps[index]:Run.Noise;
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
