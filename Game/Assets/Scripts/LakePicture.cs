using UnityEngine;

public partial class Spring {
    // The drawer and its close-up share the same reflection order.
    const float LakeSpan=1.32f,LightBeat=.91f;
    readonly Material[] etching=new Material[10];
    readonly Transform[] cabinetWater=new Transform[3];
    sealed class LakeView {
        public Transform door,card;
        public Transform[] tiles=new Transform[3];
        public Renderer[] jewels=new Renderer[Run.ShoreLights.Length];
        public int selected=-1,first=-1,second=-1,played=-1,tapped=-1;
        public float moved=-30,playAt=-30,tapAt=-30;
    }
    LakeView lakeView;

    Transform PrintPanel(Transform parent,int slot,Vector3 point,float width,float height,Vector4 crop){
        var quad=Shape(parent,point,V(width,height,1),White,PrimitiveType.Quad,false);
        if(!etching[slot]){
            etching[slot]=new Material(Resources.Load<Shader>("LakePrint")){
                mainTexture=Resources.Load<Texture2D>("LakesidePrint")
            };
            etching[slot].SetVector("_Crop",crop);
            if(slot>=2&&slot<=4)etching[slot].SetFloat("_Water",1);
        }
        quad.GetComponent<Renderer>().sharedMaterial=etching[slot];
        return quad;
    }
    void FramedLake(Transform wall,Vector3 at,float width){
        var frame=Node(wall,at,180);
        frame.localScale=Vector3.one*width;
        PrintPanel(frame,6,V(0,1/6f,0),1,1/3f,new Vector4(0,.5f,1,.5f));
        for(int i=0;i<3;i++)
            cabinetWater[i]=PrintPanel(frame,7+i,Vector3.zero,1/3f,1/3f,new Vector4(i/3f,0,1/3f,.5f));
        AlignCabinet();
    }
    void AlignCabinet(){
        for(int i=0;i<3;i++)cabinetWater[r.reflections[i]-'0'].localPosition=V((i-1)/3f,-1/6f,0);
    }
    void LakePicture(){
        var v=lakeView=new LakeView();
        var t=caseBody;
        Plate(t,0,0,.05f,4.42f,3.27f,.27f,"482e24",.115f);
        Plate(t,0,0,-.083f,4.34f,3.19f,.07f,Brass);
        Plate(t,0,0,-.126f,4.258f,3.12f,.067f,"271d1a");
        Plate(t,0,0,-.155f,4.046f,2.72f,.08f,Brass,.025f);
        foreach(int sign in new[]{-1,1}){
            for(int n=0;n<2;n++){
                float x=sign*(2.04f+n*.035f);
                Plate(t,x,0,-.166f,.014f,2.81f,.02f,Aged);
            }
            foreach(int k in new[]{-1,1}){
                Pin(t,2.04f*k,1.449f*sign,-.194f,.093f,.04f,Brass);
                Plate(t,2.04f*k,1.449f*sign,-.217f,.066f,.012f,.009f,Iron).localEulerAngles=V(0,0,sign*k*29);
                Plate(t,1.431f*k,1.451f*sign,-.167f,1.004f,.009f,.022f,Brass);
                Plate(t,.86f*k,1.451f*sign,-.167f,.048f,.048f,.022f,Brass).localEulerAngles=V(0,0,45);
            }
        }
        Stamp(t,"3   0   2",0,1.457f,-.186f,.122f,Enamel);
        for(int n=0;n<v.jewels.Length;n++){
            float x=(n-2)*.296f;
            Pin(t,x,-1.448f,-.19f,.138f,.05f,Brass);
            v.jewels[n]=Pin(t,x,-1.448f,-.217f,.098f,.023f,Carbon).GetComponent<Renderer>();
        }
        PrintPanel(t,1,V(0,.66f,-.206f),LakeSpan*3,LakeSpan,new Vector4(0,.5f,1,.5f));
        // The two-dimensional door in the etching is also a hinged piece of the frame.
        Plate(t,.007f,.267f,-.22f,.257f,.339f,.019f,"0b1111",.002f);
        v.door=Node(t,V(-.124f,.267f,-.242f));
        PrintPanel(v.door,5,V(.132f,0,-.008f),.264f,.349f,new Vector4(.4687f,.535f,.0667f,.1322f));
        bool solved=r.Done(9);
        for(int i=0;i<3;i++){
            int tile=i;
            var piece=v.tiles[i]=Node(t,V((i-1)*LakeSpan,-.66f,-.218f));
            Plate(piece,0,0,.004f,LakeSpan,LakeSpan,.058f,Aged,.018f);
            PrintPanel(piece,2+i,V(0,0,-.029f),LakeSpan,LakeSpan,new Vector4(i/3f,0,1/3f,.5f));
            if(!solved){
                // Keep the pick surfaces in place as the panels slide past one another.
                var hit=Node(t,V((i-1)*LakeSpan,-.66f,-.269f));
                Touch(hit,LakeSpan-.008f,1.307f,0,_=>TapLake(tile));
            }
        }
        if(!solved){
            for(int i=-1;i<=1;i+=2)Plate(t,LakeSpan*.5f*i,-.66f,-.258f,.016f,LakeSpan,.019f,Brass);
            Plate(t,0,0,-.26f,3.972f,.022f,.02f,Brass);
        }
        string item=Run.Rewards[9];
        if(!r.bag.Contains(item)&&!r.used.Contains(item)&&!r.drops.Exists(d=>d.item==item)){
            v.card=DetailItem(t,item,0,0,5.14f);
            if(solved){
                Touch(v.card,1.37f,.86f,-.08f,_=>{Collect(item);Show("");});
                Highlight(v.card);
                Stamp(t,item,0,-.959f,-.36f,.178f,Enamel);
            }
        }
        if(!solved){
            if(r.LakeStill)WatchWindow();
            if(r.LakeStill&&r.digits[9].Length==0)SignalLake();
        }
    }
    void WatchWindow(){
        var eye=Node(caseBody,V(.01f,.637f,-.26f));
        eye.gameObject.layer=DetailLayer;
        Touch(eye,.5f,.45f,0,_=>SignalLake());
    }
    void SignalLake(){
        lakeView.playAt=Time.unscaledTime+.59f;
        lakeView.played=-1;lakeView.tapped=-1;
        r.digits[9]="";
    }
    void TapLake(int slot){
        var v=lakeView;
        float now=Time.unscaledTime;
        if(r.Done(9)||now-v.moved<.46f)return;
        if(!r.LakeStill){
            if(v.selected<0||v.selected==slot){
                v.selected=v.selected==slot?-1:slot;
                PuzzleFx("pickup");return;
            }
            v.first=v.selected;v.second=slot;v.moved=now;v.selected=-1;
            r.TradeReflections(v.first,v.second);AlignCabinet();
            PuzzleFx("woodSlide");
            if(r.LakeStill){
                WatchWindow();SignalLake();v.playAt+=.58f;
                PuzzleFx("snap",latch:true);
            }
            return;
        }
        if(now<v.playAt+LightBeat*Run.ShoreLights.Length)return;
        v.tapAt=now;v.tapped=slot;
        r.digits[9]+=slot;
        LakeChime(slot);
        if(r.digits[9].Length==Run.ShoreLights.Length){
            Submit();
            if(!r.Done(9))r.digits[9]="";
        }
    }
    void LakeChime(int slot){
        PuzzleFx(slot==0?"wood":slot==1?"knock":"glassTap");
    }
    void AnimateLake(float now){
        var v=lakeView;
        float move=Ease(0,.46f,now-v.moved);
        bool aligned=r.LakeStill;
        bool solved=r.Done(9);
        float since=now-v.playAt;
        int step=Mathf.FloorToInt(since/LightBeat);
        bool sending=step>=0&&step<Run.ShoreLights.Length&&!solved;
        var sky=Vector4.zero;
        if(sending){
            int motif=Run.ShoreLights[step]-'0';
            if(v.played!=step){LakeChime(motif);v.played=step;}
            sky[motif]=1-Ease(.36f,.77f,since-step*LightBeat);
        }
        bool error=now-rejectedAt<.51f;
        for(int j=0;j<v.jewels.Length;j++){
            bool lit=sending?j<=step:(solved||j>=v.jewels.Length-r.digits[9].Length);
            v.jewels[j].sharedMaterial=error?Mat("6e94932"):!lit?Finish(Carbon):Mat(sending?"6ffd07a":"674ebcf");
        }
        float unlock=solved?(releasedAt<0?2:now-releasedAt):0;
        etching[2].SetFloat("_Watcher",aligned?Ease(.58f,1.72f,now-v.moved)*(1-Ease(.05f,.76f,unlock)):0);
        float blink=1-Ease(.02f,.16f,Mathf.Abs(Mathf.Repeat(now,4.8f)-2.4f));
        float open=aligned&&!solved?Ease(-.75f,-.24f,since)*(1-.95f*blink):0;
        var gaze=Vector2.ClampMagnitude((pointer-new Vector2(800,324))*.003f,1);
        etching[1].SetVector("_Eye",new Vector4(open,gaze.x*.34f,-gaze.y*.19f,open*(.24f+.19f*Mathf.Sin(now*3))));
        etching[1].SetVector("_Pulse",sky);
        v.door.localEulerAngles=V(0,119*Ease(.12f,.86f,unlock),0);
        if(v.card){
            float fly=Ease(.57f,1.59f,unlock);
            v.card.localPosition=Vector3.Lerp(V(.013f,.28f,-.251f),V(0,-.09f,-.704f),fly);
            v.card.gameObject.SetActive(unlock>=.56f);
            v.card.localScale=Vector3.one*(.131f+.869f*fly);
            v.card.localEulerAngles=V(0,0,-18+24*fly);
        }
        var echo=Vector4.zero;
        if(v.tapped>=0)echo[v.tapped]=1-Ease(.13f,.49f,now-v.tapAt);
        echo.w=error?1:Mathf.Sin(Mathf.PI*move);
        for(int slot=0;slot<3;slot++){
            int index=r.reflections[slot]-'0';
            bool selected=v.selected==slot;
            int from=slot==v.first?v.second:slot==v.second?v.first:slot;
            float sweep=Mathf.Sin(move*Mathf.PI);
            float x=(Mathf.Lerp(from,slot,move)-1)*LakeSpan;
            float lift=from!=slot?sweep*(slot==v.first?.145f:.392f):0;
            var piece=v.tiles[index];
            piece.localPosition=V(x,-.66f,-.218f-lift-(selected?.129f:0));
            piece.localEulerAngles=V(0,from!=slot?(from-slot)*sweep*6:0,0);
            bool hover=!solved&&controls.Count>slot&&controls[slot].pivot.localPosition.z<-.29f;
            var ink=etching[2+index];
            ink.SetFloat("_Lift",selected?1:hover?.58f:0);
            ink.SetVector("_Pulse",echo);
        }
    }
}
