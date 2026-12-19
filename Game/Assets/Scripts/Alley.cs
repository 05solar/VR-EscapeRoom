using UnityEngine;

public partial class Spring {
    const string Asphalt="393f49",Brick="9b6150",Bottles="84d7de",Shutter="67717d";
    const string NightMetal="313d49",Aqua="62fe9d2",Neon="6fff8db",Amber="6ffa849";
    const float Bay=4.45f,AlleyTrigger=9.85f,AmbushOffset=AlleyTrigger-1.9f;
    const float ShopZ=26.08f,FirstPole=4.8f,PoleGap=11.3f;
    Transform shopSign;
    Material storeGlow,sodiumGlow;
    void Glow(Transform t,Vector3 position,float w,float h,bool warm=false){
        if(!storeGlow){
            var shader=Resources.Load<Shader>("AlleyGlow");
            storeGlow=new Material(shader){color=new Color(.23f,.96f,.89f,.215f)};
            sodiumGlow=new Material(shader){color=new Color(1,.61f,.24f,.335f)};
        }
        var g=Shape(t,position,V(w,h,1),White,PrimitiveType.Quad,false);
        g.GetComponent<Renderer>().sharedMaterial=warm?sodiumGlow:storeGlow;
    }
    // Local +Z runs from the apartment threshold to the store in both scenes.
    void Alley(Transform street,bool doorstep){
        var block=Node(street,Vector3.zero);block.name="달빛 골목";
        Shader.SetGlobalVector("_AlleyLayout",new Vector4(ShopZ,FirstPole,PoleGap,AmbushOffset));
        B(block,0,-.085f,ShopZ*.5f,12,.16f,ShopZ+.02f,Asphalt,true);
        if(!doorstep){
            B(block,0,-.09f,-1.5f,12,.16f,3,Asphalt,true);
            B(block,0,4,-1.65f,12,8,.36f,Brick);
            B(block,0,1.1f,-1.44f,1.34f,2.2f,.09f,NightMetal);
            B(block,.5f,1,-1.35f,.06f,.28f,.06f,Steel);
            B(block,0,2.4f,-1.15f,2,.08f,.92f,NightMetal);
            B(block,0,2.34f,-1.22f,.54f,.035f,.16f,Neon);
        }
        // Fit the frontages around the full-width passage used by the ambush.
        float edge=0;
        for(int i=0;i<6;i++){
            float width=i<2?AmbushOffset/2:i==2?Bay:(ShopZ-AmbushOffset-Bay)/3;
            float z=edge+width*.5f;
            if(i==2)Passage(block,z);
            else Facade(block,3.34f,z,i,width);
            Facade(block,i==3||i==4?-5.65f:-3.92f,z,5+i,width);
            edge+=width;
        }
        for(int side=-1;side<=1;side+=2){
            float x=side==1?2.68f:-3.19f;
            B(block,x+side*.35f,.048f,ShopZ*.5f,.9f,.12f,ShopZ,"606060");
            for(int j=0;(j+1)*1.2f<=ShopZ;j++)B(block,x-side*.12f,.055f,.6f+j*1.2f,.18f,.136f,1.19f,"a4a9ac");
            B(block,x-side*.42f,.001f,ShopZ*.5f,.069f,.004f,ShopZ,"bfa060");
        }
        for(int i=0;1.59f+i*6.1f<ShopZ-1.5f;i++){
            float z=1.59f+i*6.1f,x=i%3==0?-.91f:1.74f;
            Rod(block,x,.002f,z,.669f,.012f,NightMetal);
            Rod(block,x,.01f,z,.625f,.008f,Shutter);
            Rod(block,x,.016f,z,.47f,.004f,NightMetal);
            for(int n=-3;n<=3;n++)B(block,x+n*.057f,.021f,z,.03f,.005f,.39f,"56606b");
        }
        int poles=1+Mathf.FloorToInt((ShopZ-FirstPole)/PoleGap);
        for(int i=0;i<poles;i++){
            float z=FirstPole+PoleGap*i;
            Rod(block,2.74f,3.83f,z,.185f,7.66f,"757976");
            for(int k=0;k<8;k++)Rod(block,2.74f,.28f+.134f*k,z,.197f,.134f,k%2==0?Black:Gold);
            B(block,2.16f,3.85f,z,1.23f,.065f,.068f,Steel);
            B(block,1.54f,3.79f,z,.74f,.13f,.36f,NightMetal);
            B(block,1.54f,3.719f,z,.68f,.021f,.311f,i%2==0?Lamp:Neon);
            Glow(block,V(1.54f,3.71f,z-.2f),3.5f,2.5f,i%2==0);
            B(block,2.74f,6.14f,z,1.43f,.09f,.12f,NightMetal);
            for(int j=-1;j<=1;j++){
                float x=2.74f+.57f*j;
                Rod(block,x,6.24f,z,.105f,.17f,Steel);
                Cable(block,V(x,6.32f,z),V(-3.71f,5.86f+.21f*j,z+.52f+.58f*j),.77f+.13f*j);
                if(i+1<poles)Cable(block,V(x,6.32f,z),V(x,6.32f,z+PoleGap),.55f+.07f*j);
            }
        }
        for(int j=0;j<4;j++){
            var box=Node(block,V(2.89f,.115f,AmbushOffset-2.23f+j*.49f),j*13);
            B(box,0,.22f,0,.52f,.44f,.41f,j%2==0?"977451":"c49c67");
            B(box,0,.22f,0,.11f,.445f,.418f,"cbad82");
            B(box,0,.23f,-.214f,.17f,.12f,.007f,Cream);
        }
        Store(block);
        ParkVan(street);
    }
    void Passage(Transform block,float z){
        var alley=Node(block,V(3.34f,0,z),-90);
        alley.name="동쪽 샛길";
        B(alley,0,.03f,-3.54f,Bay,.15f,7.16f,"606060");
        B(alley,0,3.5f,-7.08f,Bay,7,.24f,"3829080");
        foreach(int side in new[]{-1,1}){
            B(alley,side*2.26f,4,-3.56f,.19f,8,7.12f,Brick);
            Rod(alley,side*2.06f,3.55f,-.17f,.18f,7.1f,Steel);
            B(alley,side*1.9f,1.65f,-1.91f,.34f,3.3f,3.81f,"626561");
            B(alley,side*1.9f,3.28f,-1.91f,.46f,.13f,3.9f,NightMetal);
            B(alley,side*1.9f,1.09f,.028f,.29f,.135f,.04f,"78ac73");
        }
        B(alley,0,3.02f,-6.88f,1.7f,.1f,.1f,"6587776");
        for(int j=-1;j<=1;j++)Cable(alley,V(-2.24f,5.1f+j*.26f,0),V(2.24f,4.51f,-.43f*j),.64f);
    }
    void Cable(Transform parent,Vector3 a,Vector3 b,float sag){
        Vector3 last=a;
        for(int i=1;i<=8;i++){
            float u=i/8f;
            var next=Vector3.Lerp(a,b,u)-Vector3.up*(4*u*(1-u)*sag);
            var wire=Shape(parent,(last+next)*.5f,V(.019f,.019f,(next-last).magnitude+.01f),"161b21",PrimitiveType.Cube,false);
            wire.localRotation=Quaternion.LookRotation(next-last);
            last=next;
        }
    }
    void Facade(Transform root,float x,float z,int id,float width){
        var f=Node(root,V(x,0,z),x>0?-90:90);
        f.localScale=V(width/Bay,1,1);
        float h=8.7f+1.12f*(id%3);
        B(f,0,h/2,-1.32f,4.46f,h,2.64f,id%3==1?"3829080":Brick);
        B(f,0,.25f,.02f,4.45f,.5f,.1f,"626561");
        B(f,0,3.12f,.08f,4.45f,.15f,.23f,"757976");
        B(f,0,h,.06f,4.46f,.26f,.36f,NightMetal);
        Rod(f,1.92f,h*.5f,.13f,.093f,h,"787477");
        for(int k=0;k<4;k++)Rod(f,1.92f,.46f+1.95f*k,.13f,.116f,.08f,NightMetal);
        for(int i=0;i<4;i++){
            float px=i%2==0?-.96f:.99f,py=i<2?4.48f:7.36f;
            B(f,px,py,.048f,1.51f,1.55f,.112f,NightMetal);
            int tint=(id*3+i*7)%8;
            B(f,px,py,.108f,1.37f,1.4f,.017f,tint==0?"6eeb479":tint==5?"6779aa6":"18202c");
            B(f,px,py,.136f,.052f,1.45f,.065f,Steel);
            B(f,px,py-.758f,.148f,1.63f,.091f,.32f,"626561");
            if(tint==0)for(int k=0;k<5;k++)B(f,px,py+.11f*k,.129f,1.37f,.032f,.012f,"805338");
        }
        if(id%2==0){
            B(f,-.18f,1.37f,.07f,3.32f,2.63f,.16f,NightMetal);
            B(f,-.18f,1.37f,.16f,3.11f,2.49f,.055f,Shutter);
            B(f,-.18f,2.73f,.26f,3.53f,.23f,.59f,"4b5558");
            B(f,-.18f,.23f,.206f,3.11f,.085f,.054f,NightMetal);
        }else{
            B(f,-.81f,1.26f,.09f,1.47f,2.42f,.18f,NightMetal);
            B(f,-.86f,1.24f,.193f,1.22f,2.2f,.055f,"385050");
            B(f,-1.32f,1.13f,.259f,.054f,.34f,.081f,Steel);
            B(f,-.81f,2.61f,.32f,1.86f,.091f,.72f,NightMetal);
            B(f,-.81f,2.55f,.361f,.46f,.035f,.167f,"6ffc684");
            B(f,.84f,2.22f,.24f,1.11f,.68f,.45f,"bcc2bf");
            Disk(f,.94f,2.22f,.47f,.563f,.024f,NightMetal);
            for(int i=-4;i<=4;i++)B(f,.94f,2.22f+.056f*i,.49f,.57f,.019f,.024f,Steel);
            B(f,.54f,.962f,.112f,.42f,.53f,.26f,Steel);
            Rod(f,.54f,1.56f,.144f,.04f,.74f,Steel);
        }
    }
    void Store(Transform block){
        var s=Node(block,V(.63f,0,ShopZ),180);s.name="달빛24 편의점";
        B(s,0,4.92f,-1.8f,13,9.84f,3.51f,"3829080");
        B(s,0,1.56f,0,6.52f,3.12f,.14f,NightMetal);
        B(s,0,.081f,.72f,6.73f,.16f,1.52f,"4bac6bf");
        B(s,0,1.44f,.09f,6.23f,2.56f,.086f,"6e9fff5");
        for(int k=-2;k<=2;k++){
            if(k!=0)B(s,k*1.216f,1.22f,.212f,1.115f,1.84f,.09f,Bottles);
            B(s,k*1.216f,2.44f,.18f,.912f,.062f,.08f,Neon);
        }
        for(int j=-3;j<=3;j++)B(s,j*1.017f,1.42f,.32f,.053f,2.58f,.125f,NightMetal);
        B(s,0,.284f,.32f,6.24f,.24f,.14f,"33585f");
        B(s,0,2.28f,.322f,6.24f,.061f,.149f,Steel);
        B(s,0,.872f,.387f,6.24f,.13f,.029f,Aqua);
        for(int sign=-1;sign<=1;sign+=2){
            B(s,sign*.137f,1.21f,.429f,.049f,.54f,.07f,NightMetal);
            B(s,sign*2.58f,1.55f,.402f,.54f,.73f,.042f,sign==1?Amber:"6fe684e");
            Ink(s,sign==1?"1+1":"24H",sign*2.58f,1.55f,.432f,.224f,"ffffff");
            Rod(s,sign*2.46f,.49f,1.49f,.12f,.98f,NightMetal);
            Rod(s,sign*2.46f,.774f,1.49f,.129f,.177f,Amber);
        }
        shopSign=B(s,0,3.24f,.31f,6.83f,1.025f,.82f,"60d6372");
        B(s,0,3.691f,.728f,6.82f,.083f,.025f,Aqua);
        B(s,0,2.801f,.728f,6.82f,.065f,.025f,Amber);
        B(s,0,2.693f,.477f,6.72f,.049f,.67f,Neon);
        Disk(s,1.99f,3.236f,.737f,.563f,.025f,Amber);
        Disk(s,1.885f,3.313f,.754f,.467f,.025f,"60d6372");
        Ink(s,"달빛 24  편의점",-.236f,3.23f,.754f,.493f,"fffce1");
        Glow(s,V(0,3.26f,.78f),10.7f,3.8f);
        Glow(s,V(0,1.74f,.72f),10.5f,6.4f);
        for(int i=-2;i<=2;i++){
            B(s,i*1.95f,5.62f,.064f,1.34f,1.72f,.29f,NightMetal);
            B(s,i*1.95f,5.62f,.218f,1.22f,1.59f,.035f,i==-1?"69d8571":"141f31");
            B(s,i*1.95f,5.62f,.265f,.052f,1.6f,.06f,Black);
        }
        B(s,-1.86f,4.32f,.52f,.82f,1.13f,.34f,Aqua);
        B(s,-1.86f,4.32f,.71f,.73f,1.023f,.033f,"60d6372");
        Ink(s,"24",-1.86f,4.46f,.738f,.46f,"fffce1");
        Ink(s,"OPEN",-1.86f,4.029f,.738f,.194f,"ffca67");
    }
}
