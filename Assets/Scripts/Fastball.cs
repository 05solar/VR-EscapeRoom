using UnityEngine;

public partial class Spring {
    bool PitchEnding=>r.hero==1&&!Tape&&!r.Done(11)&&!r.Demolition&&r.result!="시간 초과";
    Transform signedBall,brokenCamera,shards;
    int pitchBeat;
    static readonly Vector3 BallStart=new Vector3(1.81f,.535f,3);
    static readonly Vector3 Lens=new Vector3(.38f,1.44f,6.3f);
    Transform Baseball(){
        var ball=Node(world,BallStart);
        Ball(ball,0,0,0,.091f,.091f,.091f,White);
        for(int i=0;i<38;i++){
            float a=i*2*Mathf.PI/38;
            foreach(int s in new[]{-1,1}){
                float y=s*(.023f+.008f*Mathf.Cos(a*2));
                float radius=Mathf.Sqrt(.0457f*.0457f-y*y);
                var stitch=B(ball,radius*Mathf.Sin(a),y,radius*Mathf.Cos(a),.0018f,.005f,.0019f,Red);
                stitch.localRotation=Quaternion.Euler(0,i*360f/38,s*29);
            }
        }
        Ink(ball,"참가자 17호",0,0,.046f,.0105f,Black);
        return ball;
    }
    void PitchBeat(int index,string sound){
        if(pitchBeat>=index)return;
        pitchBeat=index;SoundCue(sound);
    }
    void CameraRig(Transform t){
        B(t,0,0,0,.31f,.183f,.18f,Black);
        B(t,-.094f,0,0,.11f,.208f,.202f,Dark);
        Disk(t,.036f,0,.132f,.162f,.166f,Steel);
        Disk(t,.036f,0,.212f,.141f,.026f,Black);
        Disk(t,.036f,0,.228f,.106f,.016f,"24333d");
        Disk(t,-.105f,.041f,.11f,.021f,.013f,"6f33025");
        B(t,0,.126f,0,.23f,.022f,.044f,Steel);
        foreach(float x in new[]{-.10f,.10f})B(t,x,.107f,0,.02f,.045f,.042f,Steel);
    }
    void PitchEvidence(float t){
        if(!brokenCamera){
            if(shards)shards.gameObject.SetActive(false);
            signedBall.gameObject.SetActive(true);
            brokenCamera=Node(world,V(0,0,-15));
            var desk=brokenCamera;
            B(desk,0,.77f,0,3.6f,.1f,1.6f,Oak);
            B(desk,0,1.73f,-.73f,4,2,.12f,"30434c");
            var device=Node(desk,V(.213f,.926f,.131f),-14);
            CameraRig(device);
            for(int i=0;i<8;i++){
                var crack=Node(device,V(.036f,0,.238f));
                crack.localEulerAngles=V(0,0,46*i);
                B(crack,0,.024f,0,.0014f,.046f,.002f,Cream);
                B(crack,.006f,.029f,0,.001f,.015f,.001f,White).localEulerAngles=V(0,0,-48);
            }
            for(int i=0;i<18;i++)B(desk,.152f+.165f*Mathf.Cos(i*2),.824f,.462f+.119f*Mathf.Sin(i*5),.022f,.004f,.011f,Glass).localEulerAngles=V(0,29*i,0);
            var file=Node(desk,V(-.155f,.828f,.255f),12);
            B(file,0,0,0,.349f,.014f,.45f,Cream);
            B(file,0,.01f,0,.306f,.008f,.418f,"6d6d1bb");
            var sign=Node(desk,V(-.125f,.994f,-.056f),6);
            B(sign,0,0,0,.439f,.306f,.018f,"6d5daca");
            Ink(sign,"증거물   17",0,.096f,.012f,.045f,Black);
            B(sign,0,.047f,.012f,.366f,.004f,.002f,Dark);
            Ink(sign,"카메라 1대  ·  야구공 1개",0,.008f,.012f,.027f,Black);
            Ink(sign,"메모리 카드 복구 완료",0,-.061f,.012f,.029f,Red);
            signedBall.position=desk.position+V(-.136f,.89f,.302f);
            signedBall.rotation=Quaternion.Euler(-22,13,0);
            var card=Node(desk,V(.001f,.837f,.423f),19);
            B(card,0,0,0,.046f,.007f,.061f,Black);B(card,0,.004f,-.006f,.041f,.001f,.036f,Red);
        }
        float push=Ease(20.7f,27.9f,t);
        Frame(brokenCamera.position+V(-.21f+.32f*push,1.29f-.11f*push,1.16f-.11f*push),
              brokenCamera.position+V(.03f,.976f,.155f),32);
    }
    void PitchFilm(float t){
        if(!signedBall){
            foreach(var robe in robes)robe.gameObject.SetActive(false);
            signedBall=Baseball();pitchBeat=0;
        }
        Cue(2,8,"normal");Cue(3,11.43f,"interview");Cue(4,14.55f,"fastball");
        Cue(5,20.52f,"memoryCard");Cue(6,23.55f,"speed");Cue(7,25.48f,"arrest");
        if(t>=20.46f){
            PitchEvidence(t);
            fade=1-Ease(20.46f,20.88f,t)+Ease(27.57f,28,t);return;
        }
        var a=heroBody.GetComponent<Actor>();var b=a.bone;
        BasePose(a,t);
        float take=Ease(10.38f,11.53f,t),step=Ease(11.03f,13.91f,t);
        float coil=Ease(14.45f,16.14f,t),drive=Ease(16.18f,16.88f,t);
        float whip=Ease(16.67f,16.99f,t),follow=Ease(16.98f,17.63f,t),relax=Ease(17.68f,19.64f,t);
        var root=V(1.344f-.93f*step,0,2.96f+.59f*drive);
        heroBody.SetPositionAndRotation(root,Quaternion.Euler(0,68*(1-take)+47*coil-66*drive+19*relax,0));
        float bend=1-take;
        b[0].localPosition+=V(.093f*coil-.12f*drive,-.255f*bend-.095f*drive,0);
        b[1].localRotation*=Quaternion.Euler(36*bend+22*follow-17*relax,13*coil-26*drive,0);
        b[4].localRotation*=Quaternion.Euler(14*bend,-43*coil+61*drive,-5*coil);
        b[11].localRotation=Quaternion.Euler(-48*bend-78*coil+53*drive,0,-9*drive);
        b[12].localRotation=Quaternion.Euler(86*bend+108*coil-84*drive,0,0);
        b[14].localRotation=Quaternion.Euler(-43*bend+18*drive,0,0);
        b[15].localRotation=Quaternion.Euler(85*bend+23*follow,0,0);
        // Shift the weight onto the front foot, then plant both feet again.
        float shuffle=Mathf.Sin(4*Mathf.PI*step);
        b[11].localRotation*=Quaternion.Euler(13*shuffle,0,0);
        b[12].localRotation*=Quaternion.Euler(19*Mathf.Max(0,-shuffle),0,0);
        b[14].localRotation*=Quaternion.Euler(-13*shuffle,0,0);
        b[15].localRotation*=Quaternion.Euler(19*Mathf.Max(0,shuffle),0,0);
        b[0].position+=Vector3.up*Mathf.Clamp(.089f-Mathf.Min(b[13].position.y,b[16].position.y),-.18f,.16f);
        var grip=Vector3.Lerp(BallStart,root+V(.19f,1.37f,.295f),take);
        grip=Vector3.Lerp(grip,root+V(.52f,1.73f,-.38f),coil);
        grip=Vector3.Lerp(grip,root+V(.21f,2.014f,.403f),whip);
        grip=Vector3.Lerp(grip,root+V(-.295f,.99f,.36f),follow);
        grip=Vector3.Lerp(grip,root+V(.294f,.85f,.035f),relax);
        ReachPoint(a,1,grip+V(.027f,.013f,-.074f),V(1,-.65f+.97f*coil,-.5f),1);
        ReachPoint(a,0,root+Vector3.Lerp(V(-.14f,1.29f,.323f),V(-.29f,.996f,.22f),drive),V(-1,-.45f,0),1-bend);
        var fingers=(grip-b[10].position).normalized;
        var palm=a.hands[1];
        palm.rotation=Quaternion.FromToRotation(palm.up,fingers)*palm.rotation;
        var view=V(1.32f,.754f,3.32f);
        if(t<16.99f){
            signedBall.position=t<10.5f?BallStart:b[10].position+fingers*.077f;
            signedBall.rotation=Quaternion.LookRotation(view-BallStart)*Quaternion.Euler(0,take*90,0);
        }else{
            PitchBeat(2,"wind");
            float flight=Mathf.Clamp01((t-16.99f)/.45f);
            signedBall.position=Vector3.Lerp(V(.59f,1.995f,3.94f),Lens,flight)+Vector3.up*(.98f*flight*(1-flight));
            signedBall.rotation=Quaternion.Euler(530*flight,81*flight,31*flight);
        }
        if(t>10.61f&&t<11.03f)PitchBeat(1,"pickup");
        if(t<10.5f)Frame(view+V(.13f,0,-.061f)*Ease(8,10.5f,t),BallStart,22);
        else if(t<13.7f)Frame(V(-.46f,1.32f,4.91f),root+V(.22f,1.21f-.34f*bend,.05f),44);
        else if(t<16.52f)Frame(V(-1.27f,1.24f,5.71f),root+V(0,1.078f,0),43);
        else{
            var camera=ShotCamera;
            float crash=Ease(17.416f,18.09f,t);
            Frame(Lens-V(0,1.305f*crash,0),V(.42f,1.32f-.85f*crash,3.36f),45);
            camera.transform.Rotate(0,0,crash*65);
            if(t>=17.416f){
                PitchBeat(3,"glass");signedBall.gameObject.SetActive(false);
                if(!shards){
                    shards=Node(world,Vector3.zero);
                    for(int i=0;i<11;i++){
                        var spoke=Node(shards,Vector3.zero);
                        spoke.localEulerAngles=V(0,0,i*33);
                        B(spoke,0,.031f,0,.00032f,.062f,.0003f,White);
                        B(spoke,.008f,.068f,0,.00039f,.023f,.0003f,Glass).localEulerAngles=V(0,0,-40);
                    }
                }
                shards.SetPositionAndRotation(camera.transform.TransformPoint(V(.017f,.01f,.18f)),camera.transform.rotation);
            }
        }
        fade=.42f*(1-Ease(8,8.32f,t))+Ease(19.8f,20.44f,t);
    }
}
