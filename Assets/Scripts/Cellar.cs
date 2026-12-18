using UnityEngine;

public partial class Spring {
    const float Landing=14.76f, Divider=9.88f, Top=12.99f, Foot=12.52f;
    // The controller travels along the pitch line. Treads stay out of locomotion physics
    // so the camera moves continuously, including when using the VR stick.
    static float StairHeight(float x,float z,float floor){
        if(floor>1||x<12.49f||z<8.05f||z>12)return floor;
        if(z<Divider)return -1.4f*Mathf.InverseLerp(Top,Landing,x);
        return -2.8f+1.4f*Mathf.InverseLerp(Foot,Landing,x);
    }
    void Stairwell(){
        const string stone="757976",paint="293937",stripe="d5a354";
        var t=Node(world,Vector3.zero);t.name="계단실";
        B(t,15.993f,-.065f,9.51f,.11f,.24f,4.97f,stone);
        B(t,14.25f,-.065f,11.99f,3.5f,.24f,.11f,stone);
        B(t,14.22f,-.04f,8.12f,3.48f,5.58f,.15f,stone,true);
        B(t,12.51f,-1.45f,8.45f,.12f,2.71f,2.88f,stone,true);
        B(t,12.745f,-.085f,9.015f,.49f,.17f,1.73f,"606060");
        B(t,15.38f,-1.485f,10.04f,1.24f,.17f,3.86f,"606060");
        B(t,15.38f,-2.21f,10.04f,1.24f,1.22f,3.86f,stone);
        for(int i=0;i<16;i++){
            float top=-i*.0875f;
            B(t,Top+(i+.5f)*(Landing-Top)/16,(top-2.8f)/2,Divider,(Landing-Top)/16+.001f,top+2.8f,.122f,stone);
        }
        B(t,12.742f,-1.4f,Divider,.49f,2.8f,.122f,stone);
        // The central guard extends between the two flights, with space around its end.
        Volume(t,V(13.62f,-.56f,Divider),V(2.32f,4.45f,.105f));
        void Bar(Vector3 a,Vector3 b,float radius,string finish){
            Vector3 m=(a+b)*.5f;
            var rod=Rod(t,m.x,m.y,m.z,radius,(a-b).magnitude,finish);
            rod.rotation=Quaternion.FromToRotation(Vector3.up,(a-b).normalized);
        }
        for(int run=0;run<2;run++){
            bool upper=run==0;
            float z=upper?9.035f:10.916f,start=upper?Top:Foot,baseY=upper?0:-2.8f;
            float pitch=(Landing-start)/8,step=upper?-.175f:.175f,width=upper?1.69f:2.085f;
            for(int i=0;i<8;i++){
                float x=start+(i+.5f)*pitch,y=baseY+(i+1)*step;
                B(t,x,(y-2.8f)*.5f,z,pitch+.002f,y+2.8f,width,stone);
                B(t,x,y-.022f,z,pitch+.012f,.044f,width,"626561");
                float lip=x+(upper?1:-1)*pitch*.5f;
                B(t,lip,y-.019f,z,.034f,.041f,width,paint);
                B(t,lip+(upper?-.032f:.032f),y+.001f,z,.035f,.003f,width-.095f,stripe);
            }
            foreach(float edge in new[]{upper?8.275f:11.85f,upper?9.811f:9.949f}){
                for(int j=0;j<=8;j++){
                    float x=start+pitch*j,y=baseY+j*step;
                    if(upper&&j==0)x=12.86f;
                    if(edge>9&&edge<11){
                        Rod(t,x,y+.376f,edge,.036f,1.06f,paint);
                        Rod(t,x,y+.875f,edge,.048f,.046f,"a38050");
                    }else if(j%2==0)Disk(t,x,y+.86f,edge,.042f,.24f,paint);
                }
                foreach(float h in new[]{.43f,.89f}){
                    if(h<.8f&&(edge<9||edge>11))continue;
                    Bar(V(start,baseY+h,edge),V(Landing,-1.4f+h,edge),h>.8f?.063f:.026f,paint);
                }
            }
        }
        Bar(V(Landing,-.51f,9.811f),V(Landing,-.51f,9.949f),.064f,paint);
        Bar(V(12.56f,.89f,9.811f),V(Top,.89f,9.811f),.063f,paint);
        foreach(float y in new[]{1.39f,1.59f}){
            Disk(t,15.78f,y,10.05f,.082f,3.79f,"445452");
            foreach(float z in new[]{8.48f,9.98f,11.67f})Disk(t,15.78f,y,z,.105f,.063f,Steel);
        }
        foreach(float z in new[]{8.99f,10.92f}){
            Art(t,"industrial_caged_sconce",V(15.795f,.33f,z),V(.23f,.405f,.235f),-90);
            Ball(t,15.69f,.493f,z,.079f,.155f,.079f,Lamp);
        }
        Art(t,"power_box_01",V(15.71f,-.39f,9.94f),V(.49f,.57f,.39f),-90);
    }

