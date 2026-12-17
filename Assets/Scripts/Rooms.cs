using UnityEngine;
public partial class Spring {
    void BuildWorld(string area){
        if(world){world.gameObject.SetActive(false);Destroy(world.gameObject);studio=null;}
        world=Node(null,Vector3.zero);world.name=area;dirtyShadows=true;ClearDamage();props.Clear();leaves.Clear();serial=0;target=null;
        Shader.SetGlobalFloat("_Scene",area=="home"?1:(area=="forest"||area=="lake")?2:area=="menu"?3:0);
        if(area=="home")Home();
        else if(area=="forest")Forest();
        else if(area=="lake")Lake();
        else House();
        Sync(true);Physics.SyncTransforms();
    }
    void Partition(float z,float length,float start,params float[] gaps){
        for(int i=0;i<gaps.Length;i+=2){
            float end=gaps[i]-gaps[i+1]*.5f;
            Wall((start+end)/2,z,end-start);start=end+gaps[i+1];
        }
        if(length>start)Wall((start+length)/2,z,length-start);
    }
    void Home(){
        const string pale="3e8dcc1";
        Floor(1.8f,2,3.6f,4,0,"2d0a77a");Floor(3,-.65f,6,1.3f,0,"2d0a77a");
        Floor(2,-2.55f,2,2.5f,0,"4bac6bf");
        Wall(0,1.35f,5.3f,true,0,pale);Wall(3.6f,2,4,true,0,pale);Wall(1.8f,4,3.6f,false,0,pale);
        Partition(0,6,0,2,1.2f);Partition(-1.3f,6,0,2,1.2f);
        Door("","",2,0,1.2f);Door("","",2,-1.3f,1.2f);
        Wall(1,-2.55f,2.5f,true,0,"4ede6dd");Wall(3,-2.55f,2.5f,true,0,"4ede6dd");Wall(2,-3.8f,2,false,0,"4ede6dd");
        Door("leave","현관",6,-.65f,1.3f,-90,0,true);
        B(world,7.1f,-.065f,-.65f,2.3f,.13f,3,"4bac6bf");
        B(world,14,-.41f,0,13,.52f,32,"536747");
        for(int i=0;i<5;i++){
            Art(world,"birch-tree-cluster",V(11+i*.89f,-1.35f,i*3-6),V(0,8+i%2,0),55*i);
            Art(world,"tall-green-pine-tree",V(15,-.32f,6-i*3),V(0,10-i%3,0),37*i);
            Art(world,"sword-fern-plant",V(9,-.47f,i*.79f-2),V(0,.62f,0),i*40);
        }
        for(int j=0;j<16;j++)B(world,8,.46f,j*.186f-2,.045f,.94f,.045f,Steel);
        B(world,8,.958f,-.56f,.073f,.07f,3.1f,Wood);
        
        Art(world,"sword-fern-plant",V(7.53f,0,-1.61f),V(0,.83f,0));
        Bed(.93f,2.87f,180);Window(3.53f,1.71f,2.25f,-90);Light(1.9f,1.4f);
        Furn(null,3.2f,2.56f,1.52f,.78f,.58f,-90,0,"table",Oak);Furn(null,2.94f,2.61f,.48f,.44f,.43f,90,0,"chair",Wood,55);
        Furn("entry",4.65f,-.22f,1,.77f,.31f,180);Rug(2,-2.67f,1.22f,.68f);
        Sink(2,-3.43f,0,true);
        B(world,2.9f,1.26f,-2.799f,.08f,.68f,.29f,"5698885");

    }
    void Sink(float x,float z,float rot,bool home){
        var t=Furn("vanity",x,z,1.07f,.77f,.53f,rot,0,"cab",home?Oak:Green).transform;
        var a=PropAt(home?"mirror":"bathMirror",home?"거울":"",x,0,z,rot);
        t=a.transform;
        Profile(t,"washbasin",Vector3.zero,White,V(.35f,.764f,.19f),V(.428f,.809f,.249f),
            V(.43f,.833f,.25f),V(.421f,.841f,.244f),V(.39f,.841f,.22f),V(.375f,.833f,.207f),
            V(.326f,.797f,.18f),V(.23f,.786f,.133f),V(0,.775f,0));
        Rod(t,0,.779f,0,.058f,.008f,Steel);Rod(t,0,.784f,0,.042f,.003f,Dark);
        B(t,0,1.51f,-.235f,1.054f,1.42f,.08f,Gold,true);
        B(t,0,2.307f,-.197f,.775f,.079f,.084f,Steel);
        B(t,0,2.302f,-.148f,.689f,.047f,.042f,"6b4d6d7");
        InstallMirror(t);
        Bathroom(home,t);
    }
    void House(){
        Floor(4,2.5f,8,5,0,"2885d43",2.85f);Floor(12,2.5f,8,5,0,"2885d43");
        Floor(8,6,16,2,0,"2885d43");Floor(1.75f,9.5f,3.5f,5,0,"4526a75");
        Floor(8,9.5f,9,5,0,"4aeaa92");B(world,14.25f,2.69f,9.5f,3.5f,.08f,5,"757976",true);
        Floor(11,2.5f,10,5,3.1f,"2765034");B(world,11,-2.855f,9.5f,10,.11f,5,"626561",true);
        B(world,9.25f,-.11f,9.5f,6.5f,.08f,5,"757976",true);
        B(world,1.6f,-.07f,-1,3.1f,.14f,2,Wood,true);B(world,5,-2.87f,9.5f,2,.14f,2,Steel,true);
        Wall(0,6,12,true);Wall(16,6,12,true);Wall(8,12,16);
        Partition(0,16,0,1.6f,1.05f);Partition(5,16,0,4,1.1f,9.4f,1);
        Partition(7,16,0,1.65f,.95f,6.4f,1.15f,10.7f,1);
        Wall(8,2.5f,5,true);Wall(12.5f,1.5625f,3.125f,true);Wall(12.5f,4.5375f,.925f,true);
        Wall(3.5f,9.5f,5,true,0,"4ebe1ca");Wall(9,9.5f,5,true);
        Wall(12.5f,7.75f,1.5f,true);Wall(12.5f,10.75f,2.5f,true);
        Door("front","현관",1.6f,0,1.05f,0,0,true);Door("hall","복도",4,5,1.1f,180);
        Door("bath","욕실",1.65f,7,.95f,180);Door("","",6.4f,7,1.15f,180);
        Door("utility","다용도실",10.7f,7,1,180);Door("stairs","계단문",12.5f,9,1,-90,0,true);
        Door("bed","침실",9.4f,5,1);Door("closet","옷방",12.5f,3.6f,.95f,-90);
        foreach(float x in new[]{2,6,10,14}){Light(x,6);if(x<13)Light(x,9.5f);Light(x,2.5f,x<8?2.85f:2.65f);}
        Window(.065f,1.58f,6,90,1.26f);Rug(8,6,14,.88f);
        Living();
        Sink(.36f,8.67f,90,false);
        B(world,2.93f,1.04f,10.12f,.89f,1.81f,.05f,"5aac2bc",true);
        B(world,.063f,1.325f,9.5f,.014f,2.65f,4.88f,"4ebe1ca");
        B(world,1.75f,1.325f,11.937f,3.39f,2.65f,.014f,"4ebe1ca");
        B(world,6.2f,1.34f,11.938f,5.38f,.88f,.014f,"4ebe1ca");
        var towels=PropAt("towels","수건",1.68f,1.47f,11.84f,180).transform;
        for(int i=0;i<3;i++){
            float x=(1-i)*.6f;
            B(towels,x,.35f,0,.54f,.04f,.06f,Gold);
            B(towels,x,-.04f,.043f,.42f,.8f,.062f,i==1?"5bd8c63":"5e3d4bc",true);
            int count=new[]{2,4,1}[i];
            for(int j=0;j<count;j++)Disk(towels,x+(j-(count-1)*.5f)*.082f,-.29f,.08f,.056f,.016f,Green);
        }
        Bed(10.21f,1.14f,0);Window(10.26f,1.79f,.075f,0);
        foreach(float x in new[]{8.95f,11.55f}){
            var nightstand=Furn(null,x,.49f,.63f,.57f,.58f);
            Art(nightstand.transform,"bedside-table-lamp",V(0,.57f,0),V(.26f,.46f,.26f));
        }
        Rug(10.3f,2.72f,2,.66f);Furn("reading",8.32f,2,1.42f,1.79f,.38f,90,0,"shelf");
        Chest(1,11.18f,4.58f,180);Chest(6,13.69f,4.63f,180);Chest(9,6.42f,5.23f,0);
        Furn("wardrobe",14.28f,.41f,2.98f,2.25f,.61f);
        Furn(null,12.79f,1.55f,1.32f,.52f,.32f,90,0,"shelf",Oak,52);
        var mirror=PropAt("glass","",15.89f,.12f,2.4f,-90,32,Glass).transform;
        B(mirror,0,1,0,.88f,2,.08f,Glass,true);
        var loop=PropAt("loop","다락 고리",14.9f,1.45f,2.45f).transform;
        Rod(loop,0,.61f,0,.023f,1.19f,Gold);Disk(loop,0,0,0,.15f,.04f,Gold);Volume(loop,V(0,.28f,0),V(.32f,.88f,.31f));
        ladder=PropAt("up","다락으로",14.9f,0,2.45f).transform;Steps(ladder);
        Kitchen();OtherFloors();Dressing();LeaveNotes();FitMounts();
    }
    void Steps(Transform t){
        for(int k=-1;k<=1;k+=2)B(t,k*.39f,1.3f,0,.065f,2.74f,.1f,Oak).localEulerAngles=V(16,0,0);
        for(int i=1;i<11;i++)B(t,0,i*.24f,(i*.24f-1.3f)*.29f,.75f,.054f,.2f,Oak);
        Volume(t,V(0,1,0),V(.85f,2,.5f));
    }
    void Kitchen(){
        Fridge();
        var west=Furn("kitchenWest",3.95f,10.03f,2.49f,.9f,.69f,90);
        var prep=Furn("prep",6.16f,11.58f,4.97f,.9f,.69f,180);
        Window(4.93f,1.73f,11.92f,180);
        var hot=PropAt("heat","온열 받침",6.38f,.90f,11.48f,180);
        Attach(hot,"prep",.83f);
        B(hot.transform,0,.06f,0,.61f,.13f,.47f,Green,true);
        Rod(hot.transform,0,.14f,0,.37f,.036f,Cream);Disk(hot.transform,.21f,.07f,.24f,.074f,.03f,Red);
        Item("태엽축",6.38f,1.14f,11.41f,"prep",.83f);
        KitchenFittings(west.transform,prep.transform);
        Chest(4,8.61f,10.01f,-90);Chest(5,11.48f,11.55f,180);
        Furn("dining",7.86f,8.14f,.96f,.78f,1.48f,0,0,"table",Oak);
        foreach(int k in new[]{-1,1})Furn(null,7.86f+k*.73f,7.99f,.41f,.46f,.42f,-90*k,0,"chair",Wood,50);
        Chest(10,7.79f,8.46f,-90,.78f);
        Art(world,"front-load-washing-machine",V(9.91f,0,11.49f),V(.97f,1.06f,.81f),180);
        Volume(world,V(9.91f,.52f,11.49f),V(.97f,1.04f,.81f));
        Furn("utilityShelf",9.36f,9.5f,1.6f,1.49f,.4f,90,0,"shelf");
        Stairwell();
    }
    void OtherFloors(){
        foreach(int k in new[]{0,1}){
            float z=k==0?2.5f:9.5f,y=k==0?3.1f:-2.8f;
            string c=k==0?Wood:"757976";
            Wall(11,z-2.5f,10,false,y,c);Wall(11,z+2.5f,10,false,y,c);Wall(16,z,5,true,y,c);
            foreach(float x in new[]{8,11,14}){if(k==1&&x>12)continue;Light(x,z,y+2.65f);B(world,x,y+2.53f,z,.135f,.23f,5,Dark);}
        }
        Wall(6,2.5f,5,true,3.1f,Wood);Window(6.09f,5.06f,2.47f,90);
        Chest(3,6.47f,2.53f,90,3.1f);
        Furn("shelf",6.41f,4.13f,1.23f,.72f,.52f,90,3.1f);
        Chest(11,6.44f,4.13f,90,3.82f);
        var films=PropAt("films","라이트박스",9.9f,4.45f,4.84f,180).transform;
        B(films,0,0,0,1.62f,.91f,.12f,Dark,true);
        for(int i=-1;i<=1;i++)B(films,i*.48f,0,.065f,.41f,.61f,.03f,Lamp);
        for(int i=0;i<6;i++)Furn(null,7+i*1.22f,.55f,.91f,.44f+i%3*.16f,.78f,0,3.1f,"cab",Oak,32);
        Steps(PropAt("back","옷방으로",14.98f,3.1f,2.45f).transform);
        Wall(6,7.95f,1.9f,true,-2.8f);Wall(6,11.05f,1.9f,true,-2.8f);
        Door("cargo","운반문",6,9.5f,1.2f,90,-2.8f,true);
        Chest(7,10.5f,7.44f,0,-2.8f);
        Workshop();
        var lift=PropAt("lift","지연 운반기",9,-2.8f,11.58f,180).transform;
        B(lift,0,1,0,2.62f,2,.62f,"304746",true);
        B(lift,0,.07f,0,2.68f,.14f,.652f,Steel);
        B(lift,0,1.979f,0,2.664f,.082f,.67f,"253131");
        foreach(float s in new[]{-1f,1f}){
            B(lift,s*.79f,1.015f,.316f,.974f,1.751f,.022f,"192827");
            B(lift,s*.79f,1.015f,.334f,.938f,1.715f,.019f,"486460");
            B(lift,s*.228f,1.016f,.346f,.049f,1.713f,.042f,Steel);
            foreach(float y in new[]{.21f,1.823f})
                foreach(float x in new[]{.39f,1.188f})Disk(lift,s*x,y,.349f,.032f,.021f,Steel);
        }
        for(int j=0;j<7;j++)B(lift,-.78f,.284f+j*.043f,.35f,.612f,.018f,.03f,Black);
        for(int j=0;j<=16;j++)B(lift,-.158f,.333f+.084f*j,.403f,j%4==0?.086f:.05f,.007f,.012f,Cream);
        Rod(lift,0,1.005f,.381f,.034f,1.63f,Steel);
        foreach(float x in new[]{-.98f,-.58f}){
            Disk(lift,x,.82f,.376f,.097f,.11f,Steel);
            Disk(lift,x,.82f,.456f,.04f,.111f,Gold);
        }
        Disk(lift,-.78f,1.34f,.356f,.414f,.039f,Black);
        Disk(lift,-.78f,1.34f,.38f,.361f,.034f,Steel);
        for(int i=0;i<3;i++){
            float cy=1.53f-i*.52f;
            Disk(lift,.81f,cy,.347f,.478f,.044f,"967749");
            Disk(lift,.81f,cy,.365f,.418f,.038f,Steel);
            Disk(lift,.81f,cy,.381f,.39f,.016f,Black);
            for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3;
                Disk(lift,.81f+.222f*Mathf.Cos(a),cy+.222f*Mathf.Sin(a),.377f,.024f,.016f,Steel);
            }

        }
        B(lift,0,1,.34f,.36f,1.64f,.08f,Black);
        weight=B(lift,0,.32f,.4f,.31f,.21f,.08f,Gold);
        Disk(lift,-.78f,1.34f,.417f,.304f,.063f,Red);
        Disk(lift,-.78f,1.34f,.454f,.258f,.025f,"bd4737");
        var handle=Rod(lift,-.78f,.82f,.511f,.071f,.51f,Black);handle.localEulerAngles=V(0,0,90);
    }
}
