using System.IO;
using UnityEngine;
using System.Collections.Generic;

public class Actor:MonoBehaviour {
    public Transform[] hands=new Transform[2];
    public Transform[] bone=new Transform[17];
    public EasyRig easy;
    public float height;
    public int role;

}
public partial class Spring {
    class Track {
        public Quaternion[,] pose;
        public Vector3[] hip;
    }
    static readonly string[] villains={"man-in-trench-coat","woman-in-winter-coat","man-in-winter-coat"};
    readonly Track[] motion=new Track[3];
    readonly Vector3[] rest=new Vector3[17];
    readonly BoneWeight[][] weights=new BoneWeight[11][];
    readonly Color[] kit=new Color[12];
    readonly Dictionary<string,Mesh> skinned=new Dictionary<string,Mesh>();
    void ReadKit(){
        if(motion[0]!=null)return;
        using var br=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Art/athlete").bytes));
        float F()=>br.ReadSingle();
        Vector3 ReadV()=>V(F(),F(),F());
        for(int j=0;j<17;j++)rest[j]=ReadV();
        for(int c=0;c<3;c++){
            int count=br.ReadInt32();
            var m=motion[c]=new Track{pose=new Quaternion[count,17],hip=new Vector3[count]};
            for(int i=0;i<count;i++){
                for(int j=0;j<17;j++)m.pose[i,j]=new Quaternion(F(),F(),F(),F());
                m.hip[i]=ReadV();
            }
        }
        for(int i=0;i<12;i++){
            if(i<11){
                var w=weights[i]=new BoneWeight[br.ReadInt32()];
                for(int j=0;j<w.Length;j++){w[j].boneIndex0=(int)F();w[j].boneIndex1=(int)F();w[j].boneIndex2=(int)F();w[j].boneIndex3=(int)F();}
                for(int j=0;j<w.Length;j++){w[j].weight0=F();w[j].weight1=F();w[j].weight2=F();w[j].weight3=F();}
            }
            kit[i]=new Color(F(),F(),F());
        }
    }
    void BasePose(Actor a,float time,int clip=0){
        var b=a.bone;
        if(a.role==1){
            var m=motion[clip];
            float frame=(time*30)%(m.hip.Length-1);
            int j=(int)frame;float k=frame-j;
            for(int i=0;i<17;i++)if(i!=7&&i!=10)b[i].localRotation=Quaternion.Slerp(m.pose[j,i],m.pose[j+1,i],k);
            b[0].localPosition=Vector3.Lerp(m.hip[j],m.hip[j+1],k);
        }else{
            for(int i=0;i<17;i++)b[i].localRotation=Quaternion.identity;
            float phase=time*5.7f,step=clip==0?0:Mathf.Sin(phase);
            b[0].localPosition=(a.easy?a.easy.origin:V(0,a.height*.52f,0))+Vector3.up*(.024f*Mathf.Abs(step));
            b[2].localEulerAngles=V((a.role==3?9:0)+Mathf.Sin(time*2)*1.5f,5*step,0);
            b[4].localEulerAngles=V(a.role==3?5:0,-4*step,0);
            for(int i=0;i<2;i++){
                float s=step*(i==0?1:-1);
                b[11+3*i].localEulerAngles=V(22*s,0,0);
                b[12+3*i].localEulerAngles=V(25*Mathf.Max(0,-s),0,0);
                b[5+3*i].localEulerAngles=V(-15*s,0,0);
            }
            if(a.easy)a.easy.Drape(a);
        }
    }
    static BoneWeight Blend(int x,int y,float k){
        return new BoneWeight{boneIndex0=x,boneIndex1=y,weight0=1-k,weight1=k};
    }
    BoneWeight WeightAt(Vector3 v,int role){
        float y=v.y,x=Mathf.Abs(v.x);int side=v.x<0?0:3;
        if(y>.815f)return Blend(2,4,Ease(.815f,.89f,y));
        if((role==2||role==3)&&y>.518f&&y<.815f){
            // The scanned shirts share vertices along the underarm. Fade the sleeve
            // into the torso there so raising the forearm cannot pull the whole shirt.
            float edge=role==3?.102f:Mathf.Lerp(.116f,.098f,Ease(.54f,.721f,y));
            float sleeve=Ease(edge-.015f,edge+.017f,x)*(1-Ease(.737f,.808f,y));
            float elbow=Ease(.589f,.689f,y);
            var w=Blend(6+side,5+side,elbow);
            w.weight0*=sleeve;w.weight1*=sleeve;
            w.boneIndex2=2;w.weight2=(1-sleeve)*Ease(.545f,.69f,y);
            w.boneIndex3=1;w.weight3=1-sleeve-w.weight2;
            return w;
        }
        if(role>=0&&y>.406f&&x>.114f&&y<.80f){
            if(y<.548f)return Blend(7+side,6+side,Ease(.473f,.548f,y));
            if(y<.703f)return Blend(6+side,5+side,Ease(.584f,.704f,y));
            return Blend(5+side,2,Ease(.726f,.81f,y));
        }
        if(y>.545f)return Blend(1,2,Ease(.545f,.69f,y));
        if(y>.44f)return Blend(11+side,0,Ease(.44f,.53f,y));
        if(role<0)return Blend(0,11+side,.4f*(1-Ease(0,.46f,y)));
        if(y<.12f)return Blend(13+side,12+side,Ease(.025f,.1f,y));
        return Blend(12+side,11+side,Ease(.218f,.33f,y));
    }
    Transform ActorModel(Transform parent,Vector3 position,int role){
        if(role==0)return EasyModel(parent,position).transform;
        ReadKit();
        var root=Node(parent,position);
        Actor a=root.gameObject.AddComponent<Actor>();
        a.height=role<0?new[]{1.83f,1.72f,1.91f}[-role-1]:new[]{1.7f,1.885f,1.79f,1.78f}[role];a.role=role;
        int[] parents={-1,0,1,2,3,2,5,6,2,8,9,0,11,12,0,14,15};
        var b=a.bone;var bind=new Matrix4x4[17];
        for(int i=0;i<b.Length;i++){
            var p=i==0?root:b[parents[i]];
            Vector3 v=rest[i];
            if(role!=1){
                v*=a.height/1.885f;
                if(i==0)v=V(0,a.height*.52f,0);
                if(i==6||i==9)v=V(i==6?-.04f:.04f,-.27f,.01f);
                if(i==7||i==10)v=V(i==7?-.046f:.046f,-.24f,.03f);
                if(role<0){
                    float sign=i<8?-1:1;
                    if(i==5||i==8)v=V(sign*.112f,.086f,-.022f)*a.height;
                    if(i==6||i==9)v=V(sign*.02f,-.147f,.009f)*a.height;
                    if(i==7||i==10)v=V(sign*.019f,-.132f,.04f)*a.height;
                }
            }
            b[i]=Node(p,v);bind[i]=b[i].worldToLocalMatrix*root.localToWorldMatrix;
        }
        for(int i=0;i<(role==1?11:1);i++){
            string key=role==1?"athlete"+i:role<0?villains[-role-1]:cast[role];
            if(role==1&&(i==1||i==3||i==10))continue;
            var src=Art(root,role==2||role==3?key+"@body":key,Vector3.zero,Vector3.one);
            var filter=src.GetComponent<MeshFilter>();var renderer=src.GetComponent<MeshRenderer>();
            if(!skinned.TryGetValue(key,out Mesh mesh)){
                mesh=Instantiate(filter.sharedMesh);skinned.Add(key,mesh);
                if(role==1){
                    mesh.boneWeights=weights[i];
                    if(i==0){
                        var pts=mesh.vertices;var tris=mesh.triangles;var keep=new List<int>();
                        for(int j=0;j<tris.Length;j+=3){
                            var c=(pts[tris[j]]+pts[tris[j+1]]+pts[tris[j+2]])/3;
                            if(Mathf.Abs(c.x)>.557f||c.y>1.63f)continue;
                            keep.Add(tris[j]);keep.Add(tris[j+1]);keep.Add(tris[j+2]);
                        }
                        mesh.triangles=keep.ToArray();
                    }
                }
                else{
                    var points=mesh.vertices;var w=new BoneWeight[points.Length];float span=mesh.bounds.size.y;
                    for(int j=0;j<points.Length;j++){
                        var u=points[j]/span;float y=u.y;
                        if(role==3){u.x*=.87f+.1f*Ease(.79f,.9f,y);if(y<.638f&&y>.52f)u.x=Mathf.Clamp(u.x,-.087f,.087f);}
                        
                        if(role<0){
                            // The fitted robe replaces the outer coat. Retain the articulated body underneath.
                            u.z*=.78f-.25f*Ease(.675f,.761f,y);
                            if(y>.16f&&y<.81f)u.x*=.91f;
                        }
                        points[j]=u*a.height;w[j]=role<0?VillainWeight(u):WeightAt(u,role);
                    }
                    mesh.vertices=points;mesh.boneWeights=w;
                    if(role<0){
                        // Retain the body under the robe and original legs. The
                        // outer shoulders, sleeves and gloves use their own rig.
                        bool Covered(int index){
                            var v=points[index]/a.height;
                            return v.y<.39f||Mathf.Abs(v.x)<.101f;
                        }
                        var triangles=mesh.triangles;var hiddenAbove=.75f*a.height;var kept=new List<int>();
                        for(int j=0;j<triangles.Length;j+=3){
                            int x=triangles[j],y=triangles[j+1],z=triangles[j+2];
                            if(Mathf.Max(points[x].y,Mathf.Max(points[y].y,points[z].y))>hiddenAbove)continue;
                            if(!Covered(x)||!Covered(y)||!Covered(z))continue;
                            kept.Add(x);kept.Add(y);kept.Add(z);
                        }
                        mesh.triangles=kept.ToArray();
                    }
                    mesh.RecalculateBounds();
                }
                var local=mesh.vertices;
                if(role<0)for(int j=0;j<local.Length;j++)local[j]/=a.height;
                mesh.SetUVs(1,new List<Vector3>(local));mesh.bindposes=bind;
            }
            var skin=Node(root,Vector3.zero).gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;skin.bones=b;skin.rootBone=b[0];skin.sharedMaterial=renderer.sharedMaterial;
            skin.updateWhenOffscreen=true;
            renderer.enabled=false;Destroy(src.gameObject);
        }
        if(role==1){
            Part(b[4],cast[1],"head",Vector3.one*1.93f,V(0,-.037f,0));
            Rod(b[4],0,-.068f,0,.109f,.13f,"ce9478");Rod(b[3],0,.006f,0,.159f,.054f,"1c2d4e");
        }
        if(role>=0)for(int j=0;j<2;j++){
            int k=j==0?-1:1;
            var wrist=b[7+3*j];
            if(role!=1){
                Vector3 goal=role==2?V(k*.279f,.917f,.008f):V(k*.218f,.891f,-.008f);
                wrist.position=root.TransformPoint(goal);
                if(role==3){
                    var lower=Node(wrist,Vector3.zero);
                    lower.localEulerAngles=V(0,0,k*2);
                    Ball(lower,0,.108f,0,.083f,.267f,.084f,"c28d73");
                    Rod(lower,0,.219f,0,.117f,.074f,"566475");
                }
                if(role==2){
                    Rod(wrist,0,.014f,0,.095f,.046f,Cream);
                    Rod(wrist,0,.012f,0,.096f,.008f,Red);
                }
            }else{
                wrist.localRotation=Quaternion.Euler(0,0,k*38);
                Rod(wrist,0,.012f,0,.096f,.071f,"222f51");
                Rod(wrist,0,.023f,0,.097f,.01f,White);
            }
            var palm=Art(wrist,"human-hand-model",V(0,.037f,.003f),V(.103f,.212f,.084f));
            FitPalm(palm);a.hands[j]=palm;
            palm.localRotation=Quaternion.LookRotation(-k*Vector3.right,Vector3.down);palm.localScale=Vector3.Scale(palm.localScale,V(k,1,1));
        }
        if(role<0)DressVillain(a,bind);
        BasePose(a,0);
        return root;
    }
}
