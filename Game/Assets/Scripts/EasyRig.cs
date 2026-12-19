using UnityEngine;
using System.Collections.Generic;

// Neutral axes are in character space. The source skeleton includes three links per digit.
public sealed class EasyRig : MonoBehaviour {
    public Transform[] joints;
    public Vector3 origin;
    readonly Dictionary<string,Transform> joint=new Dictionary<string,Transform>();
    readonly Transform[,] fingers=new Transform[2,15];
    readonly Transform[] pleats=new Transform[4];
    readonly List<SkinnedMeshRenderer> panels=new List<SkinnedMeshRenderer>();
    public Actor Bind(){
        foreach(var m in GetComponentsInChildren<SkinnedMeshRenderer>())
            if(m.sharedMesh.blendShapeCount>0)panels.Add(m);
        foreach(var t in joints)joint[t.name]=t;
        var a=gameObject.AddComponent<Actor>();a.role=0;a.height=1.93f;a.easy=this;
        string[] bones={"Hips","Spine","Spine2","Neck","Head","LeftArm","LeftForeArm","LeftHand","RightArm","RightForeArm","RightHand","LeftUpLeg","LeftLeg","LeftFoot","RightUpLeg","RightLeg","RightFoot"};
        for(int j=0;j<bones.Length;j++)a.bone[j]=joint[bones[j]];
        int i=0;
        foreach(string side in new[]{"Left","Right","Front","Back"})pleats[i++]=joint["Pleat"+side];
        for(i=0;i<2;i++){
            string side=i==0?"LeftHand":"RightHand";
            a.hands[i]=joint[side];int k=0;
            foreach(var digit in new[]{"Thumb","Index","Middle","Ring","Pinky"})
                for(int j=1;j<=3;j++)fingers[i,k++]=joint[side+digit+j];
            Curl(i,0);
        }
        return a;
    }
    public Vector3 Knuckles(int i)=>(fingers[i,3].position+fingers[i,4].position+fingers[i,9].position+fingers[i,10].position)*.25f;
    public void Curl(int i,float amount,bool handle=false){
        float s=i==0?-1:1;
        for(int k=0;k<15;k++){
            var j=k%3;
            float bend=j==0?75:j==1?76:48;
            if(k>=12)bend-=7;
            if(handle){
                // Follow the grip cylinder from the long index finger down to the little finger.
                if(k<3){
                    var thumb=j==0?new Vector3(16,-12*s,-14*s):
                        j==1?new Vector3(40,0,-9*s):new Vector3(28,0,16*s);
                    fingers[i,k].localRotation=Quaternion.Euler(thumb*amount);
                    continue;
                }
                bend=j==0?(k<6?60:k<9?64:k<12?52:45):j==1?72:58;
                if(j==0){
                    float tuck=k==3?-11:k==6?-4:k==9?8:13;
                    fingers[i,k].localRotation=Quaternion.Euler(0,s*tuck*amount,-s*Mathf.Lerp(6,bend,amount));
                    continue;
                }
            }
            var angle=Mathf.Lerp(j==0?6:10,bend,amount);
            fingers[i,k].localRotation=k<3?Quaternion.Euler((j==0?43:34)*amount,s*(j==0?-20:0)*amount,-s*(j==0?4:25)*amount):Quaternion.Euler(0,0,-s*angle);
        }
    }
    public void Drape(Actor a){
        var l=a.bone[11].localRotation;var r=a.bone[14].localRotation;
        float x=Mathf.DeltaAngle(0,l.eulerAngles.x),y=Mathf.DeltaAngle(0,r.eulerAngles.x);
        float sit=Mathf.SmoothStep(0,100,Mathf.InverseLerp(24,86,-Mathf.Max(x,y)));
        foreach(var m in panels)m.SetBlendShapeWeight(0,sit);
        pleats[0].localRotation=l;pleats[1].localRotation=r;
        pleats[2].localRotation=Quaternion.Euler(Mathf.Min(x,y),0,0);
        pleats[3].localRotation=Quaternion.Euler(Mathf.Max(x,y),0,0);
    }
}
public partial class Spring {
    Actor armView;
    readonly Mesh[] viewSleeve=new Mesh[2];
    const float EasySpacing=.105f;
    Actor EasyModel(Transform parent,Vector3 p){
        var instance=Instantiate(Resources.Load<EasyRig>("Easy"),parent,false);
        instance.transform.localPosition=p;return instance.Bind();
    }
    void EasyHands(){
        handRig=Node(vr?body:eye,Vector3.zero);offHand=Node(vr?body:eye,Vector3.zero);
        armView=EasyModel(handRig,Vector3.zero);
        foreach(var skin in armView.GetComponentsInChildren<SkinnedMeshRenderer>()){
            skin.gameObject.layer=2;
            skin.enabled=skin.name.StartsWith("Left_")||skin.name.StartsWith("Right_");
            if(skin.name.EndsWith("_Sleeve")){
                // In the isolated arm view the clavicle and torso must not pull the sleeve towards the lens.
                int j=skin.name.StartsWith("Left")?0:1;
                if(!viewSleeve[j]){
                    var mesh=viewSleeve[j]=Instantiate(skin.sharedMesh);
                    int arm=System.Array.IndexOf(skin.bones,armView.bone[5+3*j]);
                    int fore=System.Array.IndexOf(skin.bones,armView.bone[6+3*j]);
                    var v=mesh.vertices;var w=mesh.boneWeights;
                    for(int k=0;k<v.Length;k++)w[k]=Blend(fore,arm,Ease(1.237f,1.33f,v[k].y));
                    mesh.boneWeights=w;
                }
                skin.sharedMesh=viewSleeve[j];
            }
        }
        for(int j=0;j<2;j++){
            int i=vr&&usingLeft?j:1-j;
            sleeves[j]=palms[j]=armView.hands[i];
        }
    }
    static Vector3 GripLocal(int side)=>new Vector3(-side*.026f,-.097f,-.007f);
    void MoveEasyHands(bool armed){
        armView.transform.SetPositionAndRotation(eye.position,eye.rotation);
        float weight=Ease(0,1,joinGrip);
        for(int j=0;j<2;j++){
            int i=vr&&usingLeft?j:1-j,s=i==0?-1:1;
            var t=j==0?handRig:offHand;
            float curl=j==0?(r.held==""?0:1):weight;
            var center=t.position;
            if(!vr&&!armed)center+=eye.forward*.042f+eye.up*.024f;
            var elbow=eye.TransformPoint(V(s*.33f,-.34f+weight*(j==0?.044f:-.028f),.018f+weight*.055f));
            var aim=Vector3.ProjectOnPlane(center-elbow,handRig.up);
            if(aim.sqrMagnitude<.0001f)aim=handRig.forward;
            var closed=Quaternion.LookRotation(handRig.up,-aim)*Quaternion.Euler(0,0,s*Mathf.Lerp(23,j==0?24:12,weight));
            var open=t.rotation*Quaternion.Euler(0,0,72*s)*Quaternion.Euler(-90,0,0);
            var rot=Quaternion.Slerp(open,closed,curl);
            var wrist=center-rot*Vector3.Lerp(V(0,-.079f,0),GripLocal(s),curl);
            PoseEasyArm(i,wrist,rot,elbow,curl,eye.rotation);
        }
    }
    void PoseEasyArm(int i,Vector3 wrist,Quaternion rot,Vector3 elbow,float curl,Quaternion frame){
        var upper=armView.bone[5+3*i];var fore=armView.bone[6+3*i];var hand=armView.hands[i];
        upper.rotation=frame;fore.rotation=frame;
        var dir=(elbow-wrist).normalized;
        fore.rotation=Quaternion.FromToRotation(fore.position-hand.position,dir)*fore.rotation;
        // Orient the rolled sleeve along the same elbow path as the forearm.
        var aligned=fore.rotation;
        upper.rotation=Quaternion.FromToRotation(upper.position-fore.position,dir)*upper.rotation;
        fore.rotation=aligned;
        upper.position+=wrist-hand.position;
        hand.rotation=rot;armView.easy.Curl(i,curl,r.held=="야구방망이");
    }
}
