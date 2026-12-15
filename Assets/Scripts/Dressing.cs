using UnityEngine;
public partial class Spring {
    Material shade;
    void Shade(Transform t,float width,float depth){
        if(!shade)shade=new Material(Resources.Load<Shader>("Shade"));
        var obj=Shape(t,V(0,.004f,0),V(width+.73f,depth+.7f,1),Black,PrimitiveType.Quad,false);
        obj.localEulerAngles=V(90,0,0);obj.GetComponent<Renderer>().sharedMaterial=shade;
    }
    void Dressing(){
        var t=props["coffee"].transform;
        foreach(int k in new[]{-1,1}){
            Rod(t,k*.48f,.522f,.02f,.172f,.016f,Dark);Rod(t,k*.48f,.533f,.02f,.145f,.008f,Oak);
        }
        B(t,.24f,.525f,-.22f,.25f,.025f,.29f,Green).localEulerAngles=V(0,17,0);
        var kitchen=props["prep"].transform;
        B(kitchen,1.24f,.915f,0,.84f,.03f,.54f,Steel);
        B(kitchen,1.24f,.934f,0,.76f,.018f,.48f,"465453");
        Rod(kitchen,1.24f,1.102f,-.247f,.045f,.39f,Steel);B(kitchen,1.24f,1.282f,-.145f,.045f,.046f,.25f,Steel);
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
        var canvasFrame=PropAt("print","",2.35f,1.57f,4.91f,180,35,Glass).transform;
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
