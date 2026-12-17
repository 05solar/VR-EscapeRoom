using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    const float FailureLength=20.1f,SuccessLength=28f;
    readonly Dictionary<string,(string line,float pitch,AudioClip clip)> script=new Dictionary<string,(string,float,AudioClip)>();
    float nextLine;
    Camera ShotCamera=>vr?filmCam:cam;
    void LoadStory(){
        foreach(string line in Resources.Load<TextAsset>("Story").text.Split('\n')){
            if(string.IsNullOrWhiteSpace(line))continue;
            var parts=line.Trim().TrimStart('\uFEFF').Split('|');
            script[parts[0]]=(parts[2],float.Parse(parts[1],System.Globalization.CultureInfo.InvariantCulture),Resources.Load<AudioClip>("Story/"+parts[0]));
        }
        FilmSounds();
    }
    float Say(string id,bool onTV=false){
        var cue=script[id];voice.Stop();voice.clip=cue.clip;
        voice.pitch=cue.pitch;voice.volume=cfg.dialog*.01f;
        voice.spatialBlend=onTV?.52f:0;voice.minDistance=4;
        if(onTV)voice.transform.position=screen.position;
        float duration=cue.clip?cue.clip.length/cue.pitch:4;
        if(cue.clip)voice.Play();
        if(cfg.caption||!cue.clip)Tell(cue.line,duration);
        return duration;
    }
    void Cue(int index,float at,string id){
        if(elapsed<at||subIndex>=index)return;
        subIndex=index;Say(id);
    }
    void EnableScreen(){
        if(!vr)return;
        filmMode=true;pin=true;
        if(!filmRT){
            filmRT=new RenderTexture(1280,720,24);
            filmCam=Node(null,Vector3.zero).gameObject.AddComponent<Camera>();
            filmCam.stereoTargetEye=StereoTargetEyeMask.None;filmCam.targetTexture=filmRT;
            filmCam.nearClipPlane=.023f;filmCam.farClipPlane=60;
            filmCam.cullingMask&=~((1<<5)|(1<<ComfortLayer)|(1<<StudioLayer)|(1<<ReflectionLayer));
        }
        filmCam.clearFlags=CameraClearFlags.SolidColor;filmCam.backgroundColor=cam.backgroundColor;
        filmCam.enabled=true;
    }
    void StopCinema(){
        filmMode=false;nextLine=0;
        if(filmCam)filmCam.enabled=false;
        if(voice)voice.Stop();
        if(haze){haze.gameObject.SetActive(false);Destroy(haze.gameObject);haze=null;}
        if(lakeRoot)lakeRoot.gameObject.SetActive(false);
        if(cinemaSound)cinemaSound.Stop();
        if(cam)cam.backgroundColor=C("182938");
        shoreBuilt=lastScene=recordScene=heardKnocks=false;finalLight=null;twin=null;
    }
    void Frame(Vector3 from,Vector3 focus,float fov){
        var c=ShotCamera;c.transform.SetPositionAndRotation(from,Quaternion.LookRotation(focus-from));
        c.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(fov*.5f*Mathf.Deg2Rad)*Mathf.Max(1,1.7778f/c.aspect));
    }
    void MessageShot(float t){
        Cue(0,-6.53f,"phone");Cue(1,-3.52f,"answer");
        float k=Ease(-6.52f,0,t);
        foreach(var actor in robes)actor.gameObject.SetActive(t>=-.07f);
        var a=heroBody.GetComponent<Actor>();
        heroBody.SetPositionAndRotation(V(0,0,3.65f),Quaternion.Euler(0,146+34*k,0));
        BasePose(a,t+6.52f);
        a.bone[4].localRotation*=Quaternion.Euler(8-13*k,-34*k,0);
        Frame(V(1.2f,1.6f,1.4f+.48f*k),V(.26f,1.39f,3.65f),38);
        fade=Mathf.Max(fade,.37f*Ease(-.21f,-.06f,t));
    }
    bool lastScene,recordScene;
    static readonly string[] After={"easy","normal","hard","grad"};
    void Success(float t){
        if(t<8){
            Cue(0,0,r.result=="현관"?"front":"cargo");Cue(1,4,"deny");
            var hero=heroBody.GetComponent<Actor>();
            float step=Mathf.Min(t,3.2f),turn=Ease(2.8f,4.6f,t);
            BasePose(hero,step,t<3.2f?1:0);
            heroBody.SetPositionAndRotation(V(0,0,3.8f-step*.32f),Quaternion.Euler(0,165-127*turn,0));
            hero.bone[4].localRotation*=Quaternion.Euler(1,-33*Ease(2.1f,3,t),0);
            for(int i=0;i<3;i++){
                var actor=robes[i].GetComponent<Actor>();
                BasePose(actor,t+.3f*i,t<2?1:0);
                robes[i].position=V(.76f*i-.75f,0,6.1f+i*.46f+Mathf.Min(2,t)*.16f);
                robes[i].localEulerAngles=V(0,180+(i==2?25:-12)*turn,0);
                actor.bone[4].localRotation=Quaternion.Euler(5+2*Mathf.Sin(t*3),i==2?15:-18,0);
            }
            Frame(Vector3.Lerp(V(2.18f,1.5f,1.14f),V(1.12f,1.55f,1.48f),Ease(0,5,t)),V(0,1.03f,4.5f),47);
            if(t>7.45f)fade=.37f*Ease(7.45f,7.95f,t);
            return;
        }
        if(t<14.45f){
            if(!lastScene){
                lastScene=true;LastShot();
            }
            Cue(2,8,After[r.hero]);
            var survivor=heroBody.GetComponent<Actor>();BasePose(survivor,t);
            if(r.hero==0){
                var youngest=robes[0].GetComponent<Actor>();
                BasePose(youngest,t);
                ReachPoint(youngest,0,V(2.11f,1.42f,1.99f),Vector3.down,Ease(8,9.63f,t));
            }else if(r.hero==3){
                ReachPoint(survivor,0,survivor.bone[4].TransformPoint(V(-.174f,-.051f,.125f)),Vector3.down,1);
            }
            if(finalLight)finalLight.GetComponent<Renderer>().sharedMaterial=Mat(t%1>.5?"6f64839":"64580ff");
            fade=.37f*(1-Ease(8,8.43f,t)+Ease(14,14.44f,t));
            return;
        }
        bool memo=r.Done(11);
        if((Tape||memo)&&t>21.76f&&!heardKnocks){heardKnocks=true;SoundCue("knocks");}
        Cue(3,14.45f,Tape?"tape":memo?"radio":"missing");
        Cue(4,18.55f,Tape?(memo?"both":"knock"):memo?"both":"request");
        Cue(5,23.27f,Tape&&memo?"safe":Tape||memo?"rescue":"wait");
        if(Tape&&memo&&t>=23.24f){
            Reunion(t-23.24f);
            fade=.37f*(1-Ease(23.24f,23.64f,t)+Ease(27.32f,28,t));return;
        }
        Recording(t-14.45f,false);
        fade=.37f*(1-Ease(14.45f,14.94f,t)+(Tape&&memo?Ease(22.91f,23.24f,t):Ease(27.32f,28,t)));
    }
    Transform message,twin;
    bool heardKnocks;
    void Reunion(float t){
        if(!twin){
            BuildWorld("forest");
            foreach(var figure in robes)figure.gameObject.SetActive(false);
            twin=Figure(world,Vector3.zero,r.hero);
            var tint=new MaterialPropertyBlock();
            tint.SetColor("_Color",new Color(.64f,.8f,.92f));
            foreach(var skin in twin.GetComponentsInChildren<SkinnedMeshRenderer>())skin.SetPropertyBlock(tint);
        }
        var meet=Ease(.14f,1.97f,t);
        for(int j=0;j<2;j++){
            var targetBody=j==0?heroBody:twin;
            var a=targetBody.GetComponent<Actor>();float side=j==0?-1:1;
            targetBody.SetPositionAndRotation(V(side*(.57f-.2f*meet),0,3.75f),Quaternion.Euler(0,-side*(81-56*Ease(2.75f,4.6f,t)),0));
            BasePose(a,t+.31f*j);
            a.bone[4].localRotation*=Quaternion.Euler(15-16*meet,side*14,side*3);
            ReachPoint(a,j,V(side*.018f,a.height*.591f,3.864f),Vector3.down+side*Vector3.right,meet);
            if(a.easy)a.easy.Curl(j,.47f*meet);
        }
        Frame(V(1.06f-.85f*meet,1.41f,6.54f-.65f*meet),V(0,1.37f,3.75f),40);
    }
    void Recording(float t,bool failure){
        if(!recordScene){
            recordScene=true;
            message=Node(world,V(0,0,-12));
            B(message,0,1,-.18f,3.4f,3,.08f,Dark);
            B(message,0,.79f,.43f,3,.08f,1.2f,Wood);
            Dial(Node(message,V(-.35f,1.16f,-.055f)),.59f,false);
            var tape=Node(message,V(.052f,.936f,.185f),-9);
            Model(tape,"녹음테이프");
            B(message,.156f,1.185f,0,.473f,.247f,.019f,Cream);
            Ink(message,failure?"다음 사연\n숲길 벤치":r.Done(11)?"세 남매의 집\nFM 94.6":"실종자  은재\n목격자 수배",.156f,1.185f,.013f,.052f,Dark);
            B(message,.406f,.946f,.024f,.136f,.201f,.097f,Black);
            Ink(message,"REC",.406f,.976f,.077f,.032f,White);
            Fx("clack");
        }
        float pan=Ease(0,failure?4.3f:13,t);
        Frame(message.position+V(.37f-.32f*pan,1.205f,1.36f-.18f*pan),message.position+V(.026f,1.068f,.107f),38);
        if(tapeLight==null||tapeLight.parent!=message)tapeLight=Ball(message,.406f,.924f,.08f,.03f,.03f,.012f,"6ff4636");
        tapeLight.gameObject.SetActive(t%1<.61f);
    }
    Transform tapeLight;
}
