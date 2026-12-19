using UnityEngine;

public partial class Spring {
    Transform controlRoom;
    Camera relay;
    Material relaySurface;
    RenderTexture relayFeed;
    void ClearFeed(){
        if(relay)Destroy(relay.gameObject);
        if(relaySurface)Destroy(relaySurface);
        if(relayFeed){relayFeed.Release();Destroy(relayFeed);}
        relay=null;relaySurface=null;relayFeed=null;
    }
    Transform LivePanel(Transform owner,Vector3 at,float width){
        relay=Node(world,Vector3.zero).gameObject.AddComponent<Camera>();
        relay.enabled=false;relay.stereoTargetEye=StereoTargetEyeMask.None;
        relay.nearClipPlane=.06f;relay.farClipPlane=23;
        relay.cullingMask=~((1<<5)|(1<<StudioLayer)|(1<<ReflectionLayer)|(1<<ComfortLayer));
        relay.clearFlags=CameraClearFlags.SolidColor;relay.backgroundColor=C("192936");
        relayFeed=new RenderTexture(1280,720,24){antiAliasing=2};
        relay.targetTexture=relayFeed;
        relaySurface=new Material(Resources.Load<Shader>("CRT")){mainTexture=relayFeed};
        var tv=Shape(owner,at,V(width,width*.5625f,1),Black,PrimitiveType.Quad,false);
        tv.localEulerAngles=V(0,180,0);tv.GetComponent<Renderer>().sharedMaterial=relaySurface;
        return tv;
    }
    void BuildControl(){
        controlRoom=Node(world,V(68,0,0));
        var room=controlRoom;
        B(room,0,-.08f,0,8,.15f,7,"313337");
        B(room,0,1.52f,2.12f,8,3.04f,.2f,"444e51");
        B(room,0,1.52f,-2.27f,8,3.04f,.2f,"222e31");
        B(room,0,3,0,8,.08f,6,Dark);
        B(room,0,2.86f,.23f,2.41f,.062f,.36f,"6ccf9ff");
        B(room,0,.81f,-1.1f,4,.082f,.99f,Wood);
        for(int k=-1;k<=1;k+=2){
            B(room,k*1.85f,.41f,-1.1f,.11f,.82f,.88f,Steel);
            B(room,k*3.1f,1.5f,0,.11f,3,6,"474e50");
            B(room,k*1.87f,1.38f,1.76f,.64f,2.76f,.52f,"263035");
            for(int j=0;j<12;j++){
                B(room,k*1.87f,.22f+.202f*j,1.48f,.57f,.171f,.04f,Black);
                for(int n=0;n<3;n++)B(room,k*1.87f-.19f+.065f*n,.23f+.202f*j,1.451f,.03f,.024f,.02f,(j+n)%4==0?"6ff7545":"65cf1b8");
            }
            for(int j=0;j<5;j++)Rod(room,k*(1.01f+j*.07f),1.53f,1.89f,.033f,3,Steel);
            var monitor=Node(room,V(k*1.71f,1.37f,-1.11f),-k*25);
            B(monitor,0,0,0,.91f,.61f,.12f,Black);
            B(monitor,0,0,.072f,.84f,.54f,.03f,"14333f");
            for(int j=0;j<8;j++)B(monitor,-.33f+.023f*j,.19f-j*.048f,.09f,.08f+.046f*j,.01f,.01f,"661a6b3");
        }
        B(room,0,1.6f,-1.49f,2.39f,1.39f,.14f,Black);
        LivePanel(room,V(0,1.6f,-1.407f),2.29f);
        B(room,-.81f,2.113f,-1.393f,.51f,.128f,.01f,Black);
        Ink(room,CargoExit?"CAM 07   지하":"CAM 01   현관",-.81f,2.113f,-1.378f,.064f,White);
        Disk(room,.827f,2.112f,-1.388f,.055f,.022f,"6ff3321");
        Ink(room,"REC",.995f,2.112f,-1.378f,.076f,White);
        B(room,0,.885f,-.84f,.69f,.046f,.28f,Black);
        for(int j=0;j<4;j++)for(int i=0;i<11;i++)
            B(room,(i-5)*.055f,.914f,-.935f+j*.063f,.048f,.02f,.049f,Steel);
    }
    void ControlShot(float t){
        if(!controlRoom)BuildControl();
        var c=relay.transform;c.position=V(-1.38f,2.34f,-4.61f);
        c.LookAt(V(0,1.06f,-1.1f));relay.fieldOfView=57;relay.Render();
        var origin=controlRoom.position;
        for(int i=0;i<3;i++){
            var robe=robes[i];robe.gameObject.SetActive(true);int k=i-1;
            float rise=Ease(1.42f+i*.12f,2.07f+i*.13f,t);
            float pump=Mathf.Sin(9*t+i);
            float hop=rise*Mathf.Max(0,Mathf.Sin(t*7-i*.78f))*.102f;
            robe.SetPositionAndRotation(origin+V(k*.815f,hop,k==0?.26f:.024f),Quaternion.Euler(0,180+10*k+9*rise*Mathf.Sin(4*t+i),0));
            var a=robe.GetComponent<Actor>();BasePose(a,t+i);
            a.bone[2].localRotation*=Quaternion.Euler(13-19*rise,0,3*rise*pump);
            a.bone[4].localRotation*=Quaternion.Euler(5-13*rise+rise*7*pump,28*k*rise,0);
            for(int j=0;j<2;j++){
                float side=j==0?-1:1;
                float lift=rise*(i==0&&j==0?.48f:i==2&&j==1?.6f:1);
                float peak=a.height*1.025f;
                var goal=V(side*(.245f+.07f*lift),Mathf.Lerp(.96f,peak+.082f*pump,lift),.35f-lift*.195f);
                ReachPoint(a,j,robe.TransformPoint(goal),robe.TransformDirection(V(side,-.6f,-.3f)),1);
            }
        }
        Cue(0,1.21f,"cheer");Cue(1,2.87f,"graduate");
        if(t<1.67f){
            float track=Ease(0,1.9f,t);
            Frame(origin+V(.19f-.54f*track,2.01f+.53f*track,.59f+1.18f*track),origin+V(0,1.58f,-1.34f),47);
        }else{
            float slide=Ease(1.67f,SwitchToRoad,t);
            Frame(origin+V(-.136f+.27f*slide,1.45f+.19f*slide,-1.33f),origin+V(0,1.625f,.22f),71);
        }
        fade=.4f*(1-Ease(0,.31f,t));
    }
    void LeaveBooth(){
        if(!controlRoom)return;
        foreach(var robe in robes)robe.gameObject.SetActive(false);
        controlRoom.gameObject.SetActive(false);Destroy(controlRoom.gameObject);controlRoom=null;
        ClearFeed();
    }
}
