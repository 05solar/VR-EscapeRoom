using UnityEngine;

public partial class Spring {
    const float WashDuration=3.65f;
    readonly Transform[] sinkDrops=new Transform[22];
    Transform splash;
    Vector3 streamHome,streamScale;

    void StartHandWash(){
        // Frame the stream independently of the direction the faucet was clicked from.
        bathAnchor=tapStream.position;
        bathFacing=Quaternion.LookRotation(-tap.transform.forward);
        streamHome=tapStream.localPosition;streamScale=tapStream.localScale;
        bathCam.fieldOfView=48;
        splash=Node(tap.transform,Vector3.zero);
        for(int i=0;i<sinkDrops.Length;i++){
            var d=sinkDrops[i]=Ball(splash,0,0,0,.004f,.009f,.004f,"c0e5f2");
            d.gameObject.layer=2;
        }
        if(inHand)inHand.gameObject.SetActive(false);
        club.gameObject.SetActive(false);
    }
    void ClearHandWash(){
        tapOn=false;
        if(splash){splash.gameObject.SetActive(false);Destroy(splash.gameObject);}
        if(tapStream){tapStream.localPosition=streamHome;tapStream.localScale=streamScale;}
        if(inHand)inHand.gameObject.SetActive(true);
        if(club)club.gameObject.SetActive(r.held=="야구방망이");
        if(handRig)UpdateHands();
    }
    void PoseHandWash(float t){
        float reach=Ease(.04f,.69f,t)*(1-Ease(3.01f,3.62f,t));
        float rub=Ease(.64f,1.05f,t)*(1-Ease(2.13f,2.6f,t));
        float rinse=Ease(2.25f,2.62f,t)*(1-Ease(2.94f,3.36f,t));
        float stroke=Mathf.Sin((t-.93f)*14.6f);
        var frame=bathFacing;
        var center=bathAnchor+frame*V(.042f*Mathf.Sin(t*9)*rinse,.007f*Mathf.Sin(t*8),-.009f);
        var cameraPos=bathAnchor+frame*V(-.117f,.513f-.035f*reach,-.442f+.054f*reach);
        var look=bathAnchor+frame*V(0,0,-.021f);
        bathCam.transform.SetPositionAndRotation(cameraPos,Quaternion.LookRotation(look-cameraPos));
        var roll=Quaternion.AngleAxis(40*rub*Mathf.Sin(4.2f*t),Vector3.forward);
        bool easy=r.hero==0;
        if(easy)armView.transform.SetPositionAndRotation(cameraPos,frame);
        for(int j=0;j<2;j++){
            int i=vr&&usingLeft?j:1-j,s=i==0?-1:1;
            var open=V(s*(.17f-(easy?.109f:.12f)*reach),-.049f*(1-reach),-.34f*(1-reach)-.012f);
            var contact=roll*V(s*(easy?.029f:.024f),.004f*s*Mathf.Cos(t*14.6f),s*.034f*stroke);
            var point=center+frame*Vector3.Lerp(open,contact,rub);
            var ready=Quaternion.Euler(9,-s*(19-8*reach),-s*(18+26*reach-39*rinse));
            var together=roll*Quaternion.Euler(3,-s*11,-s*90);
            var rot=frame*Quaternion.Slerp(ready,together,rub);
            var elbow=bathAnchor+frame*V(s*.265f,-.068f,-.417f);
            if(easy){
                var handRot=rot*Quaternion.Euler(0,0,s*90)*Quaternion.Euler(-90,0,0);
                PoseEasyArm(i,point-handRot*V(s*.011f,-.097f,0),handRot,elbow,.024f+.08f*rinse,frame);
            }else{
                var tform=j==0?handRig:offHand;
                tform.SetPositionAndRotation(point,rot);
                grips[j].gameObject.SetActive(false);palms[j].gameObject.SetActive(true);
                palms[j].parent.localRotation=Quaternion.identity;
                var wrist=palms[j].TransformPoint(V(0,.31f,0));
                var axis=elbow-wrist;
                sleeves[j].SetPositionAndRotation(wrist,Quaternion.LookRotation(Vector3.Cross(frame*Vector3.right,axis),axis));
                sleeves[j].localScale=V(1,Mathf.Clamp(axis.magnitude/.32f,.8f,1.58f),1);
            }
        }
        // End the stream on the hands and scatter droplets into the basin.
        float wet=Ease(.45f,.68f,t)*(1-Ease(3.04f,3.27f,t));
        float cut=wet*(.078f+.012f*rub+.004f*stroke);
        tapStream.localPosition=streamHome+Vector3.up*cut;
        tapStream.localScale=streamScale-Vector3.up*cut;
        splash.gameObject.SetActive(wet>.01f);
        for(int k=0;k<sinkDrops.Length;k++){
            float a=k*2.4f,age=Mathf.Repeat(t*4.9f+k*.618f,1)*.204f;
            var velocity=V(Mathf.Sin(a)*.42f,.31f+.18f*Mathf.Sin(k*1.7f),Mathf.Cos(a)*.34f);
            var drop=sinkDrops[k];
            drop.position=bathAnchor+frame*(V(0,.03f,0)+velocity*age-Vector3.up*4.9f*age*age);
            drop.up=frame*(velocity-Vector3.up*9.8f*age);
        }
    }
}

