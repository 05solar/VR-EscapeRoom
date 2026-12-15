using UnityEngine;
public partial class Spring {
    Transform finalLight;
    void LastShot(bool fail){
        fade=.32f;
        if(fail){
            var t=Node(world,V(4.46f,0,3.05f),0);
            B(t,0,.97f,0,2.45f,.115f,.82f,Oak);
            B(t,0,1.6f,-.47f,5.6f,2.74f,.1f,Green);B(t,0,.58f,.335f,2.45f,.75f,.13f,Dark);
            if(r.hero==0){
                for(int j=-1;j<=1;j++)Figure(t,V(.56f*j,1.02f,0),-1).localScale=Vector3.one*.52f;
            }else if(r.hero==1){
                var fake=Node(t,V(0,1.15f,0));fake.localEulerAngles=V(0,0,84);Rod(fake,0,.15f,0,.111f,.66f,"5c44d43");Rod(fake,0,-.35f,0,.069f,.38f,Black);
            }else{
                B(t,0,1.29f,0,.87f,.52f,.029f,Cream);
                Ink(t,r.hero==3?"수정 후 재제출":"재시험",0,1.29f,.018f,.093f,Dark);
                if(r.hero==3)Dial(Node(t,V(-.68f,1.25f,.03f)),.45f,false);
            }
            if(r.bag.Contains("녹음테이프"))Model(Node(t,V(.61f,1.112f,.17f)),"녹음테이프");
            Place(V(4.46f,1.54f,4.52f),180,8);
        }else if(r.hero==3){
            var t=Node(world,V(0,0,5));
            B(t,0,2.27f,0,1.41f,.25f,1.1f,Red);Ink(t,"공 중 전 화",0,2.27f,.565f,.127f);
            foreach(int k in new[]{-1,1})B(t,k*.62f,1.08f,.47f,.084f,2.16f,.084f,Red);
            B(t,0,1.12f,-.45f,1.25f,2.22f,.1f,Green);B(t,0,1.01f,.02f,1.22f,.07f,.98f,Wood);
            B(t,0,1.52f,0,.64f,.82f,.45f,Steel);B(t,.19f,1.52f,.31f,.12f,.62f,.16f,Black);
            for(int i=0;i<12;i++)Disk(t,-.2f+i%3*.093f,1.43f+i/3*.093f,.244f,.065f,.046f,Ivory);
            if(r.bag.Contains("녹음테이프"))Model(Node(t,V(-.146f,1.123f,.4f)),"녹음테이프");
            finalLight=B(t,0,2.09f,.24f,1.13f,.062f,.55f,"6ff4636");
            heroBody.position=V(-.77f,0,6.23f);heroBody.eulerAngles=V(0,134,0);
            Place(V(.37f,1.56f,7.15f),193,2);
        }else if(r.hero==2){
            var t=Node(world,V(0,0,5));
            props["benchWood"].gameObject.SetActive(false);foreach(var robe in robes)robe.gameObject.SetActive(false);
            B(t,0,-.005f,1,8,.04f,7,"2af8961");B(t,0,2.94f,1,8,.05f,7,Cream);
            B(t,-3.3f,1.5f,1,.17f,3,7,"3c7b697");B(t,3.3f,1.5f,1,.17f,3,7,"3c7b697");
            B(t,0,1.5f,-1.3f,7,3,.2f,Cream);B(t,.12f,1.52f,-1.14f,3.95f,1.38f,.12f,Green);
            Ink(t,"출   석   부",0,1.91f,-1.07f,.192f);Dial(Node(t,V(-1.34f,1.82f,-1)),.49f,false);
            for(int i=-1;i<=1;i++){
                B(t,i*1.41f,.82f,.5f,1.23f,.075f,.7f,Oak);
                B(t,i*1.41f,.87f,.51f,.34f,.024f,.42f,Cream);
                foreach(int k in new[]{-1,1})B(t,i*1.41f+.51f*k,.41f,.5f,.074f,.82f,.54f,Steel);
            }
            heroBody.position=V(0,.01f,5);heroBody.eulerAngles=V(0,0,0);Place(V(.8f,1.6f,7.28f),198,6);
        }else{
            heroBody.position=V(.05f,0,3.14f);heroBody.eulerAngles=V(0,90,0);
            for(int i=0;i<3;i++){
                robes[i].position=V(2.5f,0,2.49f+i*.63f);robes[i].eulerAngles=V(0,-90,0);
            }
            Place(V(1.19f,1.72f,.062f),0,11);
        }
    }
}
