using UnityEngine;

public partial class Spring {
    readonly string[] scraps={
        "",
        "욕실에 널어 둔 것들.\n왼쪽부터 고리만.",
        "여섯 시가 조금 지났다.\n긴바늘은 8에. 그때 새가 울었다.",
        "다락에 불을 켜 두었다.\n무대는 뒤에서부터.",
        "작은 잔에 점 셋. 가운데 잔에 하나.\n큰 잔에 둘.\n작은 것부터 포갰다.",
        "네모에 두 번, 세모에 한 번.\n동그라미는 세 바퀴.\n덜 감은 것부터 빼 두었다.",
        "민무늬는 맨 끝.\n격자 바로 다음이 사선이었다.",
        "물결에 한 줄, 십자에 두 줄.\n별에는 세 줄.\n한 줄짜리를 맨 먼저 꺼냈다.",
        "막이 오르고 누군가 걸어 나왔다.\n그제야 박수가 터졌다.",
        "처음엔 아무것도 없었다.\n나무가 자라자 그네를 달았다.",
        "빈 그릇째 영점을 잡았다.\n오늘도 70 g에서 멎었다.",
        "엽서와 예약표를 같이 챙겼다.\n오후 아홉 시는 09시가 아니다.",
        "초 심지가 아닌 바닥에\n쇠붙이가 비쳤다.",
        "여덟 분은 걸리더라.\n세탁기, 옷걸이, 공구함.\n부품은 나중에 끼워도 됐다.",
        "왼쪽     ○○     ○○○○     ○     오른쪽",
        "새 가면을 쓴 배우. 달이 뜬 하늘.\n잎 모양 부채.\n배경, 소품, 배우 순이었다.",
        "숲길 끝의 벤치.\n검은 단추가 세 개 있었다."
    };
    Font pen;
    void LeaveNotes(){
        void Slip(int index,string owner,float x,float y,float z,float tilt=0){
            var parent=props[owner];
            var memo=PropAt("memo"+index,"쪽지",0,0,0);
            var page=memo.transform;page.SetParent(parent.transform,false);
            page.localPosition=V(x,y,z);page.localRotation=Quaternion.Euler(tilt,0,index%2==0?5:-6);
            B(page,0,0,0,.194f,.229f,.007f,"e4d6ab");
            B(page,.005f,.111f,.006f,.084f,.035f,.006f,"baac82");
            for(int k=0;k<5;k++)B(page,.022f*(k%2),.062f-.029f*k,.004f,.139f-.019f*(k%3),.005f,.002f,"786953");
            Volume(page,V(0,0,.01f),V(.209f,.235f,.021f));
        }
        Slip(1,"p1",-.384f,.968f,.08f,-84);
        Slip(2,"p2",.501f,.019f,.083f,-88);
        Slip(3,"p3",.374f,1.084f,.326f);
        Slip(4,"p4",.396f,1.416f,-.22f);
        Slip(5,"p5",-.38f,1.408f,-.22f);
        Slip(6,"p6",.414f,1.391f,-.176f);
        Slip(7,"p7",.381f,.971f,.06f,-85);
        Slip(8,"p3",-.397f,1.081f,.328f);
        Slip(9,"p9",-.453f,1.396f,-.027f);
        Slip(10,"p10",.435f,.014f,.083f,-85);
        Slip(11,"p11",.287f,.429f,.061f,-85);
        Slip(12,"heat",.512f,.015f,.038f,-85);
        Slip(13,"lift",-.812f,1.725f,.333f);
    }
    string NoteContents(int index){
        // The lightbox clue belongs to the safe. General notes use the first reading tier.
        int source=index<=11?index:index==15?3:1;
        return r.Read(source)?scraps[index]:Run.Noise;
    }
    void PaperView(){
        if(!pen)pen=Resources.Load<Font>("Note");
        string content=NoteContents(puzzle);
        Box(-600,-500,2800,1900,"090f11",.69f);
        Box(428,232,774,480,"000000",.4f);Box(413,211,774,480,"e4d8b9");
        Box(421,218,756,463,"f2e5c7");
        for(int j=0;j<7;j++)Box(423,292+j*56,751,1,"748781",.35f);
        Box(490,218,2,462,"ae624d",.53f);
        Box(716,178,168,71,"c5b284",.82f);
        var writing=Widget(texts,tn++,510,283,615,303);
        writing.font=pen?pen:titleFont;writing.fontSize=45;writing.resizeTextForBestFit=true;
        writing.resizeTextMaxSize=45;writing.resizeTextMinSize=17;writing.color=C("342c29");
        writing.alignment=TextAnchor.MiddleLeft;writing.text=content;
        var sh=writing.GetComponent<UnityEngine.UI.Shadow>();if(sh)sh.enabled=false;
        Btn("×",1197,209,68,64,()=>Show(""),false,true,34);
    }
}