    readonly System.Collections.Generic.Dictionary<string,Transform> mounts=new System.Collections.Generic.Dictionary<string,Transform>();
    void FitMounts(){
        mounts.Clear();
        void Socket(string id,string item,Vector3 at,float scale){
            var t=Node(props[id].transform,at);
            t.name=item;t.localScale=Vector3.one*scale;Model(t,item);mounts[item]=t;
        }
        for(int i=0;i<3;i++)Socket("lift",Run.Rewards[5+i],V(.81f,1.53f-i*.52f,.459f),1.43f);
        Socket("p2","배터리",V(-.159f,.117f,.236f),.73f);
        Socket("p2","태엽축",V(.152f,.117f,.236f),.73f);
        Socket("p2","황동 분침",V(0,.43f,.303f),1.184f);
        Socket("p3","새 부리 열쇠",V(.327f,.473f,.387f),.915f);
        Socket("heat","초",V(0,.284f,0),1);
    }
    void UpdateMountedItems(){
        if(!props.ContainsKey("lift"))return;
        foreach(var entry in mounts){
            bool visible=r.used.Contains(entry.Key);
            if(entry.Key=="초")visible&=r.wax<3;
            entry.Value.gameObject.SetActive(visible);
        }
    }
    void Workshop(){
        const float y=-2.8f;
        var desk=PropAt("desk","",8.4f,y,7.585f,0,110,Steel);
        var t=desk.transform;
        var scale=V(.97f,1.09f,.923f);
        Part(t,"metal_office_desk",2,scale,Vector3.zero);
        Volume(t,V(0,.42f,-.038f),V(1.936f,.85f,.788f));Shade(t,1.94f,.88f);
        foreach(int i in new[]{0,1,3,4,5,6,7,8}){
            var leaf=Node(t,Vector3.zero);
            var part=Part(leaf,"metal_office_desk",i,scale,Vector3.zero);
            var b=part.GetComponent<MeshFilter>().sharedMesh.bounds;
            bool tray=i==1||i==8;
            var mid=Vector3.Scale(b.center,scale);
            Volume(leaf,V(mid.x,mid.y,.414f),V(.39f,tray?.042f:.153f,.072f));
            Hinge(desk,leaf,"steel"+i,tray?"받침판":"서랍",tray?.34f:.51f);
        }
        var photo=PropAt("bench","벤치 사진",8.44f,-1.93f,7.72f);Attach(photo,"desk",.86f);
        B(photo.transform,0,0,0,.347f,.012f,.228f,Cream,true);
        Art(photo.transform,"postcard_set_01",V(0,.008f,.102f),V(.324f,.204f,.002f),0).localEulerAngles=V(-90,0,0);
        Art(t,"desk_lamp_arm_01",V(-.647f,.859f,-.017f),V(.206f,.79f,.536f),115);
        Art(t,"metal_toolbox",V(.639f,.859f,-.112f),V(.426f,.314f,.305f),-12);
        Art(t,"small_oil_can_01",V(.669f,.859f,.198f),V(.219f,.212f,.088f),28);
        int fixtureNo=0;
        void Fixture(string key,float x,float z,float w,float h,float d,float angle=0){
            var obj=PropAt("workshop"+fixtureNo++,"",x,y,z,angle,h<.6f?58:94,Steel).transform;
            Art(obj,key,Vector3.zero,V(w,h,d));Volume(obj,V(0,h/2,0),V(w,h,d));Shade(obj,w,d);
        }
        Fixture("metal_stool_02",7.65f,8.48f,.42f,.49f,.42f,18);
        Fixture("industrial_storage_cart",11.856f,8.269f,1.146f,1.01f,.693f,-4);
        Fixture("portable_generator",6.68f,7.71f,.93f,.684f,.653f,17);
        Fixture("barrel_03",7.05f,11.45f,.611f,.91f,.61f,18);
        Fixture("barrel_03",7.12f,10.81f,.588f,.86f,.59f,190);
        Fixture("metal_stool_02",10.77f,11.448f,.43f,.47f,.43f,36);
        var bench=Furn(null,11.75f,11.55f,1.43f,.87f,.607f,180,y,"table",Steel,78);
        Art(bench.transform,"metal_tool_chest",V(.32f,.87f,-.038f),V(.714f,.69f,.426f),4);
        Art(bench.transform,"small_oil_can_01",V(-.229f,.87f,.068f),V(.26f,.24f,.1f),4);
        Art(bench.transform,"plastic_crate_02",V(-.471f,.87f,-.047f),V(.382f,.224f,.367f),90);
        foreach(bool east in new[]{false,true}){
            var rack=PropAt(east?"eastRack":"westRack","",east?11.858f:6.426f,y,east?7.387f:10.942f,east?0:90,122,Steel).transform;
            Art(rack,"steel_frame_shelves_01",Vector3.zero,V(1.185f,2.12f,.524f));
            Volume(rack,V(0,1.06f,0),V(1.185f,2.12f,.524f));Shade(rack,1.2f,.52f);
            int index=0;
            foreach(float h in new[]{.053f,.29f,.527f,.763f}){
                foreach(float side in new[]{-1f,1f}){
                    int k=index++%4;if(k==2)continue;
                    bool box=k==0||k==3;
                    Art(rack,box?"cardboard_box_01":"plastic_crate_02",V(.259f*side,h*2.12f,.018f),
                        box?V(.365f,.309f,.445f):V(.472f,.251f,.405f),box?90+side*5:side*4);
                }
            }
        }
    }
}

