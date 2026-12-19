using UnityEngine;
using System.Linq;
public partial class Spring {
    string Description(string s){
        switch(s){
            case "방송 엽서":return "달빛 아래 송신탑이 서 있다.";
            case "예약표":return "종이 끝에 파형이 겹쳐 있다.";
            case "방송 메모":return RadioMemo;
            case "초":return "심지에 나방 날개 가루가 묻어 있다.";
            case "황동 분침":return "끝에 새의 깃털이 새겨져 있다.";
            case "세라믹 퓨즈":return "양 끝이 구리로 된 온열 받침용 퓨즈다.";
            case "투광 필름":return "겹쳐진 달의 윤곽이 보인다.";
            case "야구방망이":return vr?SingleXR?"버튼 없이 휘둘러 친다. "+PlayHand+" 그립을 누른 채 "+ActionKey+" 버튼으로 양손 자세를 바꾼다.":"버튼 없이 휘둘러 친다. 두 손을 모은 뒤 "+SupportHand+" 그립을 누르면 양손으로 잡는다.":"마우스 왼쪽 버튼으로 휘두른다. 오른쪽 버튼으로 양손 자세를 잡는다.";
            case "녹음테이프":return "옆면에 ‘302호 CCTV 원본’이라고 적혀 있다.";
            default:return s.EndsWith("열쇠")?"황동 손잡이에 작은 흠집이 나 있다.":"장치에 끼우는 부품이다.";
        }
    }
    string Room(){
        var p=r.pos;
        if(p.y>2)return "다락";if(p.y<0)return "지하";
        if(p.z>7)return p.x<3.5f?"욕실":p.x<9?"주방":p.x<12.5f?"다용도실":"계단실";
        return p.z>5?"복도":p.x<8?"거실":p.x<12.5f?"침실":"옷방";
    }
    void Bag(){

        Card("가방");
        if(r.FurnitureCount>0)Label("부순 가구 "+r.FurnitureCount,974,173,205,57,23,Ivory,true);
        int n=0;
        foreach(string s in r.bag.Concat(r.used)){
            string item=s;
            Btn((r.used.Contains(s)?"[설치] ":"")+s,339+n%5*186,269+n/5*51,177,44,()=>{selected=item;Fx("ui");},s==selected,false,18);n++;
        }
        if(n==0)Center("가방이 비어 있다.",325,25,Muted);
        if(selected!=""){
            bool held=r.bag.Contains(selected);
            Inspect(selected);
            Label(selected+"   /   "+(held?r.held==selected?"손에 든 물건":"보유 중":selected.EndsWith("열쇠")||selected=="초"?"사용 완료":"장치에 설치"),617,488,614,46,22,Ivory,true);
            Label(Description(selected),617,534,614,79,21,Ivory,true);
            if(held){
                Btn("손에 들기",818,642,207,56,()=>{r.held=selected;Sync();Show("");});
                if(selected!="방송 메모")Btn("내려놓기",1042,642,207,56,()=>{
                    if(r.held==selected)r.held="";
                    r.bag.Remove(selected);
                    Vector3 at=r.pos+Vector3.up*(selected=="야구방망이"?.57f:.15f);
                    Vector3 ahead=Vector3.ProjectOnPlane(eye.forward,Vector3.up).normalized;
                    if(!Physics.SphereCast(at,.11f,ahead,out _, .48f,~(1<<2)))at+=ahead*.44f;
                    float level=StairHeight(at.x,at.z,r.pos.y);
                    if(Mathf.Abs(level-r.pos.y)>.42f){at.x=r.pos.x;at.z=r.pos.z;level=r.pos.y;}
                    at.y=level+(selected=="야구방망이"?.455f:.14f);
                    r.drops.Add(new Run.Drop{item=selected,p=at});
                    Fx(selected=="야구방망이"?"wood":selected.EndsWith("열쇠")?"key":selected=="초"?"soft":"weight",at);
                    if(selected=="야구방망이")r.batRoom=Room();
                    if(!props.ContainsKey("i"+selected))Item(selected,at.x,at.y,at.z);
                    Sync();Show("");
                });
            }
        }
        if(selected!="")Btn(vr?"회전":"회전  R",597,642,194,56,()=>modelAngle+=45);
        if(!r.bag.Contains("야구방망이"))Label("도구 위치  ·  "+r.batRoom,343,646,242,47,17,Muted);
    }
    void Device(){
        if(IsDetail)Detail();
        else PaperView();
    }
}
