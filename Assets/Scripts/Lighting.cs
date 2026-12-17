using UnityEngine;
public partial class Spring {
    Camera heightCamera;
    RenderTexture heights;
    float litFloor=-98;
    bool dirtyShadows;
    void BakeLight(){
        if(!world||world.name=="forest"||world.name=="lake"){Shader.SetGlobalFloat("_HasDepth",0);litFloor=-98;return;}
        float floor=eye.position.y<0?-2.8f:eye.position.y>3?3.1f:0;
        if(litFloor==floor&&!dirtyShadows)return;
        dirtyShadows=false;litFloor=floor;
        if(!heightCamera){
            heightCamera=Node(null,Vector3.zero).gameObject.AddComponent<Camera>();
            heightCamera.enabled=false;heightCamera.orthographic=true;heightCamera.orthographicSize=10;
            heightCamera.cullingMask=1;
            heightCamera.nearClipPlane=.01f;heightCamera.farClipPlane=2.38f;
            heightCamera.transform.eulerAngles=V(90,0,0);
            heightCamera.clearFlags=CameraClearFlags.SolidColor;
            heightCamera.stereoTargetEye=StereoTargetEyeMask.None;
            heights=new RenderTexture(1024,1024,24,RenderTextureFormat.RFloat);
            heightCamera.targetTexture=heights;
        }
        heightCamera.backgroundColor=new Color(floor,floor,floor,1);
        heightCamera.transform.position=V(8,floor+2.136f,5);
        bool visible=handRig&&handRig.gameObject.activeSelf;
        if(visible){handRig.gameObject.SetActive(false);offHand.gameObject.SetActive(false);}
        heightCamera.RenderWithShader(Resources.Load<Shader>("Height"),"");
        if(visible){handRig.gameObject.SetActive(true);offHand.gameObject.SetActive(true);}
        Shader.SetGlobalTexture("_RoomDepth",heights);Shader.SetGlobalFloat("_HasDepth",1);
    }
}
