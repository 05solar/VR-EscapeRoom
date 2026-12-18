using UnityEngine;
public partial class Spring {
    Material shade;
    void Shade(Transform t,float width,float depth){
        if(!shade)shade=new Material(Resources.Load<Shader>("Shade"));
        var obj=Shape(t,V(0,.004f,0),V(width+.73f,depth+.7f,1),Black,PrimitiveType.Quad,false);
        obj.localEulerAngles=V(90,0,0);obj.GetComponent<Renderer>().sharedMaterial=shade;
    }
    void KitchenFittings(Transform west,Transform north){
        void Upper(int index,float x,float z,float yaw,float width){
            var a=PropAt("upperKitchen"+index,"",x,1.54f,z,yaw,84);
            var t=a.transform;
            Cabinet(a,V(width,.95f,.373f),0,0,true);
            Volume(t,V(0,.39f,-.12f),V(width,.77f,.113f));

            // Four storage bays flank the recessed centre handles.
            foreach(float fraction in new[]{-.395f,-.207f,.207f,.395f}){
                float offset=fraction*width;
                Art(t,"ceramic-cereal-bowl",V(offset,.377f,0),V(.183f,.082f,.183f));
                for(int i=0;i<3;i++)
                    Art(t,"white-porcelain-dinner-plate",V(offset,.057f+i*.013f,0),V(.202f,.022f,.202f));
            }
            B(t,0,.001f,.113f,width-.09f,.025f,.04f,Steel);
            B(t,0,-.013f,.113f,width-.12f,.006f,.024f,Lamp);
        }
        Upper(0,3.79f,9.414f,90,1.21f);
        Upper(1,3.79f,10.644f,90,1.21f);
        Upper(2,6.53f,11.737f,180,1.42f);
        Art(west,"countertop-microwave-oven",V(.818f,.901f,-.033f),V(.594f,.36f,.469f));
        Art(west,"drip-coffee-maker",V(-.077f,.901f,-.071f),V(.303f,.371f,.322f),-6);
        Art(west,"electric-kettle",V(-.504f,.901f,-.036f),V(.193f,.294f,.26f),38);
        Art(north,"stainless-steel-kitchen-sink",V(1.24f,.718f,0),V(.919f,.638f,.536f));
        Art(north,"enameled-dutch-oven",V(-1.968f,.992f,0),V(.392f,.207f,.299f),-12);
        // Extractor with a recessed filter, task lights and a flue to the ceiling.
        var hood=Node(world,V(7.89f,1.81f,11.633f),180);
        B(hood,0,.435f,-.115f,.421f,.81f,.357f,Steel);
        B(hood,0,.108f,-.033f,.877f,.12f,.505f,"434b4e");
        B(hood,0,.039f,0,1.086f,.085f,.594f,Steel);
        B(hood,0,-.006f,0,.863f,.015f,.33f,Dark);
        for(int j=-6;j<=6;j++)B(hood,j*.064f,-.015f,0,.021f,.008f,.318f,Steel);
        foreach(int k in new[]{-1,1})Rod(hood,k*.399f,-.006f,.215f,.076f,.016f,Lamp);
        for(int j=0;j<4;j++)B(hood,.222f+j*.047f,.04f,.3f,.035f,.025f,.014f,j==0?Lamp:Black);

        var island=PropAt("kitchenIsland","",5.54f,0,9.93f,-90,105);
        var cart=island.transform;
        Shade(cart,1.14f,.62f);Volume(cart,V(0,.437f,0),V(1.14f,.874f,.62f));
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
            B(cart,i*.483f,.42f,j*.237f,.064f,.84f,.064f,Dark);
            B(cart,i*.483f,.046f,j*.237f,.068f,.075f,.068f,Steel);
        }
        foreach(float y in new[]{.156f,.517f})B(cart,0,y,0,1.014f,.043f,.519f,Wood);
        B(cart,0,.769f,0,1.02f,.12f,.52f,Dark);
        B(cart,0,.856f,0,1.14f,.065f,.62f,Oak);
        Art(cart,"hardwood-cutting-board",V(-.166f,.889f,0),V(.507f,.038f,.293f),8);
        Art(cart,"ceramic-cereal-bowl",V(.299f,.889f,-.033f),V(.213f,.092f,.213f));
        Art(cart,"enameled-dutch-oven",V(.18f,.178f,0),V(.424f,.235f,.338f));
        for(int i=0;i<4;i++)Art(cart,"white-porcelain-dinner-plate",V(-.208f,.539f+.015f*i,0),V(.3f,.031f,.3f));
    }
    void Dressing(){
        var t=props["coffee"].transform;
        foreach(int k in new[]{-1,1}){
            Rod(t,k*.48f,.522f,.02f,.172f,.016f,Dark);Rod(t,k*.48f,.533f,.02f,.145f,.008f,Oak);
        }
        B(t,.24f,.525f,-.22f,.25f,.025f,.29f,Green).localEulerAngles=V(0,17,0);
        var kitchen=props["prep"].transform;
        B(kitchen,-1.73f,.927f,0,1,.053f,.58f,Black);
        foreach(int k in new[]{-1,1}){
            Rod(kitchen,-1.73f+k*.238f,.965f,0,.35f,.026f,Steel);
            Rod(kitchen,-1.73f+k*.238f,.984f,0,.31f,.014f,Black);
        }
        var dining=props["dining"].transform;
        for(int i=-1;i<=1;i+=2){
            Rod(dining,i*.233f,.797f,-.19f,.331f,.034f,Cream);Rod(dining,i*.233f,.82f,-.19f,.256f,.017f,White);
            B(dining,i*.21f,.803f,-.466f,.026f,.03f,.227f,Steel).localEulerAngles=V(0,90,0);
        }
        var canvasFrame=PropAt("print","정원 사진",2.35f,1.57f,4.91f,180,0,Glass).transform;
        B(canvasFrame,0,0,0,.89f,.69f,.046f,Dark,true);B(canvasFrame,0,0,.03f,.81f,.61f,.02f,Cream);
        B(canvasFrame,0,0,.046f,.74f,.54f,.012f,Green);
        Disk(canvasFrame,.17f,.081f,.061f,.247f,.01f,"f2ba6e");
        for(int j=-1;j<=1;j++){
            Ball(canvasFrame,j*.19f,-.191f,.071f,.295f,.118f,.02f,Black);
            foreach(int k in new[]{-1,1})Ball(canvasFrame,j*.11f+k*.032f,j*.041f,.085f,.082f,.021f,.01f,Black).localEulerAngles=V(0,0,k*22);
        }
        B(world,1.6f,.005f,-1,2.92f,.01f,1.98f,Oak);
        foreach(int k in new[]{-1,1})B(world,1.6f+k*1.31f,1.24f,-1.57f,.12f,2.48f,.12f,Wood);
        for(int k=0;k<3;k++){
            B(world,1.6f+.097f*k,.019f,-.88f,.026f,.013f,1.7f,Dark);
            B(world,5,-2.79f,9.51f+.097f*k,1.86f,.012f,.023f,Dark);
        }
        B(world,2,-.21f,-6,18,.28f,9,"536747");
        for(int j=-2;j<=2;j++)Art(world,"old-oak-tree",V(1+3*j,-.35f,-9),V(0,7,0),j*63);
        for(int j=0;j<7;j++){
            Art(world,j%2==0?"birch-tree-cluster":"tall-green-pine-tree",V(j*3-6,j%2==0?-1.34f:-.21f,-5-j%3),V(0,8+j%3,0),j*32);
        }
        for(int i=0;i<12;i++)B(world,3.89f,-2.8f+i*.21f,9.68f+i*.25f,1.48f,.22f,.27f,Steel);
        foreach(var a in props.Values)if(a.p>0&&a.home.y<.01f||a.id=="lift")Shade(a.transform,1.23f,.56f);
    }
}
