using UnityEngine;
public partial class Spring {
    string pickupItem="",pickupText="";
    float pickupTime;
    bool ShowPickupNotice=>pickupTime>0&&r.phase=="play"&&(panel==""||panel=="puzzle"&&(puzzle==3||puzzle==11)&&r.Done(puzzle));
    void Collect(string item){
        if(!r.Take(item))return;
        if(vr&&item=="야구방망이")PrepareGrip(0);
        Sync();
        NotifyPickup(item);
    }
    void NotifyPickup(string item){
        string cue=item.Contains("열쇠")?"key":"pickup";
        if(!IsDetail)Fx(cue);
        else if(releasedAt<0)PuzzleFx(cue);
        pickupItem=item;
        string particle=(item[item.Length-1]-'가')%28==0?"를":"을";
        pickupText=item+particle+" 획득했다.";
        pickupTime=4;
        redraw=true;
    }
    void ToggleBag(){
        if(panel=="bag"){Show("");return;}
        selected=pickupTime>0&&r.bag.Contains(pickupItem)?pickupItem:r.bag.Count>0?r.bag[0]:"";
        pickupTime=0;
        Show("bag");
    }
    void PickupNotice(){
        string button=vr?BagKey+" 버튼을":"E키를";
        float y=panel=="puzzle"?17:720;
        Label(pickupText,380,y+9,840,48,28,"ffffff",true,outline:true);
        Label(button+" 눌러 가방열기",380,y+58,840,46,22,"ffffff",true,outline:true);
    }
    string displayItem;
    Transform inHand;
    void HeldVisual(){
        if(inHand&&inHand.name==r.held)return;
        if(inHand){Destroy(inHand.gameObject);inHand=null;}
        if(r.held==""||r.held=="야구방망이")return;
        inHand=Node(handRig,V(0,.064f,.035f),165);
        inHand.name=r.held;inHand.localScale=Vector3.one*.68f;Model(inHand,r.held);
        foreach(var part in inHand.GetComponentsInChildren<Renderer>())part.gameObject.layer=2;
    }
    float modelAngle;
    Transform propView;
    Camera itemCamera;
    RenderTexture itemTexture;
    const int PickupLayer=26;
    Material pickupEdge;
    void Highlight(Transform t){
        if(!pickupEdge)pickupEdge=new Material(Resources.Load<Shader>("Pickup"));
        foreach(var part in t.GetComponentsInChildren<MeshFilter>(true)){
            var edge=Node(part.transform,Vector3.zero);
            edge.name="Pickup rim";
            edge.gameObject.AddComponent<MeshFilter>().sharedMesh=part.sharedMesh;
            edge.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pickupEdge;
        }
    }
    void Model(Transform t,string s){
        Transform MeshItem(string key,float w,float h,float d,float pitch=0,float yaw=0,float roll=0,float y=0){
            var obj=Art(t,key,Vector3.zero,V(w,h,d));
            obj.localRotation=Quaternion.Euler(pitch,yaw,roll);
            obj.localPosition=V(0,y,0)-obj.localRotation*Vector3.up*(h*.5f);
            return obj;
        }
        switch(s){
            case "야구방망이":var b=Node(t,Vector3.zero);Bat(b);b.localScale=Vector3.one*.31f;break;
            case "황동 분침":
                Disk(t,0,-.088f,0,.048f,.015f,Gold);Disk(t,0,-.088f,.009f,.021f,.005f,Black);
                B(t,0,.008f,0,.014f,.205f,.011f,Gold);
                B(t,0,.103f,0,.025f,.025f,.012f,Gold).localEulerAngles=V(0,0,45);break;
            case "세라믹 퓨즈":
                Rod(t,0,0,0,.053f,.143f,Cream);
                foreach(int side in new[]{-1,1})Rod(t,0,side*.073f,0,.063f,.041f,Gold);
                Rod(t,0,0,0,.055f,.014f,Red);break;
            case "투광 필름":
                for(int i=0;i<16;i++)if(System.Array.IndexOf(Apertures,i)<0)
                    B(t,(i%4-1.5f)*.055f,(1.5f-i/4)*.055f,0,.056f,.056f,.008f,Green);
                foreach(int side in new[]{-1,1}){
                    B(t,.11f*side,0,0,.009f,.229f,.012f,Gold);B(t,0,.11f*side,0,.229f,.009f,.012f,Gold);
                }break;
            case "배터리":MeshItem("aa-battery",.074f,.208f,.074f,0,20,-9);break;
            case "새 부리 열쇠":MeshItem("skeleton-key",.097f,.234f,.022f,0,0,-18);break;
            case "현관 열쇠":MeshItem("keychain-with-keys",.19f,.228f,.078f);break;
            case "계단 열쇠":MeshItem("medieval-iron-key",.022f,.248f,.092f,0,90,16);break;
            case "회전륜":MeshItem("steel-gear-wheel",.243f,.243f,.061f);break;
            case "띠":MeshItem("brown-leather-belt",.231f,.087f,.233f,60,9,13);break;
            case "쇠발":MeshItem("gate-latch",.23f,.101f,.072f,0,0,52);break;
            case "녹음테이프":MeshItem("audio-cassette-tape",.245f,.158f,.035f);break;
            case "방송 엽서":MeshItem("postcard_set_01",.257f,.162f,.003f);break;
            case "예약표":MeshItem("clipboard",.172f,.032f,.245f,90);break;
            case "방송 메모":MeshItem("paper-envelope",.219f,.205f,.024f);break;
            case "초":var wax=Node(t,Vector3.zero);wax.localScale=Vector3.one*.221f;Candle(wax);break;
            case "태엽축":
                MeshItem("steel-bolt-and-nut",.092f,.219f,.092f);
                MeshItem("metal-coil-spring",.099f,.128f,.099f,0,0,0,-.017f);break;
            default:throw new System.ArgumentException(s);
        }
    }
    void Inspect(string item){
        if(!itemTexture){
            itemTexture=new RenderTexture(384,256,24);
            itemCamera=Node(null,V(53,.14f,.7f),180).gameObject.AddComponent<Camera>();
            itemCamera.transform.LookAt(V(53,0,0));itemCamera.targetTexture=itemTexture;
            itemCamera.stereoTargetEye=StereoTargetEyeMask.None;itemCamera.clearFlags=CameraClearFlags.SolidColor;
            itemCamera.backgroundColor=C("243231");itemCamera.orthographic=true;itemCamera.orthographicSize=.177f;itemCamera.enabled=false;
        }
        if(displayItem!=item){
            if(propView){propView.gameObject.SetActive(false);Destroy(propView.gameObject);}
            displayItem=item;propView=Node(null,V(53,0,0));Model(propView,item);modelAngle=0;
        }
        if(Input.GetKey(KeyCode.R)||vr&&lastGrip)modelAngle+=Time.deltaTime*115;
        if(Input.GetMouseButton(0)&&Hover(350,476,245,166))modelAngle-=Input.GetAxis("Mouse X")*6;
        propView.localEulerAngles=V(0,modelAngle,0);
        itemCamera.Render();Box(351,483,237,155,"ffffff",1,itemTexture);
    }
}
