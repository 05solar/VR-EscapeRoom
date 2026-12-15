using System.Collections.Generic;
using UnityEngine;
public partial class Spring {
    BoneWeight VillainWeight(Vector3 v,int role){
        float y=v.y,x=Mathf.Abs(v.x);
        int j=v.x<0?0:3;
        if(y>.805f)return Blend(2,4,Ease(.826f,.895f,y));
        float sleeve=(role==-3?.137f:.12f)-.018f*Ease(.55f,.76f,y);
        if(x>sleeve&&y>.39f&&y<.806f){
            if(y<.56f)return Blend(7+j,6+j,Ease(.478f,.55f,y));
            if(y<.7f)return Blend(6+j,5+j,Ease(.60f,.67f,y));
            return Blend(5+j,2,Ease(.71f,.80f,y));
        }
        if(y>.54f)return Blend(1,2,Ease(.545f,.7f,y));
        if(y>.405f)return Blend(0,1,Ease(.462f,.55f,y));
        if(y>.225f)return Blend(11+j,0,Ease(.225f,.405f,y));
        if(y<.11f)return Blend(13+j,12+j,Ease(.04f,.10f,y));
        return Blend(12+j,11+j,Ease(.205f,.28f,y));
    }
    void DressVillain(Actor a,Matrix4x4[] bind){
        var source=Art(a.transform,"black-hooded-cloak",Vector3.zero,Vector3.one);
        var cloth=source.GetComponent<MeshRenderer>();cloth.enabled=false;
        string key="cloak"+a.role;
        if(!skinned.TryGetValue(key,out var mesh)){
            mesh=Instantiate(source.GetComponent<MeshFilter>().sharedMesh);
            float h=mesh.bounds.size.y;
            var p=mesh.vertices;var w=new BoneWeight[p.Length];
            for(int i=0;i<p.Length;i++){
                var u=p[i]/h;
                float y=u.y;
                float width=Mathf.Lerp(.155f,.121f,Ease(.07f,.86f,y));
                float taper=Mathf.Lerp(.23f,.142f,y)+.116f*(1-Ease(.06f,.11f,y));
                float s=Mathf.Clamp(u.x/taper,-1,1);
                u.x=s*width;
                u.z=-.155f+.072f*y+.045f*s*s+u.z*.41f-.047f*(1-y);
                u.y=Mathf.Lerp(a.role==-2?.26f:.14f,.845f,y);
                p[i]=u*a.height;
                w[i]=u.y>.54f?Blend(1,2,Ease(.54f,.72f,u.y)):Blend(0,1,Ease(.46f,.54f,u.y));
            }
            mesh.vertices=p;mesh.boneWeights=w;mesh.bindposes=bind;
            mesh.RecalculateBounds();mesh.RecalculateNormals();mesh.RecalculateTangents();
            skinned[key]=mesh;
        }
        var skin=Node(a.transform,Vector3.zero).gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=mesh;skin.bones=a.bone;skin.rootBone=a.bone[0];skin.sharedMaterial=cloth.sharedMaterial;
        skin.updateWhenOffscreen=true;
        Destroy(source.gameObject);
        var hood=Node(a.bone[4],V(0,.05f*a.height,.011f*a.height));
        hood.localScale=Vector3.one*a.height*(a.role==-2?1.1f:1);
        hood.gameObject.AddComponent<MeshFilter>().sharedMesh=Hood();
        hood.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat("202328");
    }
    // Continuous curved opening. The hem turns under at the front to hide the cut edge.
    Mesh hoodMesh;
    Mesh Hood(){
        if(hoodMesh)return hoodMesh;
        var rings=new[]{
            V(.062f,.093f,.046f),V(.061f,.096f,.064f),V(.065f,.101f,.073f),
            V(.068f,.103f,.071f),V(.071f,.107f,.06f),V(.079f,.115f,.026f),
            V(.083f,.119f,-.026f),V(.072f,.112f,-.065f),V(.044f,.08f,-.089f),
            V(.021f,.047f,-.097f),V(.001f,.001f,-.105f)
        };
        const int n=48;
        var vertices=new Vector3[n*rings.Length];var uv=new Vector2[vertices.Length];var faces=new List<int>();
        for(int r=0;r<rings.Length;r++)for(int i=0;i<n;i++){
            var ring=rings[r];
            float ang=i*Mathf.PI*2/n,c=Mathf.Cos(ang),s=Mathf.Sin(ang);
            float fold=.003f*Mathf.Cos(9*ang+r*.19f)*Ease(2,7,r);
            int j=r*n+i;
            vertices[j]=V(c*(ring.x+fold)*(1-.14f*s),s*(ring.y+fold),ring.z+s*(.021f-.018f*Ease(4,9,r)));
            uv[j]=new Vector2((float)i/n,r*.1f);
            if(r==0)continue;
            int k=r*n+(i+1)%n;
            faces.AddRange(new[]{j-n,j,k,k,k-n,j-n});
        }
        hoodMesh=new Mesh{name="Folded hood",vertices=vertices,uv=uv,triangles=faces.ToArray()};
        hoodMesh.RecalculateNormals();hoodMesh.RecalculateTangents();
        return hoodMesh;
    }
    // Bend the elbow toward the pole while keeping both bone lengths fixed.
    void ReachPoint(Actor a,int j,Vector3 destination,Vector3 pole,float amount){
        if(amount<=0)return;
        int index=5+3*j;
        var arm=a.bone[index];var fore=a.bone[index+1];var wrist=a.bone[index+2];
        var delta=Vector3.Lerp(wrist.position,destination,amount)-arm.position;
        float l1=Vector3.Distance(fore.position,arm.position),l2=Vector3.Distance(wrist.position,fore.position);
        float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(l1-l2)+.002f,l1+l2-.002f);
        float x=(d*d+l1*l1-l2*l2)/(2*d);
        var axis=delta.normalized;
        var elbow=axis*x+Vector3.ProjectOnPlane(pole,axis).normalized*Mathf.Sqrt(Mathf.Max(0,l1*l1-x*x));
        arm.rotation=Quaternion.FromToRotation(fore.position-arm.position,elbow)*arm.rotation;
        fore.rotation=Quaternion.FromToRotation(wrist.position-fore.position,arm.position+axis*d-fore.position)*fore.rotation;
    }
}
