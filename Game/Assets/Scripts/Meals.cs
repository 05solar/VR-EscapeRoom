using UnityEngine;
using System.Collections.Generic;

public enum MealKind { Soda, Pizza, Spoiled, SourDrink, Chocolate, Wafer, Juice }
public class MealProp : Prop {
    public MealKind kind;
    public Leaf compartment;
    public bool spilled;
    public Collider hit;
}
public partial class Spring {
    readonly List<MealProp> portions=new List<MealProp>();
    readonly string[] dishes={"red-aluminum-soda-can","whole-pepperoni-pizza","classic-cheeseburger"};
    readonly string[] foodLabels={"음료수 마시기","냉동 피자 먹기","상한 음식 먹기","상한 음료 마시기","초코바 먹기","웨하스 먹기","사과 주스 마시기"};
    readonly string[] reactions={"맛있다!","차갑다","속이 안좋다","휴.."};
    MealProp meal;
    Transform serving;
    readonly Vector3[] relaxedPalm=new Vector3[2];
    readonly Quaternion[] relaxedAngle=new Quaternion[2];
    Transform drinkHand;
    float mealTime,mealSkip;
    int gulps,footfalls;
    bool ill,seated;
    const float PainAt=2.22f,RunAt=3.63f,BathAt=4.95f,SitAt=6.49f,SickEnd=8.26f;
    static bool Drink(MealKind kind)=>kind==MealKind.Soda||kind==MealKind.SourDrink||kind==MealKind.Juice;
    static bool Snack(MealKind kind)=>kind==MealKind.Chocolate||kind==MealKind.Wafer;
    void PantryModel(Transform t,MealKind kind){
        if(Drink(kind)){
            bool spoiled=kind==MealKind.SourDrink;
            Art(t,"red-aluminum-soda-can",Vector3.down*.0725f,V(.076f,.145f,.076f));
            if(kind==MealKind.Soda)return;
            Rod(t,0,0,0,.077f,.112f,spoiled?"6d703a":"a8b73d");
            foreach(float side in new[]{-1,1})Rod(t,0,.046f*side,0,.078f,.006f,Cream);
            foreach(float angle in new[]{0,180}){
                var front=Node(t,Vector3.zero,angle);
                Ball(front,0,.012f,.036f,.037f,.033f,.012f,spoiled?"695137":"ad3629");
                Ball(front,.008f,.029f,.036f,.019f,.008f,.01f,Green).localEulerAngles=V(0,0,29);
                Ink(front,"사과",0,-.021f,.041f,.014f);
            }
            if(spoiled)for(int i=0;i<10;i++)Ball(t,.025f*Mathf.Sin(i),.074f,.022f*Mathf.Cos(i*3),.016f,.004f,.014f,"354935");
        }else{
            bool dark=kind==MealKind.Chocolate;
            B(t,0,0,0,.164f,.019f,.046f,dark?"4c2117":"e8b46e");
            for(int i=0;i<5;i++)for(int j=0;j<2;j++)
                B(t,(i-2)*.031f,.011f,(j-.5f)*.022f,.029f,.007f,.02f,dark?"672d1d":"c48048");
            B(t,.032f,.002f,0,.11f,.029f,.048f,dark?"892432":"e8be3a");
            for(int i=0;i<3;i++)B(t,-.025f-i*.003f,.002f,0,.002f,.03f,.049f,Steel);
            var label=Ink(t,dark?"CACAO":"WAFER",.032f,.017f,0,.016f,White);
            label.transform.localEulerAngles=V(-90,180,0);
        }
    }
    void PantryFood(Leaf leaf,Vector3 center,Vector3 span){
        string drawer=leaf.id.Substring(leaf.id.LastIndexOf('/')+1);
        if(drawer!="d1"&&drawer!="d2"&&drawer!="d3")return;
        bool north=leaf.owner.id=="prep";
        string id=(north?"north/":"west/")+drawer;
        if(r.Has(id))return;
        var kind=drawer=="d1"?(north?MealKind.Chocolate:MealKind.SourDrink):
            drawer=="d2"?(north?MealKind.Juice:MealKind.Wafer):north?MealKind.Wafer:MealKind.Chocolate;
        bool can=Drink(kind);
        var node=Node(leaf.transform,center+V(0,-span.y*.5f+(can?.057f:.039f),-.221f));
        var food=node.gameObject.AddComponent<MealProp>();
        food.id=id;food.label=foodLabels[(int)kind];food.kind=kind;food.compartment=leaf;
        var obj=Node(node,Vector3.zero,12);PantryModel(obj,kind);
        if(can)obj.localEulerAngles=V(0,10,90);
        var hit=node.gameObject.AddComponent<BoxCollider>();hit.isTrigger=true;
        hit.size=V(.201f,can?.097f:.062f,.112f);food.hit=hit;
        portions.Add(food);
    }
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
            if(target!=food&&target!=food.compartment&&target!=food.compartment.owner)continue;
            if(!food.hit.Raycast(ray,out var candidate,range))continue;
            hit=candidate;target=food;range=hit.distance;
        }
    }
    void Eat(MealProp food){
        if(panel!=""||r.phase!="play"||r.Has(food.id))return;
        if(!food.spilled&&(!food.compartment.open||food.compartment.progress<.6f))return;
        meal=food;ill=food.kind==MealKind.Spoiled||food.kind==MealKind.SourDrink;
        mealTime=mealSkip=0;gulps=footfalls=0;seated=false;
        food.gameObject.SetActive(false);
        bathFixture="meal";Show("meal");PrepareCutaway();
        var root=Figure(world,V(5.15f,0,8.55f),r.hero);
        bathActor=root.GetComponent<Actor>();
        var size=Drink(food.kind)?V(.076f,.145f,.076f):ill?V(.143f,.1f,.141f):V(.212f,.029f,.212f);
        for(int j=0;j<2;j++){
            relaxedPalm[j]=bathActor.hands[j].localPosition;
            relaxedAngle[j]=bathActor.hands[j].localRotation;
        }
        serving=Node(root,Vector3.zero);
        if(Snack(food.kind)||Drink(food.kind))PantryModel(serving,food.kind);
        else Art(serving,dishes[(int)food.kind],Vector3.down*(size.y*.5f),size);
        if(Drink(food.kind)&&!bathActor.easy){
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
    void AdvanceMeal(float dt){
        mealTime+=dt;
        mealSkip=Input.GetKey(KeyCode.Space)||xrSkip?mealSkip+dt:0;
        bool soda=Drink(meal.kind);
        if(mealSkip>=1||mealTime>=(ill?SickEnd:soda?2.4f:2.13f)){FinishMeal();return;}
        if(gulps<(soda?3:2)&&mealTime>=(soda?.78f+gulps*.362f:.71f+gulps*.55f)){
            gulps++;Fx(soda?"gulp":"bite");
        }
        if(ill){
            if(mealTime>=RunAt&&mealTime<SitAt&&mealTime>=RunAt+footfalls*.235f){
                footfalls++;Fx("tile");
            }
            if(mealTime>=RunAt&&r.Mark("bath"))Fx("door");
            if(toilet.isActiveAndEnabled&&!seated&&mealTime>=5.42f){seated=true;raised=true;Fx("lid");}
        }
        PoseMeal(mealTime);
    }
    void FinishMeal(){
        int kind=(int)meal.kind;
        r.Mark(meal.id);
        if(ill){
            r.Mark("bath");raised=false;
            if(toilet.isActiveAndEnabled){flushAge=0;Fx("flush");}
            crouched=false;duck=0;SetHeight(1.68f);
            Place(V(2.12f,0,8.62f),-90,8);
            r.energy=0;r.since=-1.7f;
        }else{
            float max=Run.Max[r.hero];
            float gain=kind==0?1:meal.kind==MealKind.Pizza?.1f:meal.kind==MealKind.Chocolate?.36f:meal.kind==MealKind.Juice?.48f:.23f;
            r.energy=Mathf.Min(max,r.energy+max*gain);
        }
        Show("");fade=.22f;
        int line=ill?3:kind==1?1:0;
        Tell(ill&&!toilet.isActiveAndEnabled?"변기까지 부수는 게 아니었는데..":reactions[line],ill?1.8f:2.1f);Save();
    }
    void MealScreen(){
        Box(-900,-650,3400,2200,"000000");
        Box(0,0,1600,900,"ffffff",1,bathCam.targetTexture);
        if(!ill)return;
        if(mealTime>=PainAt&&mealTime<RunAt)
            Label(reactions[2],500,744,600,72,34,"ffffff",true,outline:true);
        float black=Ease(7.92f,SickEnd,mealTime);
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
        bool soda=Drink(meal.kind);
        if(!ill||t<RunAt){
            root.SetPositionAndRotation(V(5.24f,0,8.58f),Quaternion.Euler(0,94,0));
            float sip=Ease(.06f,.71f,t)*(1-Ease(soda?1.75f:1.38f,soda?2.18f:1.99f,t));
            float wave=Mathf.Sin((t-.69f)*17.36f)*sip;
            if(!soda)sip-=.24f*Ease(.77f,.98f,t)*(1-Ease(.98f,1.24f,t));
            float pain=ill?Ease(PainAt-.12f,PainAt+.32f,t):0;
            b[1].localRotation*=Quaternion.Euler(22*pain,0,0);
            float chew=soda?0:Ease(.69f,.84f,t)*(1-Ease(1.54f,1.95f,t));
            b[2].localRotation*=Quaternion.Euler(8*pain+2*sip,soda?-5*sip:0,0);
            b[4].localRotation*=Quaternion.Euler(soda?-22*sip+3*wave:6*sip+11*pain+1.6f*chew*Mathf.Sin(21*t),soda?3*sip:0,4*pain);
            var head=b[4];var f=root.forward;var right=root.right;
            var lip=a.role==1?V(0,-.009f,.137f):a.easy?V(0,.037f,.128f):a.role==3?V(0,.045f,.118f):V(0,.041f,.133f);
            var mouth=head.position+head.rotation*lip;
            var turn=root.rotation*Quaternion.Euler(soda?-105*sip+6*wave:6*sip,0,soda?-8+6*sip:2*(1-sip));
            var raisedAt=mouth+(soda?-(turn*Vector3.up)*.072f:f*(Snack(meal.kind)?.022f:ill?.065f:.096f)-Vector3.up*(ill?.025f:.011f));
            var low=root.position+Vector3.up*(a.height*.65f)+f*.328f+right*(soda?.169f:.018f);
            float lower=Ease(soda?1.81f:1.47f,soda?2.17f:2.08f,t);
            var at=Vector3.Lerp(low,raisedAt,sip)+f*(.078f*Mathf.Sin(sip*Mathf.PI))-Vector3.up*(.22f*lower);
            serving.SetPositionAndRotation(at,turn);
            serving.gameObject.SetActive(!ill||t<PainAt);
            if(soda&&!a.easy)a.hands[1].gameObject.SetActive(t>=PainAt);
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
                    var support=at+turn*V(side*(ill?.069f:.067f),Snack(meal.kind)?-.022f:ill?-.04f:-.032f,.003f);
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
            if(ill&&t>=PainAt)MealCamera(V(6.96f,1.34f,8.03f),root.position+Vector3.up*(a.height*.585f)+f*.12f,53);
            else MealCamera(view,focus,38-3*sip);
        }else{
            serving.gameObject.SetActive(false);
            var seat=toilet.transform.position+Vector3.left*.115f;
            var standing=V(2.12f,0,8.62f);
            Vector3 p;float yaw;
            if(t<BathAt){
                float u=(t-RunAt)/(BathAt-RunAt);
                p=Vector3.Lerp(V(5.24f,0,8.58f),V(6.4f,0,6.05f),u);
                p.x=Mathf.Lerp(5.24f,6.4f,Ease(0,.62f,u));yaw=136+44*Ease(.29f,.66f,u);
                MealCamera(V(6.57f,1.25f,10.91f),p+Vector3.up*.95f,52);
            }else if(t<SitAt){
                float u=(t-BathAt)/(SitAt-BathAt);
                p=V(1.65f+.47f*Ease(.56f,1,u),0,Mathf.Lerp(6.39f,8.62f,u));yaw=36*Ease(.58f,1,u);
                MealCamera(V(1.31f,1.05f,11.55f),p+Vector3.up*.92f,Mathf.Lerp(29,44,u));
            }else if(!toilet.isActiveAndEnabled){
                p=standing;yaw=Mathf.Lerp(36,-90,Ease(6.49f,6.93f,t));
                b[1].localRotation*=Quaternion.Euler(38,0,0);
                b[4].localRotation*=Quaternion.Euler(21,0,0);
                MealCamera(V(1.27f,1.19f,10.97f),V(2.43f,1.02f,8.62f),50);
            }else{
                float sit=Ease(6.79f,7.36f,t);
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
            if(t<SitAt){
                float phase=(t-RunAt)*Mathf.PI/.235f;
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
