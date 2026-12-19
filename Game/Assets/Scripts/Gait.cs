using UnityEngine;

public partial class Spring {
    const float ExitStepSeconds=.505f;
    float stride,priorStep;
    Vector2 travelAxis=Vector2.up;
    float FootPhase=>Mathf.PI*walk;
    float StepLength=>Mathf.Lerp(.78f,.56f,duck);
    void MeasureSteps(Vector3 delta,Vector3 p){
        var local=body.InverseTransformDirection(delta);
        var move=new Vector2(local.x,local.z);
        float distance=move.magnitude;
        if(distance<.0001f)return;
        travelAxis=move/distance;
        // Phase counts contacts, preserving the fraction left over by a short frame.
        int last=Mathf.FloorToInt(walk);
        walk+=distance/StepLength;
        if(Mathf.FloorToInt(walk)==last)return;
        string surface=r.phase=="forest"?"road":r.phase=="home"?(p.z< -1.32f?"tile":"step"):
            p.y==0&&p.z>5.5f&&p.z<6.5f?"carpet":p.z>7?"tile":"step";
        Fx(surface,p);
    }
    void SmoothStride(float dt){
        bool moving=walk-priorStep>.0001f&&Free&&!Menu;
        stride=Mathf.MoveTowards(stride,moving?1:0,dt*(moving?7:5.6f));
        priorStep=walk;
    }
    void WalkCycle(Actor a,float contacts,float length,float amount,Vector2 axis,float running=0){
        if(amount<=0)return;
        var b=a.bone;
        float phase=contacts*Mathf.PI;
        float cross=Mathf.Sin(phase),reach=Mathf.Cos(phase);
        float advance=reach*axis.y;
        float squat=length*length*.147f*reach*reach+.013f;
        // Shorten stance and lift the hips between contacts during a sprint.
        squat=Mathf.Lerp(squat,.068f-.04f*Mathf.Cos(2*phase+1.14f),running);
        b[0].localPosition+=V(-.029f*cross,-squat,0)*amount;
        b[0].localRotation*=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(0,3*advance,-2*cross),amount);
        b[2].localRotation*=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(2.7f,-8*advance,3.1f*cross),amount);
        b[4].localRotation*=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(-1.6f,4*advance,-.84f*cross),amount);
        for(int side=0;side<2;side++){
            int k=11+side*3,arm=5+side*3;
            float sign=side==0?1:-1;
            float u=Mathf.Repeat(contacts+side,2);
            float stance=1-.36f*running;
            float swing=Mathf.Clamp01((u-stance)/(2-stance));
            // A planted foot moves backwards at the speed of the root. Match this
            // velocity at both ends of the swing so it rolls off the toe smoothly.
            float along=length*(.5f*stance-.076f*running-u+2*Mathf.SmoothStep(0,1,swing));
            float rise=Mathf.Sin(Mathf.PI*swing);
            float lift=rise*rise*(.113f+.047f*Mathf.Cos(Mathf.PI*swing));
            // Roll through the toes, tuck the heel behind the knee, then bring
            // the shoe back down under the hip before the next impact.
            float toe=Ease(.39f,.93f,u)-Ease(1.04f,1.76f,u);
            float recovery=Ease(.61f,1.14f,u)-Ease(1.14f,1.95f,u);
            lift=Mathf.Lerp(lift,.153f*toe+.233f*recovery,running);
            var thigh=b[k+1].localPosition;
            var shin=b[k+2].localPosition;
            float upper=thigh.magnitude,lower=shin.magnitude;
            float y=Mathf.Max(.15f,-thigh.y-shin.y-squat-lift);
            float z=along*axis.y;
            float d=Mathf.Clamp(Mathf.Sqrt(y*y+z*z),Mathf.Abs(upper-lower)+.001f,upper+lower-.001f);
            float knee=Mathf.Acos(Mathf.Clamp((d*d-upper*upper-lower*lower)/(2*upper*lower),-1,1));
            float hip=-Mathf.Atan2(z,y)-Mathf.Atan2(lower*Mathf.Sin(knee),upper+lower*Mathf.Cos(knee));
            float upperRest=Mathf.Atan2(thigh.z,-thigh.y);
            float lowerRest=Mathf.Atan2(shin.z,-shin.y);
            float upperPitch=(hip+upperRest)*Mathf.Rad2Deg;
            float lowerPitch=(knee+lowerRest-upperRest)*Mathf.Rad2Deg;
            float roll=Mathf.Atan2(along*axis.x*.55f+.029f*cross,y)*Mathf.Rad2Deg;
            float foot=(18*rise*(1-swing)-8*Mathf.Pow(Mathf.Max(0,sign*reach),6))*axis.y;
            foot=Mathf.Lerp(foot,53*toe-5*Mathf.Pow(Mathf.Max(0,sign*reach),6),running);
            b[k].localRotation=Quaternion.Slerp(b[k].localRotation,Quaternion.Euler(upperPitch,-3*advance,roll),amount);
            b[k+1].localRotation=Quaternion.Slerp(b[k+1].localRotation,Quaternion.Euler(lowerPitch,0,0),amount);
            b[k+2].localRotation=Quaternion.Slerp(b[k+2].localRotation,Quaternion.Euler(foot-upperPitch-lowerPitch,0,-roll),amount);
            float pendulum=sign*Mathf.Cos(phase-.20f)*axis.y;
            b[arm].localRotation*=Quaternion.Euler((16*pendulum+3)*amount,0,-2*sign*amount);
            b[arm+1].localRotation*=Quaternion.Euler((-10+6*pendulum)*amount,0,0);
            if(running>0){
                float pump=sign*Mathf.Cos(phase+.27f);
                float bend=-78+15*sign*Mathf.Cos(phase-.19f);
                // The athlete's bind pose has splayed arms. Swing in torso
                // space and bend both elbows in the same plane as the stride.
                var restArm=a.role==1?Quaternion.Euler(0,0,39*sign):Quaternion.identity;
                var swingArm=Quaternion.Euler(1+44*pump,7*sign,-3*sign)*restArm;
                var swingFore=Quaternion.Inverse(restArm)*Quaternion.Euler(bend,0,0)*restArm;
                b[arm].localRotation=Quaternion.Slerp(b[arm].localRotation,swingArm,running*amount);
                b[arm+1].localRotation=Quaternion.Slerp(b[arm+1].localRotation,swingFore,running*amount);
            }
        }
        if(a.easy)a.easy.Drape(a);
    }
    void WalkingHero(Actor a,float t,float contacts,float length,float weight=1){
        // The baseball player's authored 33-frame loop lands on frame nine.
        if(a.role==1&&weight==1&&length>.5f){
            BasePose(a,(9+contacts*16.5f)/30f,1);
            return;
        }
        BasePose(a,t);
        WalkCycle(a,contacts,length,weight,Vector2.up);
    }
}
