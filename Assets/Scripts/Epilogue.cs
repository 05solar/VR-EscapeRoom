using UnityEngine;
public partial class Spring {
    Transform finalLight;
    void LastShot(){
        foreach(var robe in robes)robe.gameObject.SetActive(r.hero==0);
        if(r.hero==3){
            var t=Node(world,V(0,0,5));
            B(t,0,2.27f,0,1.41f,.25f,1.1f,Red);Ink(t,"공 중 전 화",0,2.27f,.565f,.127f);
            foreach(int k in new[]{-1,1})B(t,k*.62f,1.08f,.47f,.084f,2.16f,.084f,Red);
            B(t,0,1.12f,-.45f,1.25f,2.22f,.1f,Green);B(t,0,1.01f,.02f,1.22f,.07f,.98f,Wood);
            B(t,0,1.52f,0,.64f,.82f,.45f,Steel);B(t,.19f,1.52f,.25f,.12f,.32f,.052f,Black);
            for(int i=0;i<12;i++)Disk(t,-.2f+i%3*.093f,1.43f+i/3*.093f,.244f,.065f,.046f,Ivory);
            if(r.bag.Contains("녹음테이프"))Model(Node(t,V(-.146f,1.123f,.4f)),"녹음테이프");
            finalLight=B(t,0,2.09f,.24f,1.13f,.062f,.55f,"6ff4636");
            heroBody.position=V(-.34f,0,5.985f);heroBody.eulerAngles=V(0,153,0);
            var phone=Node(heroBody.GetComponent<Actor>().bone[4],V(-.122f,.063f,.058f));
            phone.localEulerAngles=V(-31,-14,-6);
            B(phone,0,-.065f,0,.044f,.216f,.048f,Black);
            foreach(float y in new[]{.041f,-.17f})Ball(phone,.016f,y,0,.078f,.081f,.092f,Dark);
            Frame(V(1.68f,1.54f,7.19f),V(-.11f,1.36f,5.51f),41);
        }else if(r.hero==2){
            var t=Node(world,V(0,0,5));
            props["benchWood"].gameObject.SetActive(false);
            B(t,0,-.005f,1,8,.04f,7,"2af8961");B(t,0,2.94f,1,8,.05f,7,Cream);
            B(t,-3.3f,1.5f,1,.17f,3,7,"3c7b697");B(t,3.3f,1.5f,1,.17f,3,7,"3c7b697");
            B(t,0,1.5f,-1.3f,7,3,.2f,Cream);B(t,.12f,1.52f,-1.14f,3.95f,1.38f,.12f,Green);
            Ink(t,"졸업 작품  /  마지막 태엽",0,1.91f,-1.07f,.192f);Dial(Node(t,V(-1.34f,1.82f,-1)),.49f,false);
            for(int i=-1;i<=1;i++){
                B(t,i*1.41f,.82f,.5f,1.23f,.075f,.7f,Oak);
                B(t,i*1.41f,.87f,.51f,.34f,.024f,.42f,Cream);
                foreach(int k in new[]{-1,1})B(t,i*1.41f+.51f*k,.41f,.5f,.074f,.82f,.54f,Steel);
            }
            heroBody.position=V(0,.01f,5);heroBody.eulerAngles=V(0,0,0);Frame(V(.8f,1.62f,7.82f),V(.26f,1.22f,4.85f),47);
        }else{
            heroBody.position=V(.05f,0,3.14f);heroBody.eulerAngles=V(0,90,0);
            for(int i=0;i<3;i++){
                robes[i].position=V(2.5f,0,2.49f+i*.63f);robes[i].eulerAngles=V(0,-90,0);
            }
            if(r.hero==0){
                Frame(V(1.31f,1.42f,-.012f),V(1.4f,.95f,3.17f),48);
            }else{
                var ball=Node(world,V(1.81f,.529f,3));
                Ball(ball,0,0,0,.09f,.09f,.09f,Cream);
                for(int i=0;i<26;i++){
                    float angle=i*Mathf.PI/13;
                    foreach(int s in new[]{-1,1})
                        Ball(ball,.04f*Mathf.Cos(angle),.04f*Mathf.Sin(angle),s*.02f,.005f,.005f,.004f,Red);
                }
                var date=Node(ball,Vector3.zero);
                var view=V(1.23f,1.02f,3.38f);
                date.rotation=Quaternion.LookRotation(view-ball.position);
                Ink(date,"참가자 17호",0,0,.0456f,.0085f,Black);
                Frame(view,V(1.81f,.532f,3),32);
            }
        }
    }
}
