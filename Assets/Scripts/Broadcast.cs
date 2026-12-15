using System.Collections.Generic;
using UnityEngine;

public partial class Spring {
    const int StudioLayer=28;
    const string PresenterAsset="factory-worker-character";
    Camera feedCamera;
    RenderTexture signal;
    Material monitor,workSuit,china,drapery,backdrop;
    Transform studio,hostChest,hostHead,hostJaw;
    SkinnedMeshRenderer presenter;
    Mesh ceramic;
    readonly float[] speechSamples=new float[256];
    float articulation;

    void Television(Transform tv){
        if(!monitor){
            monitor=new Material(Resources.Load<Shader>("CRT"));
            signal=new RenderTexture(768,544,24){antiAliasing=2,name="Studio feed"};
            monitor.mainTexture=signal;
            cam.cullingMask&=~(1<<StudioLayer);
        }
        screenFace=Shape(tv,V(.14f,.721f,.344f),V(.95f,.676f,1),Black,PrimitiveType.Quad,false);
        screenFace.localRotation=Quaternion.Euler(0,180,0);
        screenFace.GetComponent<Renderer>().sharedMaterial=monitor;
        screenFace.gameObject.SetActive(false);
    }
    void SwitchBroadcast(bool on){
        screenFace.gameObject.SetActive(on);
        if(on&&!studio)CreateStudio();
        if(studio)studio.gameObject.SetActive(on);
        if(!on)articulation=0;
    }
    Material StudioSurface(string asset,int part){
        var m=new Material(Resources.Load<Shader>("Studio"));
        if(asset!=null)Surface(m,asset,Color.white);
        m.SetFloat("_Part",part);
        return m;
    }
    void CreateStudio(){
        studio=Node(world,V(76,0,0));studio.name="Television studio";
        feedCamera=Node(studio,V(0,1.68f,1.37f),180).gameObject.AddComponent<Camera>();
        feedCamera.clearFlags=CameraClearFlags.SolidColor;feedCamera.backgroundColor=C("182427");
        feedCamera.targetTexture=signal;feedCamera.stereoTargetEye=StereoTargetEyeMask.None;
        feedCamera.nearClipPlane=.06f;feedCamera.farClipPlane=5;feedCamera.fieldOfView=25;
        feedCamera.enabled=false;feedCamera.depth=-8;feedCamera.cullingMask=1<<StudioLayer;
        if(!workSuit){
            workSuit=StudioSurface(PresenterAsset,0);
            china=StudioSurface(null,1);
            drapery=StudioSurface("black-hooded-cloak",2);
            backdrop=StudioSurface("worn_plaster_wall",3);
        }
        var wall=B(studio,0,1.57f,-1.37f,3,2,.05f,Black);
        wall.GetComponent<Renderer>().sharedMaterial=backdrop;
        for(int i=0;i<3;i++){
            float x=i==0?-.505f:i==1?.38f:.722f;
            var robe=Art(studio,"black-hooded-cloak",V(x,.005f,-.98f+.085f*i),V(.443f,1.83f+i*.056f,.42f),-x*24);
            robe.GetComponent<Renderer>().sharedMaterial=drapery;
        }
        var anchor=Node(studio,Vector3.zero);
        hostChest=Node(anchor,V(0,1.17f,-.04f));
        hostHead=Node(hostChest,V(0,.442f,.052f));
        hostJaw=Node(hostHead,V(0,.098f,.007f));
        Transform[] bones={anchor,hostChest,hostHead,hostJaw};
        if(!skinned.TryGetValue(PresenterAsset,out var mesh)){
            mesh=Instantiate(Resources.Load<Mesh>("Art/"+PresenterAsset));
            var v=mesh.vertices;var weights=new BoneWeight[v.Length];
            for(int i=0;i<v.Length;i++){
                var p=v[i];
                float jaw=Ease(.068f,.102f,p.z)*Ease(.048f,.019f,Mathf.Abs(p.x))*Ease(1.704f,1.68f,p.y)*Ease(1.624f,1.655f,p.y);
                float neck=Ease(1.576f,1.67f,p.y)*Ease(.142f,.079f,Mathf.Abs(p.x));
                if(jaw>0)weights[i]=new BoneWeight{boneIndex0=1,weight0=1-neck,boneIndex1=2,weight1=neck*(1-jaw),boneIndex2=3,weight2=neck*jaw};
                else weights[i]=neck>0?Blend(1,2,neck):Blend(0,1,Ease(1.07f,1.38f,p.y));
            }
            var bp=new Matrix4x4[bones.Length];
            for(int i=0;i<bp.Length;i++)bp[i]=bones[i].worldToLocalMatrix*studio.localToWorldMatrix;
            mesh.bindposes=bp;mesh.boneWeights=weights;mesh.SetUVs(1,new List<Vector3>(v));
            skinned[PresenterAsset]=mesh;
        }
        presenter=Node(studio,Vector3.zero).gameObject.AddComponent<SkinnedMeshRenderer>();
        presenter.name="Factory worker • caller";presenter.bones=bones;presenter.rootBone=anchor;
        presenter.sharedMesh=mesh;presenter.sharedMaterial=workSuit;presenter.updateWhenOffscreen=true;
        var half=Node(hostHead,V(0,-1.612f,-.012f));
        half.gameObject.AddComponent<MeshFilter>().sharedMesh=Porcelain();
        half.gameObject.AddComponent<MeshRenderer>().sharedMaterial=china;
        foreach(var t in studio.GetComponentsInChildren<Transform>())t.gameObject.layer=StudioLayer;
        AnimateTV();
    }
    // A curved ceramic shell with an open eye, rolled edges and a long pointed cheek.
    Mesh Porcelain(){
        if(ceramic)return ceramic;
        const int n=96,rows=15;
        var points=new Vector3[n*rows];var uv=new Vector2[points.Length];var tris=new List<int>();
        for(int i=0;i<n;i++){
            float a=i*2*Mathf.PI/n,x=Mathf.Cos(a),y=Mathf.Sin(a);
            float lip=.0008f*Mathf.Cos(9*a);
            for(int j=0;j<rows;j++){
                float k=Mathf.Clamp01((j-1f)/(rows-3));
                float px=.034f+Mathf.Lerp(.023f*x,(x<0?.042f:.054f)*x+lip-.011f*Mathf.Max(y,0),k);
                float py=1.751f+Mathf.Lerp(.0105f*y+.002f*x,(y>0?.076f:.085f)*y+.009f*x+lip,k);
                float z=.129f-.057f*Mathf.Pow(px/.086f,2)-.016f*Mathf.Pow((py-1.75f)/.084f,2);
                z+=.024f*Ease(.026f,0,Mathf.Abs(px))*Ease(.053f,.005f,Mathf.Abs(py-1.724f));
                z-=.008f*Ease(.31f,0,k)+.011f*Ease(.78f,1,k);
                if(j==0||j==rows-1)z-=.008f;
                int id=j*n+i;points[id]=V(px,py,z);uv[id]=new Vector2(k,(float)i/n);
                if(j==0)continue;
                int next=j*n+(i+1)%n;tris.AddRange(new[]{id-n,id,next,next,next-n,id-n});
            }
        }
        ceramic=new Mesh{name="Split glaze",vertices=points,uv=uv,triangles=tris.ToArray()};
        ceramic.RecalculateNormals();ceramic.RecalculateBounds();
        return ceramic;
    }
    void AnimateTV(){
        if(!studio||!studio.gameObject.activeInHierarchy)return;
        float t=elapsed,volume=0;
        if(voice.isPlaying){
            voice.GetOutputData(speechSamples,0);
            foreach(float sample in speechSamples)volume+=sample*sample;
            volume=Mathf.Sqrt(volume/speechSamples.Length)*14;
        }
        articulation=Mathf.Lerp(articulation,Mathf.Clamp01(volume),1-Mathf.Exp(-23*Time.unscaledDeltaTime));
        float look=subIndex==2?1:0,laugh=subIndex==3?articulation:0;
        var current=hostHead.localRotation;
        var head=Quaternion.Euler(1.2f+3*Mathf.Sin(t*2.3f)+articulation*3+6*laugh,
            5*Mathf.Sin(t*1.36f)-look*23,3*Mathf.Sin(t*1.7f)+4*look);
        hostHead.localRotation=Quaternion.Slerp(current,head,1-Mathf.Exp(-7*Time.unscaledDeltaTime));
        hostChest.localRotation=Quaternion.Euler(2.8f+1.7f*Mathf.Sin(t*1.9f)+laugh*2.5f,4*Mathf.Sin(t*.9f),1.25f*Mathf.Sin(t));
        hostJaw.localRotation=Quaternion.Euler(6*articulation,0,0);
        feedCamera.transform.localPosition=V(.018f*Mathf.Sin(.76f*t),1.657f,1.36f-.155f*Ease(0,12,t));
        feedCamera.Render();
    }
    void OnDestroy(){
        if(signal)signal.Release();
        if(detailTexture){detailTexture.Release();Destroy(detailTexture);}
        foreach(var m in metalFinish.Values)Destroy(m);
        foreach(var form in forms.Values)Destroy(form);
        if(bowlBase)Destroy(bowlBase);if(sprayMesh)Destroy(sprayMesh);if(drops)Destroy(drops);
        foreach(var asset in new Object[]{signal,monitor,china,workSuit,backdrop,drapery,ceramic})if(asset)Destroy(asset);
    }
}
