using UnityEngine;

public partial class Spring {
    const int StudioLayer=28;
    Camera feedCamera;
    RenderTexture signal;
    Material monitor,backdrop;
    Transform studio,hostChest,hostHead;
    Actor presenter;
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
    void CreateStudio(){
        studio=Node(world,V(76,0,0));studio.name="Television studio";
        feedCamera=Node(studio,V(0,1.68f,1.37f),180).gameObject.AddComponent<Camera>();
        feedCamera.clearFlags=CameraClearFlags.SolidColor;feedCamera.backgroundColor=C("182427");
        feedCamera.targetTexture=signal;feedCamera.stereoTargetEye=StereoTargetEyeMask.None;
        feedCamera.nearClipPlane=.06f;feedCamera.farClipPlane=5;feedCamera.fieldOfView=29;
        feedCamera.enabled=false;feedCamera.depth=-8;feedCamera.cullingMask=1<<StudioLayer;
        if(!backdrop){
            backdrop=new Material(Resources.Load<Shader>("Studio"));
            backdrop.mainTexture=Resources.Load<Texture2D>("Art/worn_plaster_wall_Diffuse");
        }
        var wall=B(studio,0,1.57f,-1.37f,3,2,.05f,Black);
        wall.GetComponent<Renderer>().sharedMaterial=backdrop;
        // Only the speaker appears in the broadcast.
        presenter=Figure(studio,Vector3.zero,-3).GetComponent<Actor>();
        hostChest=presenter.bone[2];hostHead=presenter.bone[4];
        foreach(var t in studio.GetComponentsInChildren<Transform>())t.gameObject.layer=StudioLayer;
        AnimateTV();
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
        float look=subIndex==7?1:0,laugh=subIndex==8?articulation:0;
        var current=hostHead.localRotation;
        var head=Quaternion.Euler(1.2f+3*Mathf.Sin(t*2.3f)+articulation*3+6*laugh,
            5*Mathf.Sin(t*1.36f)-look*23,3*Mathf.Sin(t*1.7f)+4*look);
        hostHead.localRotation=Quaternion.Slerp(current,head,1-Mathf.Exp(-7*Time.unscaledDeltaTime));
        hostChest.localRotation=Quaternion.Euler(2.8f+1.7f*Mathf.Sin(t*1.9f)+laugh*2.5f,4*Mathf.Sin(t*.9f),1.25f*Mathf.Sin(t));
        feedCamera.transform.localPosition=V(.018f*Mathf.Sin(.76f*t),1.667f,1.39f-.123f*Ease(0,12,t));
        feedCamera.Render();
    }
    void OnDestroy(){
        DisposeXRComfort();
        if(signal)signal.Release();
        if(detailTexture){detailTexture.Release();Destroy(detailTexture);}
        foreach(var m in metalFinish.Values)Destroy(m);
        foreach(var form in forms.Values)Destroy(form);
        if(bowlBase)Destroy(bowlBase);if(sprayMesh)Destroy(sprayMesh);if(drops)Destroy(drops);
        foreach(var m in costume)if(m)Destroy(m);
        foreach(var asset in new Object[]{signal,monitor,backdrop,upperCabinet,cord,lakeMaterial,fogMaterial})if(asset)Destroy(asset);
    }
}
