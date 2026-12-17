using UnityEngine;
using System.Collections.Generic;

public enum MealKind { Soda, Pizza, Spoiled }
public class MealProp : Prop {
    public MealKind kind;
    public Leaf compartment;
    public Collider hit;
}
public partial class Spring {
    readonly List<MealProp> portions=new List<MealProp>();
    readonly string[] dishes={"red-aluminum-soda-can","whole-pepperoni-pizza","classic-cheeseburger"};
    readonly string[] foodLabels={"음료수 마시기","냉동 피자 먹기","상한 음식 먹기"};
    readonly string[] reactions={"맛있다!","차갑다","속이 안좋다","휴.."};
    readonly string[] mealVoice={"mealGood","mealCold","mealSick","mealRelief"};
    MealProp meal;
    Transform serving;
    readonly Vector3[] relaxedPalm=new Vector3[2];
    readonly Quaternion[] relaxedAngle=new Quaternion[2];
    Transform drinkHand;
    float mealTime,mealSkip;
    int gulps,footfalls;
    bool ill,seated,flushed,relieved;
    const float SickEnd=9.85f;
    void StockFridge(Transform cabinet){
        portions.Clear();
        var cold=leaves.Find(l=>l.owner.transform==cabinet&&l.title=="냉장실");
        var freezer=leaves.Find(l=>l.owner.transform==cabinet&&l.title=="냉동실");
        void Add(string id,MealKind kind,float x,float y,float z){
            if(r.Has(id))return;
            var n=Node(cabinet,V(x,y,z));n.name=id;
            var food=n.gameObject.AddComponent<MealProp>();
            food.id=id;food.label=foodLabels[(int)kind];food.kind=kind;
            food.compartment=kind==MealKind.Pizza?freezer:cold;
            var size=kind==MealKind.Pizza?V(.304f,.041f,.304f):kind==MealKind.Soda?V(.088f,.162f,.088f):V(.209f,.152f,.203f);
            var obj=Art(n,dishes[(int)kind],Vector3.zero,size);
            if(kind==MealKind.Soda)obj.GetComponent<Renderer>().sharedMaterial.SetFloat("_Kind",13);
            if(kind==MealKind.Pizza){
                obj.localPosition=V(0,.065f,0);obj.localEulerAngles=V(24,0,0);
                obj.GetComponent<Renderer>().sharedMaterial.SetFloat("_Kind",12);
            }else if(kind==MealKind.Spoiled){
                obj.GetComponent<Renderer>().sharedMaterial.SetFloat("_Kind",11);
                Rod(n,0,.002f,0,.246f,.009f,Cream);
            }
            var box=n.gameObject.AddComponent<BoxCollider>();box.isTrigger=true;
            box.size=kind==MealKind.Pizza?V(.31f,.17f,.28f):size+V(.026f,.018f,.014f);
            box.center=Vector3.up*box.size.y*.5f;food.hit=box;
            portions.Add(food);
        }
        for(int i=0;i<3;i++)Add("soda"+i,MealKind.Soda,-.21f+.143f*i,.992f,-.013f);
        Add("badBurger",MealKind.Spoiled,-.03f,.66f,-.048f);
        Add("soda3",MealKind.Soda,.14f,.324f,-.02f);
        Add("soda4",MealKind.Soda,.263f,.324f,-.02f);
        Add("frozen0",MealKind.Pizza,-.164f,1.356f,-.066f);
        Add("frozen1",MealKind.Pizza,.156f,1.634f,-.066f);
    }
    void FindFood(float range,ref RaycastHit hit){
        // The single collision box of the cabinet sits in front of the shelves.
        foreach(var food in portions){
            if(!food||!food.gameObject.activeInHierarchy||!food.compartment.open||food.compartment.progress<.6f)continue;
            if(!food.hit.Raycast(ray,out var candidate,range))continue;
            hit=candidate;target=food;range=hit.distance;
        }
    }
    void Eat(MealProp food){
        if(panel!=""||r.phase!="play"||!food.compartment.open||food.compartment.progress<.6f||r.Has(food.id))return;
        meal=food;ill=food.kind==MealKind.Spoiled;
        mealTime=mealSkip=0;gulps=footfalls=0;seated=flushed=relieved=false;
        food.gameObject.SetActive(false);
        bathFixture="meal";Show("meal");PrepareCutaway();
        var root=Figure(world,V(5.15f,0,8.55f),r.hero);
        bathActor=root.GetComponent<Actor>();
        var size=food.kind==MealKind.Soda?V(.076f,.145f,.076f):ill?V(.143f,.1f,.141f):V(.212f,.029f,.212f);
        for(int j=0;j<2;j++){
            relaxedPalm[j]=bathActor.hands[j].localPosition;
            relaxedAngle[j]=bathActor.hands[j].localRotation;
        }
        serving=Node(root,Vector3.zero);
        Art(serving,dishes[(int)food.kind],Vector3.down*(size.y*.5f),size);
        if(food.kind==MealKind.Soda&&!bathActor.easy){
            var grip=drinkHand=Art(serving,"hand-gripping-pose",V(.006f,-.002f,-.128f),V(.119f,.188f,.102f));
            FitGrip(grip);
            grip.localRotation=Quaternion.LookRotation(Vector3.left,Vector3.forward);
            bathActor.hands[1].gameObject.SetActive(false);
        }
        foreach(var part in root.GetComponentsInChildren<Renderer>(true))part.gameObject.layer=BathLayer;
        PoseMeal(0);
    }
    void ClearMeal(){
        if(meal&&!r.Has(meal.id))meal.gameObject.SetActive(true);
        meal=null;ClearBathFilm();
    }
    void MealLine(int line){
        SayBath(Resources.Load<AudioClip>(mealVoice[line]));
    }
    void AdvanceMeal(float dt){
        mealTime+=dt;
        mealSkip=Input.GetKey(KeyCode.Space)||xrSkip?mealSkip+dt:0;
        bool soda=meal.kind==MealKind.Soda;
        if(mealSkip>=1||mealTime>=(ill?SickEnd:soda?2.4f:1.59f)){FinishMeal();return;}
        if(gulps<(soda?3:1)&&mealTime>=(soda?.78f+gulps*.362f:.71f)){
            gulps++;Fx(soda?"gulp":"soft");
        }
        if(ill){
            if(!bathSpoke&&mealTime>=1.18f){bathSpoke=true;MealLine(2);}
            if(mealTime>=2.35f&&mealTime<6.38f&&mealTime>2.35f+footfalls*.235f){
                footfalls++;Fx("tile");
            }
            if(mealTime>=4.08f&&r.Mark("bath"))Fx("door");
            if(!seated&&mealTime>=5.27f){seated=true;raised=true;Fx("soft");}
            if(!flushed&&mealTime>=8.03f){flushed=true;raised=false;flushAge=0;Fx("flush");}
            if(!relieved&&mealTime>=8.54f){relieved=true;MealLine(3);}
        }
        PoseMeal(mealTime);
    }
    void FinishMeal(){
        int kind=(int)meal.kind;
        r.Mark(meal.id);
        if(ill){
            r.Mark("bath");raised=false;
            if(!flushed){flushAge=0;Fx("flush");}
            crouched=false;duck=0;SetHeight(1.68f);
            Place(V(2.12f,0,8.62f),-90,8);
            r.energy=0;r.since=-1.7f;
        }else{
            float max=Run.Max[r.hero];
            r.energy=kind==0?max:Mathf.Min(max,r.energy+max*.10f);
        }
        Show("");fade=.22f;
        int line=ill?3:kind;
        if(!ill||!relieved)MealLine(line);
        Tell(reactions[line],ill?1.2f:2.1f);Save();
    }
    void MealScreen(){
        Box(-900,-650,3400,2200,"000000");
        Box(0,0,1600,900,"ffffff",1,bathCam.targetTexture);
        if(!ill)return;
        if(mealTime>=1.18f&&mealTime<3.36f||mealTime>=8.54f)
            Label(reactions[mealTime<3.36f?2:3],500,744,600,72,34,"ffffff",true,outline:true);
        float black=Ease(7.49f,8,mealTime)*(1-Ease(8.37f,8.9f,mealTime));
        if(black>0)Box(-900,-650,3400,2200,"000000",black);
    }
    void MealCamera(Vector3 pos,Vector3 target,float fov){
        bathCam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(target-pos));
        bathCam.fieldOfView=fov;
    }
    void PoseMeal(float t){
        var a=bathActor;var b=a.bone;var root=a.transform;
        BasePose(a,t);
        for(int j=0;j<2;j++){
            if(a.easy){a.easy.Curl(j,0);continue;}
            a.hands[j].localPosition=relaxedPalm[j];
            a.hands[j].localRotation=relaxedAngle[j];
        }
        bool soda=meal.kind==MealKind.Soda;
        if(!ill||t<2.34f){
            root.SetPositionAndRotation(V(5.24f,0,8.58f),Quaternion.Euler(0,94,0));
            float sip=Ease(.06f,.71f,t)*(1-Ease(soda?1.75f:.83f,soda?2.32f:1.32f,t));
            float wave=Mathf.Sin((t-.69f)*17.36f)*sip;
            float pain=ill?Ease(1.15f,1.77f,t):0;
            b[1].localRotation*=Quaternion.Euler(22*pain,0,0);
            float chew=soda?0:Ease(.69f,.84f,t)*(1-Ease(1.1f,1.4f,t));
            b[2].localRotation*=Quaternion.Euler(8*pain+2*sip,soda?-5*sip:0,0);
            b[4].localRotation*=Quaternion.Euler(soda?-22*sip+3*wave:6*sip+11*pain+1.6f*chew*Mathf.Sin(21*t),soda?3*sip:0,4*pain);
            var head=b[4];var f=root.forward;var right=root.right;
            var lip=a.role==1?V(0,-.009f,.137f):a.easy?V(0,.037f,.128f):a.role==3?V(0,.045f,.118f):V(0,.041f,.133f);
            var mouth=head.position+head.rotation*lip;
            var turn=root.rotation*Quaternion.Euler(soda?-105*sip+6*wave:6*sip,0,soda?-8+6*sip:2*(1-sip));
            var raisedAt=mouth+(soda?-(turn*Vector3.up)*.072f:f*(ill?.065f:.096f)-Vector3.up*(ill?.025f:.011f));
            var low=root.position+Vector3.up*(a.height*.65f)+f*.328f+right*(soda?.169f:.018f);
            float lower=Ease(soda?1.83f:.91f,soda?2.38f:1.4f,t);
            var at=Vector3.Lerp(low,raisedAt,sip)+f*(.078f*Mathf.Sin(sip*Mathf.PI))-Vector3.up*(.22f*lower);
            serving.SetPositionAndRotation(at,turn);
            serving.gameObject.SetActive(!ill||t<1.15f);
            if(soda){
                // Keep the wrist and can in one moving frame throughout each sip.
                if(a.easy){
                    var direction=Vector3.ProjectOnPlane(f*.73f-right*.67f,turn*Vector3.up);
                    var pose=Quaternion.LookRotation(turn*Vector3.up,-direction);
                    var wrist=at-pose*V(-.047f,-.093f,0);
                    ReachPoint(a,1,wrist,right-Vector3.up,1);
                    a.hands[1].rotation=pose;
                    a.easy.Curl(1,.53f);
                }else{
                    var wrist=drinkHand.TransformPoint(V(.035f,.45f,-.175f));
                    ReachPoint(a,1,wrist,right-Vector3.up,1);
                }
            }else{
                for(int j=0;j<2;j++){
                    float side=j==0?-1:1;
                    var finger=turn*V(-side*(ill?.57f:.42f),ill?.27f:.11f,.84f).normalized;
                    var normal=turn*V(-side*(ill?.82f:.33f),ill?.62f:1,0).normalized;
                    var support=at+turn*V(side*(ill?.069f:.067f),ill?-.04f:-.032f,.003f);
                    var wrist=support-finger*(a.easy?.092f:.084f);
                    ReachPoint(a,j,wrist,side*right*.36f-Vector3.up+f*.25f,1);
                    var palm=a.hands[j];
                    if(a.easy){
                        palm.rotation=Quaternion.LookRotation(Vector3.Cross(side*normal,finger),-finger);
                        a.easy.Curl(j,(ill?.21f:.09f)*(1-pain));
                        palm.localRotation=Quaternion.Slerp(palm.localRotation,Quaternion.identity,pain);
                    }else{
                        palm.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(normal,finger),finger);
                        palm.position=b[7+3*j].position-palm.up*.042f;
                        palm.localRotation=Quaternion.Slerp(palm.localRotation,relaxedAngle[j],pain);
                        palm.localPosition=Vector3.Lerp(palm.localPosition,relaxedPalm[j],pain);
                    }
                }
            }
            ReachPoint(a,0,b[1].position+f*.16f-right*.065f,-right-Vector3.up,pain);
            ReachPoint(a,1,b[1].position+f*.16f+right*.042f-Vector3.up*.065f,right-Vector3.up,pain);
            var view=Vector3.Lerp(soda?V(6.42f,1.66f,9.66f):V(6.63f,1.71f,9.41f),V(6.42f,1.64f,9.66f),pain);
            var focus=root.position+Vector3.up*(a.height*.818f)+f*.1f;
            MealCamera(view,focus-Vector3.up*(.055f*pain),38-3*sip+27*pain);
        }else{
            serving.gameObject.SetActive(false);
            var seat=toilet.transform.position+Vector3.left*.115f;
            var standing=V(2.12f,0,8.62f);
            Vector3 p;float yaw;
            if(t<3.42f){
                float u=(t-2.34f)/1.08f;
                p=Vector3.Lerp(V(5.24f,0,8.58f),V(6.4f,0,6.05f),u);
                p.x=Mathf.Lerp(5.24f,6.4f,Ease(0,.62f,u));yaw=136+44*Ease(.29f,.66f,u);
                MealCamera(V(6.27f,1.22f,10.97f),p+Vector3.up*.95f,52);
            }else if(t<5.07f){
                float u=(t-3.42f)/1.65f;
                p=V(Mathf.Lerp(6.4f,1.65f,u),0,6.05f);
                yaw=-180+90*Ease(0,.13f,u)+90*Ease(.88f,1,u);
                const float x=.23f;
                MealCamera(V(x,1.07f,5.45f),p+Vector3.up*.93f,Mathf.Clamp(2*Mathf.Rad2Deg*Mathf.Atan(1.24f/(p.x-x)),25,87));
            }else if(t<6.49f){
                float u=(t-5.07f)/1.42f;
                p=V(1.65f+.47f*Ease(.56f,1,u),0,Mathf.Lerp(6.05f,8.62f,u));yaw=36*Ease(.58f,1,u);
                MealCamera(V(1.31f,1.05f,11.55f),p+Vector3.up*.92f,Mathf.Lerp(29,44,u));
            }else{
                float sit=Ease(6.79f,7.36f,t)*(1-Ease(8.04f,8.36f,t));
                p=Vector3.Lerp(standing,seat,sit);
                yaw=Mathf.Lerp(36,-90,Ease(6.49f,6.93f,t));
                b[0].localPosition=Vector3.Lerp(b[0].localPosition,Vector3.up*(a.easy?.625f:.551f),sit);
                for(int j=0;j<2;j++){
                    int k=11+3*j;
                    b[k].localRotation=Quaternion.Euler(-87*sit,0,(j==0?-5:5)*sit);
                    b[k+1].localRotation=Quaternion.Euler(89*sit,0,0);
                    b[5+j*3].localRotation*=Quaternion.Euler(-22*sit,0,0);
                    b[6+j*3].localRotation*=Quaternion.Euler(-40*sit,0,0);
                }
                b[1].localRotation*=Quaternion.Euler(17*sit,0,0);
                b[4].localRotation*=Quaternion.Euler(18*sit,0,0);
                MealCamera(V(1.27f,1.19f,10.97f),V(2.43f,.95f-.24f*sit,8.62f),50);
            }
            root.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
            if(t<6.49f){
                float phase=(t-2.34f)*Mathf.PI/.235f;
                b[0].localPosition+=Vector3.up*(.047f*Mathf.Abs(Mathf.Sin(phase)));
                b[1].localRotation*=Quaternion.Euler(15,0,0);
                b[4].localRotation*=Quaternion.Euler(-7,0,0);
                for(int j=0;j<2;j++){
                    float step=phase+j*Mathf.PI;
                    int k=11+j*3;
                    b[k].localRotation=Quaternion.Euler(-37*Mathf.Sin(step)-9,0,0);
                    b[k+1].localRotation=Quaternion.Euler(12+54*Mathf.Max(0,Mathf.Cos(step)),0,0);
                    b[5+3*j].localRotation*=Quaternion.Euler(31*Mathf.Sin(step),0,0);
                    b[6+3*j].localRotation*=Quaternion.Euler(-58,0,0);
                }
                ReachPoint(a,0,b[1].position+root.forward*.164f-root.right*.048f,-root.right-Vector3.up,1);
            }
        }
        if(a.easy)a.easy.Drape(a);
    }
}
