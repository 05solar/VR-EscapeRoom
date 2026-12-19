using UnityEngine;

public partial class Spring {
    Transform exitGate;
    int runStep=-1;
    bool exitSound;
    const float SwitchToRoad=4.15f;
    void BuildExit(){
        Shader.SetGlobalVector("_VanRear",Vector4.zero);
        float half=CargoExit?1.15f:.65f;
        string wall=CargoExit?"4b545d":"75594b";
        var porch=Node(world,Vector3.zero);
        B(porch,0,-.07f,-2,11,.133f,6.6f,"675c54");
        B(porch,0,1.58f,-5,5,3.2f,.18f,"4e3c36");
        B(porch,0,2.9f,0,11,1.06f,.34f,wall);
        B(porch,0,3.34f,.16f,11.5f,.21f,1.72f,Dark);
        B(porch,0,2.68f,.22f,.92f,.098f,.13f,Lamp);
        B(porch,0,2.45f,-2.46f,1.22f,.09f,.3f,Lamp);
        for(int k=-1;k<=1;k+=2){
            B(porch,k*(half+2.5f),1.19f,0,5,2.4f,.34f,wall);
            B(porch,k*(half+.055f),1.17f,0,.117f,2.37f,.43f,Dark);
            B(porch,k*1.92f,1.28f,-2.6f,.12f,2.56f,5,Dark);
            if(CargoExit){
                Art(porch,"wooden_crate_01",V(k*2.2f,0,.88f),V(.95f,.87f,.92f),13*k);
                Rod(porch,k*1.55f,.42f,1.45f,.124f,.84f,"ca962e");
                for(int j=0;j<3;j++)Rod(porch,k*1.55f,.19f+j*.235f,1.45f,.126f,.083f,Black);
            }else{
                for(int j=0;j<13;j++)B(porch,k*(half+2.5f),.12f+.18f*j,.18f,4.91f,.168f,.056f,Wood);
                Art(porch,"sword-fern-plant",V(k*2.1f,-.36f,.75f),V(0,1.09f,0),k*41);
                Art(porch,"sword-fern-plant",V(k*3.52f,-.26f,1.23f),V(0,.9f,0),k*23);
            }
        }
        B(porch,0,2.36f,.04f,half*2.4f,.137f,.44f,Dark);
        if(CargoExit){
            exitGate=Node(porch,Vector3.zero);
            for(int i=0;i<15;i++)B(exitGate,0,.078f+.155f*i,0,2.27f,.149f,.128f,"647583");
            B(exitGate,0,.06f,0,2.3f,.104f,.18f,Steel);
            for(int i=0;i<9;i++)B(porch,0,.001f,-4.16f+.17f*i,2,.025f,.072f,"bda14b");
        }else{
            exitGate=Node(porch,V(-half,0,0));
            var door=Node(exitGate,V(half,0,0));
            B(door,0,1.15f,0,1.28f,2.3f,.1f,Wood);
            foreach(int k in new[]{-1,1}){
                for(int j=0;j<3;j++){
                    B(door,0,.415f+.72f*j,k*.052f,1.086f,.633f,.03f,Dark);
                    B(door,0,.415f+.72f*j,k*.069f,1.019f,.567f,.03f,Oak);
                }
                Disk(door,.5f,1.03f,.11f*k,.119f,.099f,Gold);
            }
        }
    }
    void EscapeShot(float t){
        float opening=Ease(.44f,CargoExit?2.2f:1.58f,t);
        if(CargoExit)exitGate.localPosition=V(0,2.37f*opening,0);
        else exitGate.localRotation=Quaternion.Euler(0,-105*opening,0);
        if(t>=.44f&&!exitSound){exitSound=true;SoundCue(CargoExit?"clack":"door");}
        // Integrate the same acceleration for position and foot contacts. Keep
        // the run continuous across the CCTV, tracking and rear camera cuts.
        const float launch=3.76f,ramp=.69f,walkSpeed=.61f,topSpeed=4.18f;
        float sprint=Mathf.Max(0,t-launch),u=Mathf.Clamp01(sprint/ramp);
        float drive=Ease(0,1,u);
        float fastTime=sprint<ramp?ramp*u*u*u*(1-.5f*u):sprint-ramp*.5f;
        float z=-2.85f+walkSpeed*t+(topSpeed-walkSpeed)*fastTime;
        var a=heroBody.GetComponent<Actor>();
        float cadence=a.role==1?3.82f:a.easy?3.72f:a.role==2?3.94f:4.02f;
        float contacts=1.48f*t+(cadence-1.48f)*fastTime;
        float length=Mathf.Lerp(walkSpeed,topSpeed,drive)/Mathf.Lerp(1.48f,cadence,drive);
        heroBody.SetPositionAndRotation(V(.08f*Mathf.Sin(.67f*z),0,z),Quaternion.identity);
        BasePose(a,t);
        WalkCycle(a,contacts,length,1,Vector2.up,drive);
        float push=Ease(launch-.18f,launch+.26f,t)-Ease(launch+.26f,launch+1.05f,t);
        float lean=(a.role==3?10:19)*drive+7*push;
        a.bone[1].localRotation*=Quaternion.Euler(lean*.62f,0,0);
        a.bone[2].localRotation*=Quaternion.Euler(lean*.38f,0,0);
        float glance=Ease(4.69f,5.12f,t)-Ease(5.19f,5.69f,t);
        a.bone[4].localRotation*=Quaternion.Euler(-lean*.82f-(a.role==3?9*drive:0),-24*glance,0);
        if(a.easy)for(int j=0;j<2;j++)a.easy.Curl(j,.7f*drive);
        if(t<SwitchToRoad){ControlShot(t);return;}
        LeaveBooth();
        int step=Mathf.FloorToInt(contacts);
        if(runStep<0)runStep=step;
        if(step>runStep){
            runStep=step;
            cinemaSound.PlayOneShot(sounds[Footfall("road")],cfg.fx*.004f*(1-.8f*Ease(RunEnd-1.55f,RunEnd,t)));
        }
        var pos=heroBody.position;
        const float rearCut=6.32f;
        if(t<rearCut){
            float track=Ease(SwitchToRoad,rearCut,t);
            Frame(pos+V(1.21f+1.61f*track,1.23f-.34f*track,3.18f-1.82f*track),pos+V(0,1.01f,.32f),48);
        }else Frame(V(-1.62f,1.25f,5.03f+1.53f*(t-rearCut)),pos+V(0,.99f,0),39);
        fade=.4f*Ease(RunEnd-.55f,RunEnd,t);
    }
}
