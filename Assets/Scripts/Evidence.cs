using UnityEngine;

public partial class Spring {
    string exhibit;
    int photoIndex;
    static readonly int[] Apertures={0,2,7,9,14};
    static readonly string[] Badges={"17","42","09","63","28"};
    static readonly string[] Arrivals={"00:15","21:40","05:20","19:10","23:35"};
    void InstallRecords(){
        void Board(string id,string label,float x,float y,float z,float yaw){
            var t=PropAt(id,label,x,y,z,yaw).transform;
            B(t,0,0,0,.854f,.591f,.043f,Dark,true);
            B(t,0,0,.027f,.806f,.553f,.019f,"d2c59d");
            B(t,0,.179f,.042f,.769f,.122f,.013f,Green);
            Ink(t,label,0,.18f,.051f,.059f,White);
            for(int j=0;j<4;j++){
                B(t,0,.057f-.078f*j,.044f,.722f,.008f,.006f,"8a7858");
                for(int k=-1;k<=1;k++)B(t,.217f*k,.087f-.078f*j,.043f,.115f,.013f,.007f,j==2?Red:Green);
            }
        }
        Board("shift","야간 근무표",1.26f,1.57f,4.91f,180);
        Board("sample","검체표",5.18f,1.52f,7.09f,0);
        Board("drum","세탁기 배치표",9.97f,1.574f,11.91f,180);
        Board("map","수로 도면",9.93f,4.636f,.093f,0);
        Item("세라믹 퓨즈",9.91f,1.17f,11.25f,"washer",1.01f);
    }
    void Register(Transform t,string title,string footer){
        Plate(t,0,0,.091f,3.832f,2.91f,.18f,"634936");
        Plate(t,0,0,-.024f,3.681f,2.764f,.066f,"e3d5af");
        Plate(t,0,1.087f,-.074f,3.56f,.451f,.044f,"20453f");
        Stamp(t,title,0,1.087f,-.109f,.205f,Enamel);
        Plate(t,0,-.906f,-.081f,3.325f,.017f,.012f,Aged);
        Stamp(t,footer,0,-1.132f,-.096f,.154f,"502e23");
        foreach(int side in new[]{-1,1})Pin(t,side*1.615f,1.087f,-.116f,.067f,.026f,Brass);
    }
    void EvidenceView(){
        var t=caseBody;
        switch(exhibit){
            case "shift":
                Register(t,"야간 근무표  /  시연용","근무 시간     18:00  -  다음 날 06:00");
                for(int j=0;j<5;j++){
                    float x=(j-2)*.663f;
                    Plate(t,x,0,-.079f,.611f,1.311f,.044f,"c4b794");
                    Pin(t,x,.493f,-.128f,.078f,.048f,Iron);
                    Stamp(t,"사번",x,.281f,-.121f,.115f,Aged);
                    Stamp(t,Badges[j],x,.023f,-.124f,.261f,Iron);
                    Stamp(t,Arrivals[j],x,-.381f,-.118f,.156f,"6d2820");
                }
                break;
            case "sample":
                Register(t,"검체표     /     단위 g","총중량은 빈 잔과 검체의 무게를 합한 값이다.");
                string[,] rows={{"규격","소형","중형","대형"},{"빈 잔","4","6","3"},{"총중량","9","8","7"}};
                for(int i=0;i<3;i++)for(int j=0;j<4;j++){
                    float y=.51f-i*.519f,x=(j-1.5f)*.827f;
                    Plate(t,x,y,-.082f,.802f,.489f,.038f,i==0||j==0?"926238":"cabd9d");
                    Stamp(t,rows[i,j],x,y,-.109f,.178f,i==0||j==0?Enamel:Iron);
                }
                break;
            case "drum":
                Register(t,"세탁기 배치표","윗줄   회전륜      /      아랫줄   운반 띠");
                for(int i=0;i<6;i++){
                    float x=(i-2.5f)*.56f;
                    Stamp(t,(i+1).ToString(),x,.606f,-.114f,.168f,Iron);
                    Plate(t,x,.174f,-.086f,.504f,.471f,.04f,"314c52");
                    Stamp(t,Legend(5,"012102"[i]-48),x,.178f,-.126f,.228f,Enamel);
                    Plate(t,x,-.414f,-.083f,.51f,.496f,.043f,"bfae88");
                    Stamp(t,Legend(6,"021210"[i]-48),x,-.413f,-.129f,.134f,Iron);
                }
                break;
            case "map":
                Register(t,"다락 수로 도면","수로 네 구간을 거쳐야 한다. 우회로는 폐쇄했다.");
                foreach(int side in new[]{-1,1}){
                    Pin(t,side*1.191f,0,-.104f,.823f,.075f,side<0?"346968":"803b2c");
                    Stamp(t,side<0?"31":"62",side*1.191f,0,-.16f,.281f,Enamel);
                    Stamp(t,side<0?"시작":"종점",side*1.191f,.581f,-.124f,.154f,Iron);
                }
                for(int j=0;j<4;j++){
                    Plate(t,(j-1.5f)*.367f,0,-.107f,.338f,.16f,.104f,"6f8a89");
                    Stamp(t,"▶",(j-1.5f)*.367f,0,-.18f,.113f,Enamel);
                }
                break;
            case "towels":
                Register(t,"세탁물 인수대","수건 번호     /     황동 고리");
                for(int j=0;j<3;j++){
                    float x=(j-1)*1.112f;
                    Plate(t,x,0,-.121f,.95f,1.377f,.117f,j==1?"416560":"9b4333");
                    Stamp(t,new[]{"02","03","01"}[j],x,.33f,-.195f,.22f,Enamel);
                    int count=new[]{2,4,1}[j];
                    for(int n=0;n<count;n++){
                        float u=x+(n-(count-1)*.5f)*.213f;
                        Pin(t,u,-.334f,-.196f,.195f,.06f,Brass);
                        Pin(t,u,-.334f,-.235f,.098f,.023f,Carbon);
                    }
                }
                break;
            case "bench":
                Register(t,"벤치 사진     /     등받이 각인","작업대에서 본 방향");
                for(int i=0;i<9;i++){
                    float x=(i%3-1)*.821f,y=(1-i/3)*.504f;
                    Plate(t,x,y,-.085f,.787f,.484f,.04f,"443931");
                    Stamp(t,Legend(7,"120012201"[i]-48),x,y,-.128f,.169f,Enamel);
                }
                break;
            case "print":GardenSlide(t);break;
            case "films":LightTable(t);break;
        }
    }
    void GardenSlide(Transform t){
        int i=photoIndex;
        string year=new[]{"89","20","69","00","10"}[i];
        int scene="20101"[i]-48;
        Plate(t,0,.11f,0,3.414f,2.519f,.19f,"30251f");
        Plate(t,0,.11f,-.108f,3.246f,2.371f,.052f,Enamel);
        Plate(t,0,.273f,-.156f,2.978f,1.82f,.068f,"66868b");
        Pin(t,-.979f,.787f,-.204f,.396f,.045f,"edc37c");
        Plate(t,0,-.399f,-.21f,2.978f,.46f,.08f,"764830");
        if(scene==0){
            foreach(float x in new[]{-.65f,.65f}){
                Plate(t,x,.328f,-.26f,.098f,1.296f,.082f,Aged);
                Plate(t,x*.47f,.44f,-.269f,.035f,.91f,.034f,Enamel);
            }
            Plate(t,0,.94f,-.26f,1.676f,.102f,.075f,Iron);
            Plate(t,0,.011f,-.284f,.796f,.071f,.169f,"a3432a");
        }else if(scene==2){
            Plate(t,0,.066f,-.25f,.081f,.703f,.077f,Aged);
            for(int j=-1;j<=1;j++){
                var leaf=Pin(t,j*.208f,.529f-.212f*Mathf.Abs(j),-.31f,.376f,.071f,"385a36");
                leaf.localScale=Vector3.Scale(leaf.localScale,V(1,1,1.47f));
                leaf.localRotation=Quaternion.Euler(0,0,-42*j)*leaf.localRotation;
            }
        }
        Stamp(t,"필름   "+(i+1)+" / 5                  연도   "+year,0,-.851f,-.199f,.177f,Iron);
        Keycap(t,-.75f,-1.34f,1.3f,"◀",()=>{photoIndex=(i+4)%5;Fx("remote");rebuild=true;});
        Keycap(t,.75f,-1.34f,1.3f,"▶",()=>{photoIndex=(i+1)%5;Fx("remote");rebuild=true;});
    }
    void LightTable(Transform t){
        string film="투광 필름";
        if(!r.used.Contains(film)){
            Case(t,2.78f,2.42f,0,false);
            Stamp(t,"라이트박스",0,.862f,-.29f,.212f,Enamel);
            Fitting(t,film,0);return;
        }
        Plate(t,0,.097f,0,2.467f,2.437f,.222f,Iron);
        int turn=r.filterTurn;
        for(int pos=0;pos<16;pos++){
            int x=pos%4,y=pos/4;
            for(int j=0;j<turn;j++){int prev=x;x=3-y;y=prev;}
            float u=(x-1.5f)*.534f,v=.096f+(1.5f-y)*.534f;
            int order=System.Array.IndexOf(Apertures,pos);
            Plate(t,u,v,-.134f,.516f,.518f,.067f,order<0?"253b3b":"efce82");
            if(order<0)continue;
            Stamp(t,(order+1).ToString(),u-.169f,v+.143f,-.18f,.13f,Aged);
            Stamp(t,Legend(3,"0210120201020102"[y*4+x]-48),u,v-.022f,-.183f,.222f,Iron);
        }
        for(int side=0;side<4;side++){
            float a=side*Mathf.PI*.5f;
            float x=1.54f*Mathf.Sin(a),y=.105f+1.366f*Mathf.Cos(a);
            Plate(t,x,y,-.156f,.516f,.302f,.08f,turn==side?White:Carbon);
            Stamp(t,new[]{"09","28","63","17"}[side],x,y,-.207f,.188f,turn==side?Carbon:Enamel);
        }
        Keycap(t,-1.641f,-.804f,.867f,"좌회전",()=>{r.filterTurn=(turn+3)%4;Fx("dial");rebuild=true;});
        Keycap(t,1.641f,-.804f,.867f,"우회전",()=>{r.filterTurn=(turn+1)%4;Fx("dial");rebuild=true;});
    }
}
