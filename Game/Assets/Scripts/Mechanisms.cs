using UnityEngine;

public partial class Spring {
    Transform lever,spilledWax,waxSpindle;
    Vector3 socketPosition,loosePosition,insertAngle;
    string movingPart;
    const float FitDuration=.83f;
    void DoorHardware(Transform t){
        bool front=keyDoor.id=="front";
        string metal=front?Brass:Chrome;
        Plate(t,.16f,0,.158f,2.53f,3.03f,.25f,front?"503324":Iron);
        for(int i=0;i<6;i++){
            B(t,-.837f+i*.398f,0,.026f,.395f,2.939f,.06f,front?Wood:"354346");
        }
        Plate(t,-.944f,0,-.01f,.092f,2.99f,.067f,metal);
        Plate(t,-.25f,.257f,-.061f,.84f,2.085f,.188f,metal,.174f);
        Plate(t,-.25f,.257f,-.165f,.748f,1.986f,.064f,front?Aged:Iron,.139f);
        foreach(int sign in new[]{-1,1}){
            Pin(t,-.25f,.257f+sign*.865f,-.21f,.078f,.03f,metal);
            Plate(t,-.25f,.257f+sign*.865f,-.227f,.047f,.009f,.008f,Carbon);
        }
        lever=Node(t,V(-.25f,.746f,-.202f));
        Pin(lever,0,0,0,.548f,.095f,metal);
        Pin(lever,0,0,-.162f,.302f,.292f,metal);
        Plate(lever,.525f,0,-.359f,1.304f,.197f,.212f,metal,.092f);
        Plate(lever,.623f,0,-.467f,.889f,.083f,.012f,front?"503021":Carbon);
        Fitting(t,lockKey,-.25f);
    }
    void KeyBlade(Transform item,string part){
        string c=part=="계단 열쇠"?Chrome:Brass;
        // Local +Z is the insertion axis. The tip starts at the origin.
        Pin(item,0,0,-.426f,.093f,.852f,c);
        for(int i=0;i<5;i++){
            Plate(item,0,-.059f-i%2*.012f,-.052f-.072f*i,.058f,.1f+.026f*(i%2),.064f,c,.008f);
        }
        Pin(item,0,0,-.53f,.16f,.053f,c);
        Pin(item,0,0,-.76f,.135f,.08f,Aged);
        var bow=Node(item,V(0,0,-1.02f));
        for(int j=0;j<24;j++){
            float a=Mathf.PI*j/12;
            Plate(bow,0,.225f*Mathf.Sin(a),.206f*Mathf.Cos(a),.078f,.094f,.071f,c,.026f).localEulerAngles=V(90-15*j,0,0);
        }
        if(part=="새 부리 열쇠"){
            Plate(bow,0,0,-.246f,.11f,.157f,.192f,Aged);
            Pin(bow,0,0,-.332f,.097f,.07f,Jade);
        }else if(part=="현관 열쇠"){
            Plate(bow,0,0,-.04f,.097f,.39f,.22f,"8b3026");
            Plate(bow,0,0,-.164f,.133f,.292f,.052f,c);
        }
    }
    void ClockHousing(Transform t){
        Pin(t,0,.045f,.226f,2.823f,.725f,"614127");
        Pin(t,0,.045f,-.106f,2.705f,.113f,Brass);
        Pin(t,0,.045f,-.167f,2.554f,.074f,Iron);
        foreach(int side in new[]{-1,1}){
            Plate(t,side*.86f,-1.189f,.091f,.245f,.468f,.296f,Aged).localEulerAngles=V(0,0,side*27);
            var bell=Node(t,V(side*.87f,1.158f,.011f));
            bell.localEulerAngles=V(0,0,-side*32);
            var cap=Ball(bell,0,0,0,.888f,.507f,.628f,Brass);
            cap.GetComponent<Renderer>().sharedMaterial=Finish(Brass);
            Rod(bell,0,.269f,0,.116f,.096f,Dark);
            Plate(bell,0,-.021f,0,.945f,.066f,.676f,Aged);
        }
        for(int j=-5;j<=5;j++){
            float a=j*.215f;
            Plate(t,1.17f*Mathf.Sin(a),.04f+1.17f*Mathf.Cos(a),-.232f,.029f,j%2==0?.119f:.061f,.029f,Enamel).localEulerAngles=V(0,0,-a*Mathf.Rad2Deg);
        }
        Plate(t,0,.783f,-.231f,.42f,.042f,.028f,Brass).localEulerAngles=V(0,0,28);
        Pin(t,0,.783f,-.259f,.093f,.067f,Chrome);
    }
    void SafeHousing(Transform t){
        Plate(t,0,0,.18f,3.31f,2.802f,.575f,"35433e");
        Plate(t,0,0,-.09f,3.17f,2.651f,.102f,Carbon);
        Plate(t,0,0,-.158f,3.02f,2.51f,.153f,"425d54");
        foreach(float side in new[]{-1,1}){
            Plate(t,-1.53f,.81f*side,-.21f,.222f,.55f,.326f,Chrome);
            Pin(t,1.32f,.99f*side,-.251f,.111f,.049f,Brass);
        }
        var hand=Node(t,V(0,.836f,-.25f));
        Pin(hand,0,0,-.031f,.32f,.18f,Iron);
        for(int i=0;i<3;i++){
            var spoke=Node(hand,Vector3.zero);spoke.localEulerAngles=V(0,0,i*120);
            Plate(spoke,0,.181f,-.141f,.069f,.362f,.091f,Chrome);
        }
        Pin(hand,0,0,-.171f,.131f,.077f,Brass);
    }
    void Slot(Transform hole,string part){
        if(part=="황동 분침"||part=="세라믹 퓨즈"){
            Plate(hole,0,0,0,.36f,.779f,.102f,Chrome);
            Plate(hole,0,0,-.063f,.293f,.711f,.086f,Carbon);
            if(part=="황동 분침")Pin(hole,0,-.221f,-.153f,.099f,.134f,Brass);
            else foreach(int side in new[]{-1,1})Plate(hole,0,.221f*side,-.128f,.231f,.079f,.147f,Brass);
        }else if(part=="투광 필름"){
            Plate(hole,0,0,0,.807f,.81f,.062f,Chrome);
            Plate(hole,0,0,-.045f,.679f,.686f,.033f,Enamel);
        }else if(part=="배터리"){
            Plate(hole,0,0,0,.48f,.79f,.14f,Aged);
            Plate(hole,0,0,-.071f,.38f,.725f,.077f,Carbon);
            foreach(float sign in new[]{-1,1}){
                Plate(hole,0,sign*.33f,-.149f,.241f,.034f,.138f,Chrome);
                Stamp(hole,sign>0?"+":"－",-.333f,sign*.27f,-.147f,.143f,Enamel);
            }
        }else if(part=="띠"){
            foreach(int sign in new[]{-1,1}){
                Pin(hole,0,sign*.161f,0,.346f,.23f,Iron);
                Pin(hole,0,sign*.161f,-.026f,.24f,.268f,Brass);
                Pin(hole,0,sign*.161f,-.164f,.112f,.054f,Chrome);
            }
        }else if(part=="쇠발"){
            Plate(hole,0,0,0,.788f,.394f,.156f,Aged);
            Plate(hole,0,0,-.095f,.65f,.242f,.066f,Carbon);
            foreach(float sign in new[]{-1,1})Plate(hole,sign*.307f,0,-.159f,.06f,.346f,.16f,Chrome);
        }else{
            Pin(hole,0,0,0,.741f,.072f,Brass);Pin(hole,0,0,-.045f,.642f,.055f,Carbon);
            if(part.EndsWith("열쇠"))return;
            Pin(hole,0,0,-.087f,.213f,.097f,Iron);
            if(part=="회전륜")Pin(hole,0,0,-.148f,.091f,.262f,Chrome);
            else for(int i=0;i<8;i++){
                float a=i*Mathf.PI/4;
                Pin(hole,.251f*Mathf.Sin(a),.251f*Mathf.Cos(a),-.075f,.042f,.025f,Chrome);
            }
        }
    }
    Transform HeldPart(Transform parent,string part,Vector3 pos,bool loose){
        var obj=Node(parent,pos);
        if(part.EndsWith("열쇠"))KeyBlade(obj,part);
        else if(part=="초")Candle(obj);
        else{
            var geometry=Node(obj,Vector3.zero,180);
            Model(geometry,part);
            geometry.localScale=Vector3.one*(part=="배터리"?2.98f:2.61f);
            if(part=="배터리")geometry.localEulerAngles=V(0,160,0);
            if(part=="쇠발")geometry.localEulerAngles=V(0,180,-52);
        }
        if(loose)Highlight(obj);
        return obj;
    }
    void Candle(Transform t){
        var wax=Rod(t,0,0,0,.526f,1.036f,"f9e5c0");
        wax.GetComponent<Renderer>().sharedMaterial=Finish("f7e8c2");
        Rod(t,0,.521f,0,.476f,.031f,"efd8aa");
        Rod(t,0,.565f,0,.03f,.095f,Carbon);
    }
    void Heater(){
        var t=caseBody;
        Gallery(3);
        // Each group of wing spots has a matching socket on the other side.
        for(int row=0;row<4;row++){
            float x=1.41f-.162f*row,y=.658f-.302f*row;
            for(int side=-1;side<=1;side+=2){
                int count=side<0?Run.HeatCode[row]-47:r.wax>=0?Run.HeatCode[row]-47:row<r.heatInput.Length?r.heatInput[row]-47:0;
                Plate(t,x*side,y,-.183f,.481f,.229f,.043f,Dark);
                for(int i=0;i<count;i++)Disk(t,x*side+(i-(count-1)*.5f)*.129f,y,-.214f,.083f,.032f,"6ffd687");
            }
        }
        if(!r.used.Contains("세라믹 퓨즈")&&r.wax<0){
            Stamp(t,"온열 받침    /    전원",0,.841f,-.278f,.18f,Enamel);
            Fitting(t,"세라믹 퓨즈",0);return;
        }
        Plate(t,0,-.88f,0,2.27f,.479f,1.523f,"275452",.134f);
        Plate(t,0,-.641f,0,2.193f,.064f,1.438f,Chrome);
        Rod(t,0,-.576f,0,1.324f,.107f,Carbon);
        bool hot=r.wax>=0&&r.wax<3;
        Rod(t,0,-.519f,0,1.22f,.044f,hot?"6ff7632":Steel);
        Rod(t,0,-.47f,0,1.115f,.077f,"514339");
        if(hot)for(int i=0;i<24;i++){
            float angle=i*Mathf.PI/12;
            Plate(t,.57f*Mathf.Sin(angle),-.449f,.57f*Mathf.Cos(angle),.119f,.043f,.052f,"fa6527").localEulerAngles=V(0,15*i,0);
        }
        Pin(t,-.82f,-.861f,-.772f,.134f,.034f,hot?"f25328":Iron);
        foreach(float side in new[]{-1,1})Plate(t,.8f*side,-1.155f,0,.28f,.13f,1.06f,Carbon);
        if(r.wax<0&&!r.used.Contains("초")){
            Fitting(t,"초",0);return;
        }
        if(r.wax<0){
            Candle(Node(t,V(0,.096f,-.366f)));
            for(int j=0;j<3;j++){
                int level=j;
                Keycap(t,(j-1)*.544f,-.871f,.496f,new[]{"●","●●","●●●"}[j],()=>{
                    if(!r.HeatStep(level))Reject();else PuzzleFx(r.wax<0?"remote":"match",r.wax<0?.88f+level*.1f:1);
                    rebuild=true;
                },false,-.802f);
            }
            return;
        }
        spilledWax=Rod(t,0,-.412f,0,.976f,.052f,"edddbb");
        if(r.wax<3){
            waxModel=Node(t,V(0,-.399f,-.366f));Candle(Node(waxModel,V(0,.52f,0)));
        }
        if(r.bag.Contains("태엽축")||r.used.Contains("태엽축")||r.drops.Exists(d=>d.item=="태엽축"))return;
        waxSpindle=HeldPart(t,"태엽축",V(0,-.062f,-.366f),false);
        if(r.wax>=3){
            Highlight(waxSpindle);
            Touch(waxSpindle,.72f,.92f,-.2f,_=>{Collect("태엽축");Show("");});
        }
    }
    void InsertMotion(float age){
        bool key=movingPart.EndsWith("열쇠");
        float align=Ease(0,.377f,age),slide=Ease(.335f,.63f,age),turn=Ease(.61f,.83f,age);
        var start=loosePosition;
        var before=socketPosition-Vector3.forward*(key?.664f:.48f);
        if(movingPart=="초")before=socketPosition+Vector3.up*.414f;
        inserting.localPosition=Vector3.Lerp(Vector3.Lerp(start,before,align),socketPosition,slide);
        inserting.localRotation=Quaternion.Slerp(Quaternion.Euler(insertAngle),PartPose(movingPart),align);
        if(key){
            inserting.localRotation*=Quaternion.Euler(0,0,82*turn);
            keyTurn.localEulerAngles=V(0,0,82*turn);
            if(lever)lever.localEulerAngles=V(0,0,-26*Ease(.79f,1.04f,age));
        }
    }
    Quaternion PartPose(string part){
        if(part=="태엽축")return Quaternion.Euler(-90,0,0);
        if(part=="띠")return Quaternion.Euler(-30,0,-13);
        return Quaternion.identity;
    }
}
