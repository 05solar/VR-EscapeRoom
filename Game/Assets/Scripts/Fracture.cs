using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    class Piece {
        public Transform pivot;
        public Vector3 from,to;
        public Quaternion initial,rest;
        public float time,duration;
    }
    readonly List<Piece> falling=new List<Piece>();
    readonly List<Mesh> splits=new List<Mesh>();
    void ClearDamage(){
        falling.Clear();foreach(var m in splits)Destroy(m);splits.Clear();
    }
    void MarkImpact(Prop a,Vector3 point){
        var t=Node(a.transform,Vector3.zero);t.position=point;
        t.forward=(eye.position-point).normalized;
        var col=a.GetComponentInChildren<BoxCollider>();
        if(col&&a.p==0&&!a.door){
            var p=col.bounds.ClosestPoint(point);
            if(Vector3.Distance(point,p)<.01f)t.position=p;
        }
        for(int i=0;i<6;i++){
            var split=Node(t,Vector3.zero);split.localEulerAngles=V(0,0,i*61+r.Wound(a.id));
            float len=.045f+.026f*(i%3);
            B(split,0,len*.5f,.003f,.006f,len,.009f,Dark);
            B(split,.009f,len+.018f,.003f,.003f,.04f,.006f,Black).localEulerAngles=V(0,0,-26);
        }
        for(int i=0;i<7;i++){
            var splinter=B(world,point.x,point.y,point.z,.009f+i*.002f,.009f,.046f+i*.007f,a.mat=="cloth"?Green:i%2==0?Oak:Dark);
            DropPiece(splinter,i,false,true);
        }
    }
    void DamageStage(Prop a,bool smashed,bool init){
        float damage=(float)r.Wound(a.id)/r.Durability(a.id,a.hp);
        if(damage<=0&&!smashed)return;
        if(smashed){
            SpillFood(a);
            // Leave readable scraps beside the loose item, even on a restored save.
            foreach(var memo in a.GetComponentsInChildren<Prop>()){
                if(!memo.id.StartsWith("memo"))continue;
                var page=memo.transform;
                float side=Mathf.Sign(page.localPosition.x);
                var pos=a.home+a.transform.forward*.99f+a.transform.right*side*.39f;
                pos.y=(a.home.y>=3.1f?3.1f:a.home.y<0?-2.8f:0)+.045f;
                page.SetParent(world,true);
                page.SetPositionAndRotation(pos,a.transform.rotation*Quaternion.Euler(-90,0,side*12));
            }
            int serialNo=0;
            foreach(var mf in a.GetComponentsInChildren<MeshFilter>()){
                var render=mf.GetComponent<MeshRenderer>();
                if(!render||!render.enabled||render.sharedMaterial==shade||render.sharedMaterial==noteEdge||!mf.sharedMesh)continue;
                if(serialNo>85||render.bounds.size.magnitude<.054f)continue;
                var src=mf.sharedMesh;var span=render.bounds.size;
                if(span.magnitude<.49f||!src.isReadable||serialNo>54){
                    Fragment(mf,src,src.bounds.center,serialNo++,init);continue;
                }
                var vertices=src.vertices;var tris=src.triangles;var bounds=src.bounds;
                var sets=new List<int>[12];
                for(int j=0;j<tris.Length;j+=3){
                    var c=(vertices[tris[j]]+vertices[tris[j+1]]+vertices[tris[j+2]])/3;
                    float u=(c.x-bounds.min.x)/Mathf.Max(.001f,bounds.size.x)+.044f*Mathf.Sin(51*c.y+11*c.z);
                    int k=Mathf.Clamp((int)(3*u),0,2)+(c.y>bounds.center.y?3:0)+(c.z>bounds.center.z?6:0);
                    var ids=sets[k]??(sets[k]=new List<int>());
                    ids.Add(tris[j]);ids.Add(tris[j+1]);ids.Add(tris[j+2]);
                }
                var normals=src.normals;var uv=src.uv;var tangents=src.tangents;
                foreach(var set in sets){
                    if(set==null)continue;
                    var m=new Mesh();var map=new Dictionary<int,int>();var v=new List<Vector3>();
                    var n=new List<Vector3>();var tex=new List<Vector2>();var tan=new List<Vector4>();
                    for(int l=0;l<set.Count;l++){
                        int old=set[l];
                        if(!map.TryGetValue(old,out int id)){
                            map[old]=id=v.Count;v.Add(vertices[old]);if(normals.Length>old)n.Add(normals[old]);
                            tex.Add(uv.Length>old?uv[old]:Vector2.zero);
                            if(tangents.Length>old)tan.Add(tangents[old]);
                        }
                        set[l]=id;
                    }
                    if(v.Count>65535)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                    m.SetVertices(v);m.SetUVs(0,tex);m.SetTriangles(set,0);
                    if(n.Count==v.Count)m.SetNormals(n);else m.RecalculateNormals();
                    if(tan.Count==v.Count)m.SetTangents(tan);
                    splits.Add(m);Fragment(mf,m,m.bounds.center,serialNo++,init);
                }
            }
            dirtyShadows=true;a.gameObject.SetActive(false);return;
        }
        if(!a.crack){
            a.crack=Node(a.transform,Vector3.zero);
            foreach(var mf in a.GetComponentsInChildren<MeshFilter>()){
                if(mf.transform.parent!=a.transform||mf.GetComponent<Renderer>().sharedMaterial==shade)continue;
                mf.transform.SetParent(a.crack,true);
            }
        }
        float bend=Ease(.14f,.96f,damage);
        a.crack.localEulerAngles=V(2*bend,1.5f*bend,-4*bend);
        a.crack.localScale=V(1,1-.13f*bend,1);
        foreach(var l in leaves)if(l.owner==a){
            var mesh=l.GetComponentInChildren<MeshFilter>();
            if(!mesh)continue;
            float sign=l.id[l.id.Length-1]%2==0?1:-1;
            mesh.transform.localRotation=Quaternion.Euler(3*bend,l.angle<0?180:0,sign*6*bend);
            mesh.transform.localPosition=V(sign*.02f*bend,-.06f*bend,(.09f+sign*.055f)*bend);
        }
    }
    void Fragment(MeshFilter src,Mesh mesh,Vector3 center,int seed,bool instant){
        var t=Node(world,src.transform.TransformPoint(center));t.rotation=src.transform.rotation;
        var scale=src.transform.lossyScale;
        var child=Node(t,-Vector3.Scale(center,scale));child.localScale=scale;
        child.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        child.gameObject.AddComponent<MeshRenderer>().sharedMaterial=src.GetComponent<Renderer>().sharedMaterial;
        DropPiece(t,seed,instant,false);
    }
    void DropPiece(Transform t,int k,bool instant,bool chip){
        var from=t.position;
        float floor=from.y>3?3.1f:from.y<-.1f?-2.8f:0;
        float ground=floor+(chip?.012f:.042f+(k%6)*.014f);
        float range=chip?.31f:.13f+.054f*(k%7);
        var to=V(from.x+range*Mathf.Sin(15.7f*k+1.65f*k),ground,from.z+range*Mathf.Cos(k*17.35f));
        var q=Quaternion.Euler(k%2==0?84:9,k*137,7*Mathf.Sin(k))*t.rotation;
        var piece=new Piece{pivot=t,from=from,to=to,time=instant?2:-.016f*(k%8),duration=.19f+Mathf.Sqrt(2*Mathf.Abs(ground-from.y)/9.81f),initial=t.rotation,rest=q};
        if(instant)Fall(piece);else falling.Add(piece);
        if(chip)Destroy(t.gameObject,3.1f);
    }
    bool Fall(Piece p){
        if(!p.pivot)return true;
        float k=Mathf.Clamp01(p.time/p.duration);
        var pos=Vector3.Lerp(p.from,p.to,k);
        pos.y+=4.905f*p.duration*p.duration*k*(1-k);
        float bounce=Mathf.Clamp01((p.time-p.duration)/.29f);
        pos.y+=.084f*Mathf.Abs(Mathf.Sin(bounce*6.283f))*(1-bounce);
        p.pivot.SetPositionAndRotation(pos,Quaternion.Slerp(p.initial,p.rest,k));
        if(p.pivot.childCount>0)p.pivot.localScale=V(1,Mathf.Lerp(1,.16f,Ease(.6f,1,k)),1);
        // Compress along the floor normal after the first collision.
        if(k==1){
            var child=p.pivot.childCount>0?p.pivot.GetChild(0):null;
            if(child){
                var rot=p.pivot.rotation;p.pivot.rotation=Quaternion.identity;
                child.localPosition=rot*child.localPosition;child.localRotation=rot*child.localRotation;
                p.initial=p.rest=Quaternion.identity;
            }
        }
        return bounce>=1;
    }
    void UpdateDamage(float dt){
        for(int i=falling.Count-1;i>=0;i--){
            var piece=falling[i];piece.time+=dt;
            if(Fall(piece))falling.RemoveAt(i);
        }
    }
}
