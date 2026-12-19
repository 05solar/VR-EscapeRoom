using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Spring {
    // Positions below are in the physical board's local coordinates. No
    // controller ray, screen-space cursor or click is used to solve these stages.
    const float BoardScale=.116f;
    sealed class LoosePart {
        public Transform model;
        public Vector3 home,socket;
        public Action fit;
    }
    readonly List<LoosePart> looseParts=new();
    LoosePart grasp;
    Vector3 graspOffset;
    Transform contactTip;
    Renderer tipSurface;
    bool pokeReady,handWasLeft,overSocket;
    bool DirectBoard=>vr&&contactTip;
    bool GrabAssembly=>vr&&(panel=="lift"||panel=="puzzle"&&(puzzle==2||puzzle==3));
    void SetUpDirectBoard(){
        if(!vr)return;
        bool poke=panel=="puzzle"&&(puzzle==1||puzzle==6)&&!r.Done(puzzle);
        if(!poke&&panel!="lift"&&looseParts.Count==0)return;
        // The canvas is anchored once on entry, and remains fixed when looking around.
        var screen=canvas.transform;
        mechanism.SetPositionAndRotation(screen.position-screen.forward*1.10f-screen.up*.145f,screen.rotation);
        mechanism.localScale=Vector3.one*BoardScale;
        caseBody.localRotation=Quaternion.identity;
        contactTip=Ball(mechanism,0,0,0,.145f,.145f,.145f,White);
        tipSurface=contactTip.GetComponent<Renderer>();
        handWasLeft=usingLeft;
        aimLine.enabled=false;
    }
    void ReleasePart(){
        if(grasp!=null&&grasp.model)grasp.model.localPosition=grasp.home;
        grasp=null;overSocket=false;
    }
    void ClearDirectBoard(){
        ReleasePart();looseParts.Clear();contactTip=null;tipSurface=null;
    }
    void ReadDirectBoard(){
        if(!tracked||!controllersReady||headGap>0||handWasLeft!=usingLeft){
            ReleasePart();pokeReady=false;handWasLeft=usingLeft;
            contactTip.gameObject.SetActive(false);return;
        }
        contactTip.gameObject.SetActive(true);
        var tip=hand+body.rotation*(mainPad.aim?mainPad.pointerRot:mainPad.rot)*Vector3.forward*.085f;
        contactTip.position=tip;
        if(releasedAt>=0||inserting){tipSurface.sharedMaterial=Finish(Chrome);return;}
        DirectContact(tip,mainPad.squeeze,mainPad.grip);
    }
    void DirectContact(Vector3 tip,bool squeeze,bool held){
        var point=caseBody.InverseTransformPoint(tip);
        LoosePart nearest=null;
        float limit=.48f*.48f;
        foreach(var part in looseParts){
            float d=(point-part.home).sqrMagnitude;
            if(d<limit){nearest=part;limit=d;}
        }
        if(grasp==null&&nearest!=null&&squeeze){
            grasp=nearest;graspOffset=grasp.home-point;
            PuzzleFx("pickup");pokeReady=false;
        }
        if(grasp!=null){
            var part=grasp;
            Vector3 pos=point+graspOffset;
            part.model.localPosition=pos;
            Vector3 d=pos-part.socket;
            overSocket=d.x*d.x+d.y*d.y<.35f*.35f&&Mathf.Abs(d.z)<.61f;
            tipSurface.sharedMaterial=Finish(overSocket?"6cffe0":Brass);
            if(!held){
                if(overSocket){grasp=null;overSocket=false;pending=part.fit;}
                else ReleasePart();
            }
            return;
        }
        // Latch on contact and rearm only after pulling away. The latch
        // persists across a board rebuild, so one press cannot flip two cards.
        Control touched=null;
        float closest=float.PositiveInfinity;
        foreach(var c in controls){
            Vector3 d=c.pivot.InverseTransformPoint(tip)-c.hit.center;
            Vector3 size=c.hit.size;
            if(Mathf.Abs(d.x)>Mathf.Max(.16f,size.x*.5f)||Mathf.Abs(d.y)>Mathf.Max(.16f,size.y*.5f))continue;
            if(d.z<-.13f||d.z>.38f)continue;
            float distance=d.x*d.x+d.y*d.y;
            if(distance<closest){closest=distance;touched=c;}
        }
        tipSurface.sharedMaterial=Finish(touched!=null?"6cffe0":nearest!=null?Brass:Enamel);
        if(point.z<-.74f)pokeReady=true;
        if(touched!=null&&pokeReady&&!held){
            pokeReady=false;
            pending=()=>Activate(touched,1);
        }
    }
    void DirectHint(){
        string message=inserting?"부품을 끼우는 중이다":overSocket?"지금 그립을 놓으면 부품이 맞물린다":
            grasp!=null?"그립을 쥔 채 부품을 홈에 맞춘다":
            looseParts.Count>0?"부품에 끝점을 대고 그립을 쥔 채 홈으로 옮긴다":"끝점으로 한 번씩 누르고 손을 뒤로 뺀다";
        if(panel=="lift"&&!inserting&&grasp==null&&looseParts.Count>0&&r.lift<0)message+="   ·   시작은 직접 누른다";
        Label(message+"      "+BackKey+" 닫기",92,49,1416,62,29,overSocket?"6cffe0":"ffffff",true,outline:true);
    }
}
