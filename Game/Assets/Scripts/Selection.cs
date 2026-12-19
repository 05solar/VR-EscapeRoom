using UnityEngine;

public partial class Spring {
    const int SelectionLayer=23;
    const float SwapDuration=.44f;
    readonly Actor[] lineup=new Actor[4];
    readonly float[] entrances=new float[4];
    static readonly string[] dialTints={"ffe586","89b9f2","eba1b4","c0adf3"};
    Transform stageRoot,showBat,showGrip,notebook,bubbleTea;
    Material dial,glint;
    AudioSource flip;
    float wheelFrom,wheelGoal,wheelAt,swapAge,dragYaw,poseClock;
    Color oldTint;

    void BuildLineup(){
        stageRoot=Node(null,V(75,0,0));stageRoot.name="Mirror lineup";
        previewRT=new RenderTexture(736,860,24){antiAliasing=2};
        previewCam=Node(stageRoot,V(0,.9f,3),180).gameObject.AddComponent<Camera>();
        previewCam.orthographic=true;previewCam.orthographicSize=1.08f;previewCam.targetTexture=previewRT;
        previewCam.cullingMask=1<<SelectionLayer;cam.cullingMask&=~(1<<SelectionLayer);
        previewCam.farClipPlane=5;previewCam.enabled=false;previewCam.stereoTargetEye=StereoTargetEyeMask.None;
        previewCam.clearFlags=CameraClearFlags.SolidColor;previewCam.backgroundColor=C("182735");
        Material ScreenPlane(bool front){
            var m=new Material(Resources.Load<Shader>("SelectionDial"));
            m.SetFloat("_Front",front?1:0);
            var plane=Shape(stageRoot,V(0,.9f,front?1.42f:-1.42f),V(2.16f*736/860,2.16f,1),White,PrimitiveType.Quad,false);
            plane.GetComponent<Renderer>().sharedMaterial=m;
            return m;
        }
        dial=ScreenPlane(false);glint=ScreenPlane(true);
        flip=stageRoot.gameObject.AddComponent<AudioSource>();
        flip.clip=sounds["swing"];flip.playOnAwake=false;
        for(int i=0;i<lineup.Length;i++){
            lineup[i]=Figure(stageRoot,Vector3.zero,i).GetComponent<Actor>();
            lineup[i].gameObject.SetActive(false);
        }
        // Props belong to the preview actors only. Selection never grants inventory items.
        bubbleTea=BubbleTea(lineup[0].transform);
        var slugger=lineup[1];
        slugger.hands[1].gameObject.SetActive(false);
        showBat=Node(slugger.transform,Vector3.zero);
        Bat(Node(showBat,V(0,.302f,0)));
        showGrip=Art(showBat,"hand-gripping-pose",V(-.004f,.003f,-.116f),V(.107f,.172f,.088f));
        FitGrip(showGrip);showGrip.localRotation=Quaternion.LookRotation(Vector3.left,Vector3.forward);
        notebook=Node(lineup[3].transform,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            var leaf=Node(notebook,Vector3.zero);
            leaf.localEulerAngles=V(0,0,side*12);
            B(leaf,.079f*side,0,0,.161f,.008f,.214f,"32516b");
            B(leaf,.078f*side,.014f,0,.149f,.022f,.205f,"eddfc1");
            for(int j=0;j<9;j++)B(leaf,.075f*side,.026f,.071f-.016f*j,j%3==0?.073f:.115f,.001f,.002f,"8e8174");
        }
        B(notebook,0,.012f,.097f,.009f,.004f,.08f,"b33442");
        foreach(var child in stageRoot.GetComponentsInChildren<Transform>(true))child.gameObject.layer=SelectionLayer;
    }
    void Preview(){
        if(!stageRoot)BuildLineup();
        stageRoot.gameObject.SetActive(true);
        wheelGoal=wheelAt=wheelFrom=pick;
        oldTint=C(dialTints[pick]);
        swapAge=SwapDuration;poseClock=dragYaw=0;
        for(int i=0;i<lineup.Length;i++)entrances[i]=0;
        RenderLineup(0);
    }
    void ChangeAppearance(int step){
        oldTint=dial.GetColor("_Tone");
        wheelFrom=wheelAt;wheelGoal+=step;
        pick=(pick+step+lineup.Length)%lineup.Length;
        entrances[pick]=poseClock;
        swapAge=dragYaw=0;
        flip.pitch=step>0?1.12f:1.03f;
        flip.volume=.24f*cfg.fx*.01f;
        flip.Play();
    }
    void RenderLineup(float dt){
        swapAge+=dt;poseClock+=dt;
        float p=Mathf.Clamp01(swapAge/SwapDuration),move=Ease(0,.8f,p);
        float dir=Mathf.Sign(wheelGoal-wheelFrom);
        float settle=vr?0:.041f*Ease(.52f,.78f,p)*(1-Ease(.78f,1,p));
        wheelAt=Mathf.Lerp(wheelFrom,wheelGoal,move)+settle*dir;
        float streak=Ease(.02f,.29f,p)*(1-Ease(.48f,.82f,p));
        var motion=new Vector4(poseClock,move,dir,vr?0:streak);
        var tint=Color.Lerp(oldTint,C(dialTints[pick]),move);
        dial.SetColor("_Tone",tint);glint.SetColor("_Tone",tint);
        dial.SetFloat("_Turn",wheelAt);dial.SetVector("_Motion",motion);glint.SetVector("_Motion",motion);
        float powerAge=poseClock-entrances[0];
        float gold=pick==0?(vr?1:Ease(.18f,.77f,p)):0;
        var energy=new Vector4(gold,Charge(powerAge%4.8f),powerAge,vr?.32f:1);
        dial.SetVector("_Energy",energy);glint.SetVector("_Energy",energy);
        for(int i=0;i<lineup.Length;i++){
            var a=lineup[i];
            // The camera looks towards -Z. Increasing local X moves a figure to screen left.
            float offset=Mathf.Repeat(wheelAt-i+2,4)-2;
            bool visible=vr?i==pick:Mathf.Abs(offset)<1.18f;
            if(a.gameObject.activeSelf!=visible)a.gameObject.SetActive(visible);
            if(!visible)continue;
            if(vr)offset=0;
            float away=Mathf.Min(1,Mathf.Abs(offset));
            var root=a.transform;
            root.localPosition=V(offset*1.55f,.044f*away,-.22f*away);
            root.localScale=Vector3.one*(1-.14f*away);
            root.localEulerAngles=V(0,(i==0?0:i==1?-16:10)+52*offset+(i==pick?dragYaw:0),0);
            ShowcasePose(a,poseClock-entrances[i]);
        }
        previewCam.Render();
    }
    void DisposeLineup(){
        if(stageRoot)Destroy(stageRoot.gameObject);
        if(previewRT){previewRT.Release();Destroy(previewRT);}
        if(dial)Destroy(dial);if(glint)Destroy(glint);
    }

