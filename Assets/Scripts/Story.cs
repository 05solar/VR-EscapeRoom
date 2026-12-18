using UnityEngine;
using System.Collections.Generic;

public partial class Spring {
    const float FailureLength=15.85f,SuccessLength=28f;
    readonly Dictionary<string,(string line,float seconds,AudioClip clip)> script=new Dictionary<string,(string,float,AudioClip)>();
    float nextLine;
    Camera ShotCamera=>vr?filmCam:cam;
    void LoadStory(){
        foreach(string line in Resources.Load<TextAsset>("Story").text.Split('\n')){
            if(string.IsNullOrWhiteSpace(line))continue;
            var parts=line.Trim().TrimStart('\uFEFF').Split('|');
            float duration=float.Parse(parts[1],System.Globalization.CultureInfo.InvariantCulture);
            bool byHero=parts[0]=="powerWalk";
            bool voiced=byHero||parts[0].StartsWith("news")||parts[0].StartsWith("tv")||parts[0]=="pier"||parts[0].StartsWith("plea")||parts[0].StartsWith("protest");
            for(int i=0;i<(byHero?Run.Jobs.Length:1);i++){
                string key=byHero?parts[0]+i:parts[0];
                var clip=voiced?Resources.Load<AudioClip>("Story/"+key):null;
                if(clip)clip.LoadAudioData();
                script[key]=(parts[2],duration,clip);
            }
        }
    }
    float Say(string id){
        var cue=script[id];
        voice.Stop();voice.clip=cue.clip;
        if(!cue.clip){
            float seconds=cue.seconds>0?cue.seconds:4;
            Tell(cue.line,seconds,true);
            return seconds;
        }
        voice.volume=cfg.dialog*.01f;voice.Play();
        if(cfg.caption)Tell(cue.line,id.StartsWith("powerWalk")?Mathf.Max(cue.seconds,cue.clip.length):cue.clip.length,true);
        return cue.clip.length;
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
        ClearRuins();signedBall=brokenCamera=shards=null;
        filmMode=false;nextLine=0;
        if(wallVoice)wallVoice.Stop();
        if(filmCam)filmCam.enabled=false;
        if(voice)voice.Stop();
        if(haze){haze.gameObject.SetActive(false);Destroy(haze.gameObject);haze=null;}
        if(lakeRoot)lakeRoot.gameObject.SetActive(false);
        if(cinemaSound)cinemaSound.Stop();
        if(cam)cam.backgroundColor=C("182938");
        shoreBuilt=lastScene=recordScene=false;finalLight=verdict=stampSeal=null;
    }
    void Frame(Vector3 from,Vector3 focus,float fov){
        var c=ShotCamera;c.transform.SetPositionAndRotation(from,Quaternion.LookRotation(focus-from));
        c.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(fov*.5f*Mathf.Deg2Rad)*Mathf.Max(1,1.7778f/c.aspect));
    }
    bool lastScene,recordScene;
    static readonly string[] After={"easy","normal","hard","grad"};
    void Success(float t){
        if(r.Demolition){DemolitionShot(t);return;}
        if(t<8){
            Cue(0,0,r.result=="현관"?"front":"cargo");Cue(1,4,"motive");
            var hero=heroBody.GetComponent<Actor>();
            float step=Mathf.Min(t,3.2f),turn=Ease(2.8f,4.6f,t);
            WalkingHero(hero,t,step/.8f,.256f,1-Ease(2.55f,3.2f,t));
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
        if(t>=8&&PitchEnding){PitchFilm(t);return;}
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
        Cue(3,14.45f,Tape?"tape":memo?"radio":"report");
        Cue(4,18.55f,Tape?(memo?"both":"faculty"):memo?"dispatch":"statement");
        Cue(5,23.27f,Tape?(memo?"verdict":"film"):memo?"van":"survey");
        if(Tape&&memo&&t>=23.24f){
            Review(t-23.24f);
            fade=.37f*(1-Ease(23.24f,23.64f,t)+Ease(27.32f,28,t));return;
        }
        Recording(t-14.45f);
        fade=.37f*(1-Ease(14.45f,14.94f,t)+(Tape&&memo?Ease(22.91f,23.24f,t):Ease(27.32f,28,t)));
    }
    Transform message,verdict,stampSeal;
    void Review(float t){
        if(!verdict){
            verdict=Node(world,V(0,1,-16));
            B(verdict,0,0,-.04f,2,1.4f,.04f,Wood);
            B(verdict,0,0,0,.94f,.652f,.01f,"6dcd6bc");
            Ink(verdict,"대학원  /  졸업 작품 심사",0,.229f,.009f,.055f,Dark);
            B(verdict,0,.163f,.008f,.828f,.004f,.002f,Dark);
            Ink(verdict,"작품명     마지막 태엽",-.16f,.099f,.01f,.036f,Black);
            Ink(verdict,"제출자     302호 연구실  3인",-.104f,.025f,.01f,.036f,Black);
            Ink(verdict,"사유        시연 참가자 납치",-.112f,-.054f,.01f,.036f,Black);
            stampSeal=Node(verdict,V(.225f,-.184f,.018f));
            stampSeal.localEulerAngles=V(0,0,-9);
            foreach(int sign in new[]{-1,1}){
                B(stampSeal,0,sign*.081f,0,.371f,.008f,.003f,Red);
                B(stampSeal,sign*.182f,0,0,.008f,.162f,.003f,Red);
            }
            Ink(stampSeal,"전원 탈락",0,.003f,.005f,.067f,Red);
            stampSeal.gameObject.SetActive(false);
        }
        if(t>.99f&&!stampSeal.gameObject.activeSelf){Fx("clack");stampSeal.gameObject.SetActive(true);}
        stampSeal.localScale=Vector3.one*(1+.35f*(1-Ease(.99f,1.12f,t)));
        Frame(verdict.position+V(.05f,0,1.08f-.1f*Ease(0,4,t)),verdict.position,40);
    }
    void Recording(float t){
        if(!recordScene){
            recordScene=true;
            message=Node(world,V(0,0,-12));
            B(message,0,1,-.18f,3.4f,3,.08f,Dark);
            B(message,0,.79f,.43f,3,.08f,1.2f,Wood);
            Dial(Node(message,V(-.35f,1.16f,-.055f)),.59f,false);
            if(Tape)Model(Node(message,V(.052f,.936f,.185f),-9),TapeName);
            else if(r.Done(11))Model(Node(message,V(.052f,.921f,.235f),-9),"방송 엽서");
            else {
                var form=Node(message,V(.052f,.939f,.202f),-9);
                B(form,0,0,0,.192f,.209f,.012f,"97704b");
                B(form,0,0,.008f,.177f,.193f,.006f,"6c8bda0");
                B(form,0,.096f,.016f,.079f,.026f,.018f,Steel);
                for(int i=0;i<5;i++)B(form,0,.053f-i*.03f,.012f,.142f,.003f,.002f,Dark);
            }
            B(message,.156f,1.185f,0,.473f,.247f,.019f,"6ddd4ba");
            Ink(message,r.Done(11)?"연구실 302호\nFM 94.8":Tape?"졸업 작품\nCCTV 원본":"체험 설문지\n상 · 중 · 하",.156f,1.185f,.013f,.052f,Dark);
            B(message,.406f,.946f,.024f,.136f,.201f,.097f,Black);
            Ink(message,"REC",.406f,.976f,.077f,.032f,White);
            Fx("remote");
        }
        float pan=Ease(0,13,t);
        Frame(message.position+V(.37f-.32f*pan,1.205f,1.36f-.18f*pan),message.position+V(.026f,1.068f,.107f),38);
        if(tapeLight==null||tapeLight.parent!=message)tapeLight=Ball(message,.406f,.924f,.08f,.03f,.03f,.012f,"6ff4636");
        tapeLight.gameObject.SetActive(t%1<.61f);
    }
    Transform tapeLight;
}
