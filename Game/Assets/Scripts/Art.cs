using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
    static readonly string[] cast={"schoolgirl-in-uniform","baseball-player-character","man-in-varsity-jacket","man-in-flannel-shirt"};
    void Surface(Material m,string name,Color tint,float size=0){
        string path="Art/"+name;
        m.SetTexture("_Base",Resources.Load<Texture2D>(path+"_Diffuse"));
        m.SetTexture("_Bump",Resources.Load<Texture2D>(path+"_nor_gl"));
        m.SetTexture("_Mask",Resources.Load<Texture2D>(path+(size==0?"_arm":"_Rough")));
        m.SetFloat("_Map",size==0?2:1);m.SetFloat("_Repeat",size>0?size:1);m.color=tint;
    }
    void FinishMaterial(Material m,string s){
        switch(s){
            case Asphalt:Surface(m,"concrete_floor_02",new Color(.43f,.51f,.58f),3.4f);m.SetFloat("_Kind",14);break;
            case Brick:m.SetFloat("_Kind",15);break;
            case Shutter:m.SetFloat("_Kind",16);break;
            case Bottles:m.SetFloat("_Kind",17);break;
            case "536747":Surface(m,"forest_floor",new Color(.71f,.84f,.86f),3.75f);break;
            case "a98b66":Surface(m,"leaf_scattered_gravel",new Color(.97f,1.07f,1.17f),2.91f);break;
            case "3829080":Surface(m,"worn_plaster_wall",new Color(.77f,.894f,.928f),2.95f);break;
            case "3e8dcc1":Surface(m,"plastered_wall_03",new Color(.746f,.831f,.867f),3);break;
            case "3c7b697":Surface(m,"grey_plaster_02",new Color(.92f,.994f,1.08f),2.5f);break;
            case "4ede6dd":Surface(m,"square_tiles_03",new Color(.535f,.689f,.759f),1.72f);break;
            case "4ebe1ca":Surface(m,"interior_tiles",new Color(.543f,.682f,.765f),1.85f);break;
            case "4526a75":Surface(m,"blue_floor_tiles_01",new Color(.63f,.78f,.94f),1.8f);break;
            case "4aeaa92":Surface(m,"floor_tiles_06",new Color(.84f,.972f,1.06f),2.45f);break;
            case "4bac6bf":Surface(m,"floor_tiles_06",new Color(.63f,.81f,.96f),2.45f);break;
            case "2885d43":case "2af8961":Surface(m,"wooden_floor_02",new Color(.756f,.777f,.934f),2.45f);break;
            case "2d0a77a":Surface(m,"rectangular_parquet",new Color(.78f,.989f,1.28f),2.45f);break;
            case "2765034":Surface(m,"wood_floor_worn",new Color(.94f,1.04f,1.29f),2.15f);break;
            case "626561":case "606060":Surface(m,"concrete_floor_02",new Color(.93f,1,1.1f),3.1f);break;
            case "757976":Surface(m,"brushed_concrete_03",new Color(.95f,1.05f,1.14f),3.1f);break;
            case Wood:Surface(m,"kitchen_wood",new Color(.916f,.828f,.807f),1.42f);break;
            case Oak:Surface(m,"kitchen_wood",new Color(1.035f,.999f,.957f),1.42f);break;
            case Dark:Surface(m,"dark_wood",new Color(.86f,1.13f,1.51f),1.72f);break;
        }
    }
    Transform Art(Transform parent,string key,Vector3 at,Vector3 size,float yaw=0){
        var t=Node(parent,at,yaw);t.name=key;
        if(!meshes.TryGetValue(key,out var mesh)){
            mesh=Resources.Load<Mesh>("Art/"+key);
            if(!mesh)throw new System.InvalidOperationException("Missing mesh "+key);
            meshes.Add(key,mesh);
        }
        var span=mesh.bounds.size;
        t.localScale=size.x==0?Vector3.one*(size.y/span.y):V(size.x/span.x,size.y/span.y,size.z/span.z);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        key=key.Split('@')[0];if(!mats.TryGetValue(key,out var m)){
            m=new Material(Resources.Load<Shader>("House")){enableInstancing=true};
            Surface(m,key,key=="CoffeeTable_01"?new Color(.97f,.65f,.58f):Color.white);if(key.StartsWith("athlete")){
                ReadKit();int index=int.Parse(key.Substring(7));m.color=kit[index];m.SetFloat("_Role",index==4?5:6);
                if(!m.GetTexture("_Base"))m.SetFloat("_Map",0);
            }else if(key==cast[0])m.SetFloat("_Role",1);
            else if(key==cast[2])m.SetFloat("_Role",3);
            else if(key==cast[3])m.SetFloat("_Role",4);
            else if(System.Array.IndexOf(villains,key)>=0)m.SetFloat("_Role",7+System.Array.IndexOf(villains,key));
            else if(key=="human-hand-model"||key=="hand-gripping-pose")m.color=new Color(.92f,.88f,.87f);
            mats.Add(key,m);
        }
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m;
        return t;
    }
    Transform Figure(Transform parent,Vector3 p,int h){
        return ActorModel(parent,p,h);
    }
    bool DressFurniture(Prop a,string style,string kind,float w,float h,float d){
        var t=a.transform;Vector3 dim=V(w,h,d);
        void PlaceModel(string key)=>Art(t,key,Vector3.zero,dim);
        if(kind=="bed")return true;
        if(kind=="chair"){Art(t,"dining_chair_02",Vector3.zero,V(w,h+.48f,d));return true;}
        switch(style){
            case "dining":Art(t,"dining_table",Vector3.zero,V(d,h,w),90);return true;
            case "coffee":PlaceModel("CoffeeTable_01");return true;
            case "benchWood":Art(t,"wooden-park-bench",Vector3.zero,V(w,1.01f,d));return true;
            case "prep":case "kitchenWest":{
                int n=style=="prep"?3:2;
                for(int i=0;i<n;i++){
                    float x=((i+.5f)/n-.5f)*w;
                    if(i==0){
                        Drawers(a,V(w/n,.85f,d),parent:Node(t,V(x,0,0)));
                    }else Cabinet(a,V(w/n,.85f,d),x,i);
                }
                if(style=="prep"){
                    // Leave a cutout inside the rim of the inset sink.
                    float edge=w*.5f+.02f;
                    void Slab(float a,float b,float z,float depth)=>B(t,(a+b)*.5f,h-.028f,z,b-a,.056f,depth,"757976");
                    Slab(-edge,.81f,0,d+.02f);
                    Slab(1.67f,edge,0,d+.02f);
                    foreach(int side in new[]{-1,1})Slab(.81f,1.67f,side*.298f,.114f);
                }else B(t,0,h-.028f,0,w+.04f,.056f,d+.02f,"757976");
                return true;
            }
            case "wardrobe":
                for(int k=0;k<2;k++)Cabinet(a,V(w*.5f,h,d),(k-.5f)*w*.5f,k);
                return true;
            case "tvBase":case "shelf":case "vanity":case "entry":Cabinet(a,dim,0,0);return true;
            case "console":Drawers(a,dim);return true;
            case "utilityShelf":PlaceModel("wooden_bookshelf_worn");return true;
            case "reading":PlaceModel("wooden-bookshelf");return true;

        }
        if(kind=="table"&&a.mat!=Steel){PlaceModel("dining_table");return true;}
        if(kind=="cab"){Drawers(a,dim,w<.7f);return true;}
        if(kind=="shelf"&&h<.65f){Cabinet(a,dim,0,0);return true;}
        return false;
    }
}
