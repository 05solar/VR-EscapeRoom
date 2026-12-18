using UnityEngine;

public partial class Spring {
    const int ReflectionLayer=29,GlassLayer=25;
    Camera reflectionCam;
    Material glassSurface;
    Renderer mirrorPane,closetPane;
    Actor reflectionBody;
    int reflectedHero;
    readonly Plane[] planes=new Plane[6];
    Material Silhouette=>Mat("07080a");
    Transform reflectedItem;
    readonly Transform[] reflectedGrips=new Transform[2];
    string reflectedName;
    void ReflectHeldItem(){
        Transform source=r.held=="야구방망이"?club:inHand;
        if(!source||r.held==""){
            if(reflectedItem)reflectedItem.gameObject.SetActive(false);
            return;
        }
        if(!reflectedItem||reflectedName!=r.held){
            if(reflectedItem)Destroy(reflectedItem.gameObject);
            reflectedItem=Instantiate(source,world);reflectedName=r.held;
            foreach(var part in reflectedItem.GetComponentsInChildren<Renderer>(true))part.gameObject.layer=ReflectionLayer;
        }
        reflectedItem.gameObject.SetActive(true);
        reflectedItem.SetPositionAndRotation(source.position,source.rotation);
        reflectedItem.localScale=source.lossyScale;
    }
    void InstallMirror(Transform wall){
        if(!reflectionCam){
            reflectionCam=Node(null,Vector3.zero).gameObject.AddComponent<Camera>();
            reflectionCam.enabled=false;
            reflectionCam.stereoTargetEye=StereoTargetEyeMask.None;
            reflectionCam.cullingMask=1|(1<<ReflectionLayer)|(1<<PickupLayer);
            reflectionCam.clearFlags=CameraClearFlags.SolidColor;
            reflectionCam.backgroundColor=cam.backgroundColor;
            reflectionCam.useOcclusionCulling=false;
            cam.cullingMask&=~(1<<ReflectionLayer);
            glassSurface=new Material(Resources.Load<Shader>("Mirror"));
            glassSurface.mainTexture=new RenderTexture(768,960,24){antiAliasing=2};
            glassSurface.SetTexture("_RightTex",vr?new RenderTexture(768,960,24):glassSurface.mainTexture);
        }
        var t=Shape(wall,V(0,1.51f,-.19f),V(.99f,1.35f,1),Black,PrimitiveType.Quad,false);
        t.gameObject.layer=GlassLayer;
        closetPane=null;
        mirrorPane=t.GetComponent<Renderer>();
        mirrorPane.sharedMaterial=glassSurface;
        reflectionBody=null;
    }
    void DressingMirror(Transform wall){
        B(wall,0,1,0,1.14f,2.12f,.08f,Dark,true);
        B(wall,0,1,.041f,1.076f,2.054f,.012f,Gold);
        var pane=Shape(wall,V(0,1,.051f),V(1.05f,2.03f,1),Black,PrimitiveType.Quad,false);
        pane.gameObject.layer=GlassLayer;
        closetPane=pane.GetComponent<Renderer>();
        closetPane.sharedMaterial=glassSurface;
    }
    void UpdateReflection(float dt){
        if((r.phase!="home"&&r.phase!="play")||!mirrorPane||Menu)return;
        // Opposite ends of the house, separated by walls. Only the nearer mirror needs an eye pass.
        var visible=closetPane&&eye.position.x>9?closetPane:mirrorPane;
        if(!visible.gameObject.activeInHierarchy)return;
        if((eye.position-visible.transform.position).sqrMagnitude>64)return;
        GeometryUtility.CalculateFrustumPlanes(cam,planes);
        if(!GeometryUtility.TestPlanesAABB(planes,visible.bounds))return;
        if(!reflectionBody||reflectedHero!=r.hero){
            if(reflectionBody){reflectionBody.gameObject.SetActive(false);Destroy(reflectionBody.gameObject);}
            var avatar=Figure(world,body.position,r.hero<0?2:r.hero);
            reflectionBody=avatar.GetComponent<Actor>();
            reflectedHero=r.hero;
            foreach(var part in avatar.GetComponentsInChildren<Renderer>(true)){
                part.gameObject.layer=ReflectionLayer;
                if(r.hero<0)part.sharedMaterial=Silhouette;
            }
        }
        var a=reflectionBody;
        var b=a.bone;
        var pos=eye.position;pos.y=body.position.y;
        float yaw=vr?eye.eulerAngles.y:r.yaw;
        a.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
        BasePose(a,elapsed);
        WalkCycle(a,walk,StepLength,stride*(1-.82f*duck),travelAxis);
        float low=Mathf.Clamp01((1.59f-eye.localPosition.y)/.7f);
        float pitch=Mathf.DeltaAngle(0,eye.eulerAngles.x);
        b[0].localPosition+=V(0,-low*.66f,0);
        b[1].localRotation*=Quaternion.Euler(11*low,0,0);
        b[4].localRotation*=Quaternion.Euler(Mathf.Clamp(pitch,-35,40)-10*low,0,0);
        for(int j=0;j<2;j++){
            b[5+3*j].localRotation*=Quaternion.Euler(-10*low,0,0);
            int handIndex=vr&&cfg.left?j:1-j;
            if(handRig&&sleeves[handIndex]){
                Vector3 goal=sleeves[handIndex].position;
                Vector3 pole=Vector3.down+a.transform.right*(j==0?-.48f:.48f);
                ReachPoint(a,j,goal,pole,1);
                var palm=a.hands[j];
                palm.rotation=palms[handIndex].rotation;
                if(!a.easy){
                    var source=grips[handIndex];
                    bool closed=source.gameObject.activeInHierarchy;
                    palm.gameObject.SetActive(!closed);
                    palm.position=b[7+3*j].position-palm.up*.037f;
                    if(closed){
                        if(!reflectedGrips[j]){
                            var copy=reflectedGrips[j]=Instantiate(source.parent,a.transform);
                            foreach(var mesh in copy.GetComponentsInChildren<Renderer>(true))mesh.gameObject.layer=ReflectionLayer;
                        }
                        reflectedGrips[j].SetPositionAndRotation(source.parent.position,source.parent.rotation);
                        reflectedGrips[j].localScale=source.parent.lossyScale;
                    }
                    if(reflectedGrips[j])reflectedGrips[j].gameObject.SetActive(closed);
                }
            }
            b[11+3*j].localRotation*=Quaternion.Euler(-73*low,0,0);
            b[12+3*j].localRotation*=Quaternion.Euler(146*low,0,0);
        }
        if(a.easy){
            a.easy.Drape(a);
            for(int j=0;j<2;j++)a.easy.Curl(vr&&cfg.left?j:1-j,(vr&&cfg.left?j:1-j)==0?(r.held!=""?1:0):joinGrip);
        }
        ReflectHeldItem();
        if(vr&&cam.stereoEnabled){
            RenderEye(visible.transform,cam.GetStereoViewMatrix(Camera.StereoscopicEye.Left).inverse.GetColumn(3),glassSurface.mainTexture);
            RenderEye(visible.transform,cam.GetStereoViewMatrix(Camera.StereoscopicEye.Right).inverse.GetColumn(3),glassSurface.GetTexture("_RightTex"));
        }else RenderEye(visible.transform,eye.position,glassSurface.mainTexture);
    }
    void ReflectBathShot(Vector3 view){
        int oldMask=reflectionCam.cullingMask;
        reflectionCam.cullingMask=1|(1<<(atSink?2:BathLayer));
        try{RenderEye(mirrorPane.transform,view,glassSurface.mainTexture);}
        finally{reflectionCam.cullingMask=oldMask;}
    }
    // The glass edges define the off-centre frustum for each eye.
    void RenderEye(Transform pane,Vector3 view,Texture image){
            var size=pane.lossyScale;
            var delta=view-pane.position;
            float d=Vector3.Dot(delta,pane.forward);
            if(d<.035f)return;
            float x=Vector3.Dot(delta,pane.right),y=Vector3.Dot(delta,pane.up);
            reflectionCam.transform.SetPositionAndRotation(view-2*d*pane.forward,pane.rotation);
            reflectionCam.targetTexture=(RenderTexture)image;
            reflectionCam.projectionMatrix=Matrix4x4.Frustum(-size.x/2-x,size.x/2-x,-size.y/2-y,size.y/2-y,d,25);
            reflectionCam.Render();
    }
}
