using UnityEngine;
public partial class Spring {
    // The source scans have single triangles spanning coat, arm and hand.
    // Only the fitted sleeves and gloves should receive arm weights.
    BoneWeight VillainWeight(Vector3 v){
        float y=v.y;
        int j=v.x<0?0:3;
        if(y>.54f)return Blend(1,2,Ease(.545f,.7f,y));
        if(y>.405f)return Blend(0,1,Ease(.462f,.55f,y));
        if(y>.225f)return Blend(11+j,0,Ease(.225f,.405f,y));
        if(y<.11f)return Blend(13+j,12+j,Ease(.04f,.10f,y));
        return Blend(12+j,11+j,Ease(.205f,.28f,y));
    }
    readonly Material[] costume=new Material[5];
    Material Costume(int part){
        if(!costume[part]){
            var m=costume[part]=new Material(Resources.Load<Shader>("Regalia"));
            m.SetFloat("_Part",part);
            m.SetTexture("_Cloth",Resources.Load<Texture2D>("Art/black-hooded-cloak_Diffuse"));
        }
        return costume[part];
    }
    // Garment sections share a seam at the back. All coordinates are fractions of actor height.
    Mesh Tailor(string key,int nx,int ny,System.Func<float,float,Vector3> point,
                Actor actor=null,Matrix4x4[] bind=null,System.Func<Vector3,BoneWeight> weight=null){
        if(skinned.TryGetValue(key,out var cached))return cached;
        int stride=nx+1;
        var v=new Vector3[stride*(ny+1)];var uv=new Vector2[v.Length];
        var tris=new int[6*nx*ny];var w=actor?new BoneWeight[v.Length]:null;
        int ti=0;
        for(int y=0;y<=ny;y++)for(int x=0;x<=nx;x++){
            int i=y*stride+x;
            float u=(float)x/nx,t=(float)y/ny;
            uv[i]=new Vector2(u,t);
            var p=point(u,t);
            if(actor){w[i]=weight(p);p*=actor.height;}
            v[i]=p;
            if(x==0||y==0)continue;
            tris[ti++]=i-stride-1;tris[ti++]=i-stride;tris[ti++]=i;
            tris[ti++]=i;tris[ti++]=i-1;tris[ti++]=i-stride-1;
        }
        var mesh=new Mesh{name=key,vertices=v,uv=uv,triangles=tris};
        if(actor){mesh.boneWeights=w;mesh.bindposes=bind;}
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        skinned[key]=mesh;return mesh;
    }
    void DressVillain(Actor a,Matrix4x4[] bind){
        string id=a.role.ToString();
        void Wear(Mesh mesh){
            var item=Node(a.transform,Vector3.zero);item.name=mesh.name;
            var skin=item.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;skin.bones=a.bone;skin.rootBone=a.bone[0];
            skin.sharedMaterial=Costume(0);skin.updateWhenOffscreen=true;
        }
        BoneWeight Torso(Vector3 p){
            if(p.y<.43f){
                float side=Mathf.InverseLerp(-.11f,.11f,p.x);
                float walk=.68f*(1-Ease(.07f,.43f,p.y));
                return new BoneWeight{boneIndex0=0,weight0=1-walk,boneIndex1=11,weight1=walk*(1-side),boneIndex2=14,weight2=walk*side};
            }
            return p.y<.56f?Blend(0,1,Ease(.45f,.56f,p.y)):Blend(1,2,Ease(.56f,.71f,p.y));
        }
        Wear(Tailor("Robe"+id,96,42,(u,t)=>{
            float angle=(u-.5f)*2*Mathf.PI,s=Mathf.Sin(angle),c=Mathf.Cos(angle);
            float waist=Ease(0,.61f,t),chest=Ease(.61f,.95f,t);
            float fold=(.011f-.006f*waist)*(Mathf.Sin(16*angle+.9f*t)+.54f*Mathf.Cos(23*angle-2*t));
            float width=.187f-.07f*waist+.02f*chest-.06f*Ease(.88f,1,t);
            float depth=.166f-.058f*waist+.008f*chest-.048f*Ease(.88f,1,t);
            float y=.047f+.764f*t+(.007f*Mathf.Cos(7*angle)+.038f*Mathf.Pow(Mathf.Max(0,c),8))*(1-waist);
            return V(s*(width+fold),y,c*(depth+fold)-.016f*(1-waist));
        },a,bind,Torso));
        // A layered shoulder cape overlaps the collar even when the head turns.
        Wear(Tailor("Mantle"+id,96,28,(u,t)=>{
            float angle=(u-.5f)*2*Mathf.PI,c=Mathf.Cos(angle),s=Mathf.Sin(angle);
            float folds=.005f*Mathf.Sin(14*angle+2*t)+.0035f*Mathf.Cos(25*t+5*Mathf.Abs(s));
            float taper=Ease(.25f,1,t);
            float y=.665f+.19f*t-(1-t)*(.071f*c*c+.022f*Mathf.Cos(5*angle));
            y-=.05f*Mathf.Max(c,0)*Ease(.35f,1,t);
            y-=.053f*c*c*Mathf.Sin(Mathf.PI*t);
            return V(s*(.183f-.105f*taper+folds),y,c*(.147f-.1f*taper+folds)-.008f);
        },a,bind,Torso));
        foreach(int side in new[]{-1,1}){
            int joint=side<0?5:8;
            var arm=a.bone[joint];
            var elbow=a.bone[joint+1];
            var wrist=a.bone[joint+2];
            Vector3 Rest(Transform bone)=>a.transform.InverseTransformPoint(bone.position)/a.height;
            var top=Rest(arm);var mid=Rest(elbow);var end=Rest(wrist);
            // Turn the hem in over the wrist. Close the shoulder dome so the
            // mantle can slide off the cap when the actor raises either arm.
            Wear(Tailor("Cuff"+id+"_"+side,48,40,(u,t)=>{
                float angle=(u-.5f)*2*Mathf.PI;
                float f=Mathf.InverseLerp(.075f,.85f,t);
                float flex=Ease(.33f,.6f,f);
                var center=Vector3.Lerp(end,mid,Mathf.Min(1,2*f));
                if(f>.5f)center=Vector3.Lerp(mid,top,2*f-1);
                float radius=.046f+.013f*(1-Ease(0,.43f,f))+.008f*flex;
                radius+=.0031f*Mathf.Sin(9*angle+t*3)+.0017f*Mathf.Cos(37*t+3*angle);
                if(t<.075f){
                    float hem=t/.075f;
                    radius=Mathf.Lerp(.017f,radius,hem);
                    center.y+=.018f*(1-hem);
                }else if(t>.85f){
                    float cap=(t-.85f)*Mathf.PI/.3f;
                    radius*=Mathf.Cos(cap);center.y+=.044f*Mathf.Sin(cap);
                }
                return center+V(radius*Mathf.Sin(angle),0,radius*Mathf.Cos(angle));
            },a,bind,p=>Blend(joint+1,joint,Ease(mid.y-.039f,mid.y+.039f,p.y))));
            var lining=Ball(wrist,0,.024f,0,.088f,.128f,.09f,Black);
            lining.GetComponent<Renderer>().sharedMaterial=Costume(0);
            var fist=Art(wrist,"closed-fist-hand",Vector3.zero,V(.105f,.138f,.094f));
            // The knuckles on this scan sit forward of the wrist opening.
            var align=Quaternion.FromToRotation(Vector3.down,wrist.localPosition);
            fist.localRotation=align*Quaternion.Euler(162,0,0);
            fist.localPosition=fist.localRotation*V(-.003f,-.017f,.026f);
            if(side<0)fist.localScale=Vector3.Scale(fist.localScale,V(-1,1,1));
            fist.GetComponent<Renderer>().sharedMaterial=Costume(0);
            a.hands[side<0?0:1]=fist;
        }
        var head=Node(a.bone[4],V(0,.052f,.009f)*a.height);
        head.name="Hood and mask";head.localScale=Vector3.one*a.height;
        void Fit(Mesh mesh,int part){
            var obj=Node(head,Vector3.zero);obj.name=mesh.name;
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Costume(part);
        }
        var rings=new[]{
            V(.053f,.083f,.037f),V(.057f,.087f,.078f),V(.060f,.091f,.087f),
            V(.065f,.096f,.086f),V(.069f,.1f,.077f),V(.076f,.108f,.047f),
            V(.085f,.114f,.016f),V(.088f,.115f,-.034f),V(.081f,.105f,-.071f),
            V(.063f,.092f,-.093f),V(.034f,.059f,-.106f),V(0,0,-.111f)
        };
        Fit(Tailor("Folded hood",96,rings.Length-1,(u,t)=>{
            var ring=rings[Mathf.RoundToInt(t*(rings.Length-1))];
            float angle=2*Mathf.PI*u,s=-Mathf.Sin(angle),c=Mathf.Cos(angle);
            float fold=.0034f*Mathf.Sin(11*angle+3*t)*(1-t);
            return V(c*(ring.x+fold)*(1-.19f*s),s*(ring.y+fold)*(s<0?1.24f:1),
                ring.z+(.022f*s-.01f*Mathf.Pow(Mathf.Max(0,s),16))*(1-t));
        }),0);
        Fit(Tailor("Black lining",48,24,(u,t)=>{
            float a=u*2*Mathf.PI,b=(t-.5f)*Mathf.PI;
            return V(.071f*Mathf.Sin(a)*Mathf.Cos(b),.102f*Mathf.Sin(b),.047f*Mathf.Cos(a)*Mathf.Cos(b)-.002f);
        }),1);
        Fit(Tailor("Full mask",96,88,(u,t)=>{
            float y=2*t-1,x=(2*u-1)*Mathf.Sqrt(Mathf.Max(.0001f,1-y*y));
            float cheek=Mathf.Abs(x);
            float eye=(cheek-.45f)/.33f,lid=(y-.085f-.21f*(cheek-.45f))/.165f;
            float hollow=Mathf.Exp(-1.65f*(eye*eye+lid*lid));
            float nose=.018f*Mathf.Exp(-x*x*39-(y+.16f)*(y+.16f)*9);
            float z=.082f-.034f*x*x-.019f*y*y-.012f*hollow+nose;
            z+=.005f*Mathf.Exp(-Mathf.Pow((cheek-.57f)*4,2)-Mathf.Pow((y+.22f)*6,2));
            z-=.012f*Ease(.926f,1,x*x+y*y);
            return V(x*.056f*(.70f+.30f*Ease(-.93f,.08f,y)),y*.081f-.003f,z);
        }),1-a.role);
    }
    // Bend the elbow toward the pole while keeping both bone lengths fixed.
    void ReachPoint(Actor a,int j,Vector3 destination,Vector3 pole,float amount){
        if(amount<=0)return;
        int index=5+3*j;
        var arm=a.bone[index];var fore=a.bone[index+1];var wrist=a.bone[index+2];
        var delta=Vector3.Lerp(wrist.position,destination,amount)-arm.position;
        float l1=Vector3.Distance(fore.position,arm.position),l2=Vector3.Distance(wrist.position,fore.position);
        float minReach=Mathf.Abs(l1-l2)+.002f;
        if(a.role<0)minReach=Mathf.Max(minReach,.34f*(l1+l2));
        float d=Mathf.Clamp(delta.magnitude,minReach,l1+l2-.002f);
        float x=(d*d+l1*l1-l2*l2)/(2*d);
        var axis=delta.normalized;
        var bend=Vector3.ProjectOnPlane(pole,axis).normalized;
        var elbow=axis*x+bend*Mathf.Sqrt(Mathf.Max(0,l1*l1-x*x));
        if(a.role<0&&bend.sqrMagnitude>.5f){
            // Both sleeve halves share the elbow hinge. Independent shortest
            // rotations can otherwise twist one ring 180 degrees at full lift.
            var hinge=Vector3.Cross(axis,bend);
            Quaternion SleeveRotation(Vector3 direction,Vector3 restOffset){
                var basis=Quaternion.LookRotation(Vector3.Cross(hinge,-direction),-direction);
                var bindAxis=Quaternion.LookRotation(Vector3.Cross(Vector3.right,-restOffset),-restOffset);
                return basis*Quaternion.Inverse(bindAxis);
            }
            arm.rotation=SleeveRotation(elbow,fore.localPosition);
            fore.rotation=SleeveRotation(axis*d-elbow,wrist.localPosition);
            return;
        }
        arm.rotation=Quaternion.FromToRotation(fore.position-arm.position,elbow)*arm.rotation;
        fore.rotation=Quaternion.FromToRotation(wrist.position-fore.position,arm.position+axis*d-fore.position)*fore.rotation;
    }
}