    static float Charge(float t)=>Ease(.51f,.88f,t)*(1-Ease(3.35f,4.47f,t));
    Transform BubbleTea(Transform parent){
        var t=Node(parent,Vector3.zero);t.name="흑당 버블티";
        Rod(t,0,0,0,.133f,.202f,"cf8d5b");
        Rod(t,0,.069f,0,.137f,.074f,"f1c493");
        Rod(t,0,-.097f,0,.138f,.024f,"754135");
        for(int i=0;i<38;i++){
            float a=i*2.39996f;
            Ball(t,.064f*Mathf.Cos(a),-.089f+.017f*(i%3),.064f*Mathf.Sin(a),.023f,.024f,.023f,"271520");
        }
        Rod(t,0,.108f,0,.159f,.016f,"fff0d7");
        Ball(t,0,.11f,0,.143f,.059f,.143f,"f2e8da");
        Rod(t,0,.176f,0,.021f,.152f,"bc234e").localEulerAngles=V(-9,0,13);
        Disk(t,0,.036f,.066f,.063f,.008f,"843847");
        Disk(t,0,.036f,.071f,.043f,.006f,"ffdda1");
        return t;
    }
    void ShowcasePose(Actor a,float t){
        BasePose(a,t);
        var b=a.bone;var root=a.transform;
        float breath=Mathf.Sin(t*2.3f),sway=Mathf.Sin(t*1.58f);
        b[2].localRotation*=Quaternion.Euler(breath,2*sway,0);
        b[4].localRotation*=Quaternion.Euler(1.7f*breath,5*Mathf.Sin(t*1.24f),1.6f*sway);
        // Wrist targets and elbow planes are relative to the figure, including during drag.
        void Hand(int side,Vector3 goal,Vector3 pole,Vector3 fingers,Vector3 normal){
            ReachPoint(a,side,root.TransformPoint(goal),root.TransformDirection(pole),1);
            var palm=a.hands[side];
            palm.rotation=root.rotation*Quaternion.LookRotation(Vector3.ProjectOnPlane(normal,fingers),fingers);
            palm.position=b[7+3*side].position-palm.up*.037f;
        }
        if(a.role==0){
            float cycle=t%4.8f;
            float power=Charge(cycle);
            float brace=Ease(0,.54f,cycle)*(1-Ease(.57f,.84f,cycle));
            float burst=Ease(.57f,.77f,cycle)*(1-Ease(.77f,1.37f,cycle));
            float tremble=(vr?0:.006f)*Mathf.Sin(41*t)*(brace+power*.35f);
            b[2].localRotation*=Quaternion.Euler(12*brace-7*power-4*burst,9*power-8*brace,3*brace);
            b[4].localRotation*=Quaternion.Euler(14*brace-9*burst+5*power,-11*power,3*sway);
            b[11].localRotation=Quaternion.Euler(-10*brace,0,-7);
            b[14].localRotation=Quaternion.Euler(-10*brace,0,7);
            b[12].localRotation=b[15].localRotation=Quaternion.Euler(20*brace,0,0);
            b[0].localPosition+=V(0,-.011f-.015f*brace,0);
            float swing=Mathf.Sin(power*Mathf.PI);
            var fistAt=V(-.37f-.058f*power-.206f*swing+.12f*brace+tremble,
                1.063f+.66f*power+.073f*burst+.154f*brace+.015f*breath,.22f+.17f*brace-.16f*power+.085f*swing);
            ReachPoint(a,0,root.TransformPoint(fistAt),root.TransformDirection(V(-1,-.41f,-.08f)),1);
            b[7].localRotation=Quaternion.Euler(4,-30,-12);
            a.easy.Curl(0,.96f);
            // Keep the cup upright while the shoulders and the opposite fist move.
            bubbleTea.localPosition=V(.366f+.043f*power,1.185f+.102f*power+.017f*breath,.433f);
            var direction=root.TransformDirection(V(-.69f,0,.73f).normalized);
            var grip=Quaternion.LookRotation(root.up,-direction);
            ReachPoint(a,1,bubbleTea.position-grip*V(-.048f,-.094f,0)*root.localScale.x,root.right-root.up,1);
            a.hands[1].rotation=grip;a.easy.Curl(1,.5f);
            a.easy.Drape(a);
        }else if(a.role==1){
            // Rest the bat over one shoulder, then lift it to a ready position.
            float f=t%4.6f;
            float ready=Ease(1.52f,2.19f,f)*(1-Ease(2.7f,3.57f,f));
            b[2].localRotation*=Quaternion.Euler(3*ready,-8-12*ready,0);
            b[4].localRotation*=Quaternion.Euler(1+4*ready,18+10*ready,-4);
            showBat.localPosition=V(.292f-.04f*ready,1.259f+.069f*ready+.015f*breath,.34f);
            showBat.localRotation=Quaternion.Euler(-46+17*ready+3*sway,0,-8-16*ready);
            ReachPoint(a,1,showGrip.TransformPoint(V(.035f,.45f,-.175f)),root.TransformDirection(V(.65f,-1,0)),1);
            Hand(0,V(-.222f,1.082f+.016f*sway,.095f),V(-1,-.3f,-.4f),V(.43f,-1,.12f),Vector3.right);
        }else if(a.role==2){
            // Varsity jacket: lean to one side and greet the player with a loose wave.
            float f=t%4.35f;
            float wave=Ease(.15f,.84f,f)*(1-Ease(2.28f,3.04f,f));
            float flick=wave*Mathf.Sin((f-.75f)*8.6f);
            b[2].localRotation*=Quaternion.Euler(1,-8,-4+2*wave);
            b[4].localRotation*=Quaternion.Euler(-4+3*flick,3,7*wave);
            Hand(1,V(.202f,1.018f+.01f*sway,.12f),V(1,-.2f,-.65f),V(-.43f,-.9f,.23f),Vector3.left);
            Hand(0,V(-.347f+.033f*flick,1.006f+.487f*wave,.221f+.078f*wave+.085f*Mathf.Sin(wave*Mathf.PI)),V(-.4f,-1,-.28f),
                Vector3.Slerp(V(.12f,-.81f,.56f),V(.32f*flick,1,.06f),wave),Vector3.Lerp(Vector3.right,Vector3.forward,wave));
        }else{
            // Lower the head into the fingertips, then glance back up.
            float f=t%5.4f;
            float think=Ease(.1f,1.22f,f)*(1-Ease(3.35f,4.54f,f));
            b[2].localRotation*=Quaternion.Euler(4*think,-8,3);
            b[4].localRotation*=Quaternion.Euler(11*think,4*think,-6*think);
            Hand(0,V(-.142f,1.085f+.012f*sway,.31f),V(-.55f,-1,-.23f),V(.95f,.18f,.31f),Vector3.up);
            notebook.localPosition=root.InverseTransformPoint(b[7].position)+V(.111f,.051f,.054f);
            notebook.localEulerAngles=V(-19+1.7f*breath,-9,3);
            var temple=root.InverseTransformPoint(b[4].position)+V(.147f,-.068f,.13f);
            Hand(1,Vector3.Lerp(V(.147f,1.227f,.307f),temple,think)+V(0,.009f*think*Mathf.Sin(12*t),.092f*Mathf.Sin(think*Mathf.PI)),
                V(.3f,-1,.32f),Vector3.Slerp(V(-.74f,-.12f,.32f),V(-.52f,1,-.12f),think),Vector3.left);
        }
    }
}
