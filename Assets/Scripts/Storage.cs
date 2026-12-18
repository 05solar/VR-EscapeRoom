using UnityEngine;
using System.Collections.Generic;

public class Leaf:Prop {
    public Prop owner;
    public float angle,slide;
    public string title;
    public bool open;
}
public partial class Spring {
    readonly List<Leaf> leaves=new List<Leaf>();
    Leaf Hinge(Prop owner,Transform t,string id,string title,float slide,float angle=0,bool puzzleLock=false){
        var a=t.gameObject.AddComponent<Leaf>();a.owner=owner;a.title=title;a.id="open/"+world.name+"/"+owner.id+"/"+id;
        a.slide=slide;a.angle=angle;a.home=t.localPosition;a.hp=owner.hp;a.mat=owner.mat;
        if(puzzleLock)a.p=owner.p;
        leaves.Add(a);return a;
    }
    bool Locked(Leaf a){
        if(a.p==0)return false;
        string key=Run.Rewards[a.p];
        return !r.Done(a.p)||(!r.bag.Contains(key)&&!r.used.Contains(key)&&!r.drops.Exists(d=>d.item==key));
    }
    void RefreshLeaf(Leaf a,bool init){
        a.open=r.Has(a.id)^(a.p>0&&r.Done(a.p));
        a.label=Locked(a)?Run.Names[a.p]:a.title+(a.open?" 닫기":" 열기");
        if(init)Slide(a,1);
    }
    void Slide(Leaf a,float dt){
        float f=a.open?1:0;
        if(a.progress==f)return;
        a.progress=Mathf.MoveTowards(a.progress,f,dt*(a.angle==0?2.32f:1.88f));
        float k=Mathf.SmoothStep(0,1,a.progress);
        a.transform.localPosition=a.home+Vector3.forward*a.slide*k;
        a.transform.localRotation=Quaternion.Euler(0,a.angle*k,0);if(a.progress==f)dirtyShadows=true;
    }
    void Toggle(Leaf a){
        if(Locked(a)){OpenPuzzle(a.p);return;}
        if(!r.Mark(a.id))r.flags.Remove(a.id);
        RefreshLeaf(a,false);
        string kind=a.owner.id=="fridge"?"fridge":a.angle==0?"drawer":"cabinet";
        Fx(a.open?kind:kind+"Close",a.transform.position);
    }
    Transform Part(Transform parent,string name,object index,Vector3 scale,Vector3 at){
        var t=Art(parent,name+"@"+index,at,Vector3.one);t.localScale=scale;return t;
    }
    void Drawers(Prop a,Vector3 size,bool night=false,bool tall=false,Transform parent=null){
        var name=night?"painted_wooden_nightstand":tall?"drawer_cabinet":"vintage_wooden_drawer_01";
        var t=a.transform;
        if(parent)t=parent;
        var frame=Art(t,name+"@0",Vector3.zero,size);
        var scale=frame.localScale;
        int count=night?1:tall?4:6;
        for(int i=1;i<=count;i++){
            var drawer=Node(t,night?Vector3.Scale(scale,V(.0006f,.512f,.211f)):Vector3.zero);
            var model=Part(drawer,name,i,scale,Vector3.zero);
            var b=model.GetComponent<MeshFilter>().sharedMesh.bounds;
            var center=Vector3.Scale(b.center,scale);var span=Vector3.Scale(b.size,scale);
            center.z=size.z*.5f-drawer.localPosition.z+.006f;
            Volume(drawer,center,V(span.x,span.y+.009f,.088f));
            var inner=drawer.gameObject.AddComponent<BoxCollider>();inner.isTrigger=true;
            inner.size=V(span.x*.94f,span.y*.89f,size.z*.73f);
            inner.center=center-Vector3.forward*(size.z*.37f);
            bool locked=a.p>0&&i==2;
            var leaf=Hinge(a,drawer,"d"+i,a.p>0?"서랍장":"서랍",size.z*.65f,0,locked);
            if(parent)PantryFood(leaf,center,span);
            if(locked){
                var pad=a.panel=Node(drawer,V(center.x,center.y+span.y*.16f,center.z+.052f),180);
                pad.localScale=Vector3.one*.074f;
                LockCasting(pad,a.p,Run.Symbols[a.p]==null?2.134f:2.62f,-.491f);
                for(int k=-1;k<=1;k++)Plate(pad,k*.51f,-.45f,-.287f,.43f,.73f,.117f,Iron);
                Volume(pad,V(0,0,0),V(2.25f,2.52f,.56f));
            }
        }
    }
    Mesh upperCabinet;
    void Cabinet(Prop a,Vector3 size,float x,int index,bool wallMounted=false){
        const string key="modern_wooden_cabinet";
        var t=Node(a.transform,V(x,0,0));
        var body=Art(t,key+"@0",Vector3.zero,size);
        var scale=body.localScale;
        if(wallMounted){
            // Remove the base legs on the wall-mounted copy only.
            const float baseHeight=.13428f;
            var filter=body.GetComponent<MeshFilter>();
            if(!upperCabinet){
                upperCabinet=Instantiate(filter.sharedMesh);
                var vertices=upperCabinet.vertices;
                var triangles=upperCabinet.triangles;
                var keep=new List<int>();
                for(int i=0;i<triangles.Length;i+=3){
                    if(vertices[triangles[i]].y<baseHeight && vertices[triangles[i+1]].y<baseHeight && vertices[triangles[i+2]].y<baseHeight)continue;
                    for(int j=0;j<3;j++)keep.Add(triangles[i+j]);
                }
                upperCabinet.triangles=keep.ToArray();
            }
            filter.sharedMesh=upperCabinet;
            t.localPosition-=Vector3.up*(baseHeight*scale.y);
        }
        for(int i=1;i<=2;i++){
            float side=i==1?1:-1;
            var door=Node(t,Vector3.Scale(scale,V(side*1.19f,.164f,.23f)));
            var model=Part(door,key,i,scale,Vector3.zero);
            if(i==2)model.localEulerAngles=V(0,180,0);
            Hinge(a,door,index+"-"+i,"수납장",0,side*96);
            Volume(door,V(-side*.59f*scale.x,.238f*scale.y,.021f),V(1.18f*scale.x,.476f*scale.y,.08f));
        }
    }
    void Fridge(){
        var a=PropAt("fridge","",3.96f,0,8.21f,90,136,Steel);
        var t=a.transform;Shade(t,.91f,.75f);Volume(t,V(0,1,-.08f),V(.89f,2,.565f));
        B(t,0,1,-.313f,.89f,1.98f,.096f,"b7c5c4");
        foreach(int k in new[]{1,-1})B(t,k*.416f,1,-.048f,.056f,1.98f,.538f,White);
        foreach(float h in new[]{.049f,1.32f,1.963f})B(t,0,h,-.045f,.874f,.068f,.536f,White);
        for(int i=0;i<2;i++){
            float cy=i==0?.66f:1.66f,ht=i==0?1.30f:.662f;
            var door=Node(t,V(.432f,0,.22f));
            Part(door,"white-top-freezer-refrigerator",i,V(.89f/.8463f,2/1.911f,.73f/.8961f),-door.localPosition);
            Hinge(a,door,i.ToString(),i==0?"냉장실":"냉동실",0,105);
            Volume(door,V(-.432f,cy,.07f),V(.88f,ht,.15f));
            B(door,-.432f,cy,.012f,.855f,ht,.029f,"c7d2cf");
            B(door,-.432f,cy,-.003f,.754f,ht-.085f,.027f,White);
            for(int j=0;j<(i==0?3:1);j++){
                float y=cy-ht*.39f+j*.36f;
                B(door,-.432f,y,-.076f,.687f,.036f,.113f,"b5c6c8");
                B(door,-.432f,y+.052f,-.126f,.69f,.094f,.022f,White);
            }
        }
        for(int j=0;j<4;j++){
            float y=j==3?1.62f:.31f+.334f*j;
            B(t,0,y,-.093f,.764f,.024f,.35f,Glass);
            B(t,0,y,.082f,.768f,.034f,.026f,White);
        }
        StockFridge(t);
        B(t,.31f,1.15f,-.253f,.052f,.175f,.035f,Lamp);
    }
}
