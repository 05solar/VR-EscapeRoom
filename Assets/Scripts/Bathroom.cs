using System.Collections.Generic;
using UnityEngine;

public partial class Spring {
    Transform waterSurface,lid,flushButton,swirl,valve,fallingWater,tapStream,tapLever;
    Mesh bowlBase,sprayMesh;
    Prop toilet,shower,tap;
    float flushAge,lidOpen,showerFlow,tapFlow;
    bool raised,running,tapOn;
    AudioSource showerLoop,tapLoop;
    Material drops;
    readonly Dictionary<string,Mesh> forms=new Dictionary<string,Mesh>();

    // Profile rows describe the horizontal and depth radii at each elevation.
    Transform Profile(Transform parent,string key,Vector3 at,string color,params Vector3[] rows){
        if(!forms.TryGetValue(key,out Mesh m)){
            const int count=64;
            var pts=new Vector3[rows.Length*count];var tri=new List<int>();
            for(int j=0;j<rows.Length;j++)for(int i=0;i<count;i++){
                float angle=i*Mathf.PI*2/count;int a=j*count+i,b=j*count+(i+1)%count;
                pts[a]=V(Mathf.Sin(angle)*rows[j].x,rows[j].y,Mathf.Cos(angle)*rows[j].z);
                if(j>0)tri.AddRange(new[]{a-count,b-count,b,b,a,a-count});
            }
            m=new Mesh{name=key,vertices=pts,triangles=tri.ToArray()};m.RecalculateNormals();forms[key]=m;
        }
        var t=Node(parent,at);t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat(color);return t;
    }
    void Bathroom(bool home,Transform sink){
        raised=running=tapOn=false;lidOpen=showerFlow=tapFlow=0;flushAge=4;
        toilet=home?PropAt("seat","변기 뚜껑 열기",1.44f,0,-2.01f,90):PropAt("seat","변기 뚜껑 열기",3.02f,0,8.62f,-90,76);
        var t=toilet.transform;
        var model=Art(t,"white-porcelain-toilet",Vector3.zero,V(.49f,.8f,.695f));
        var filter=model.GetComponent<MeshFilter>();
        if(!bowlBase){
            bowlBase=Instantiate(filter.sharedMesh);
            var verts=bowlBase.vertices;var tri=bowlBase.triangles;var keep=new List<int>();
            for(int i=0;i<tri.Length;i+=3){
                var p=Vector3.Scale((verts[tri[i]]+verts[tri[i+1]]+verts[tri[i+2]])/3,model.localScale);
                if(p.z>-.173f&&p.y>.374f)continue;
                keep.Add(tri[i]);keep.Add(tri[i+1]);keep.Add(tri[i+2]);
            }
            // Leave enough clearance to press the cistern button above the upright lid.
            for(int j=0;j<verts.Length;j++){
                float height=verts[j].y*model.localScale.y;
                verts[j].y+=.17f*Ease(.43f,.71f,height)/model.localScale.y;
            }
            bowlBase.vertices=verts;bowlBase.triangles=keep.ToArray();bowlBase.RecalculateBounds();
        }
        filter.sharedMesh=bowlBase;
        Volume(t,V(0,.21f,.071f),V(.49f,.435f,.55f));
        var flush=PropAt("flush","물 내리기",0,0,0).transform;
        flush.SetParent(t,false);Volume(flush,V(0,.679f,-.25f),V(.5f,.614f,.21f));
        flushButton=Rod(flush,0,.98f,-.258f,.082f,.028f,Steel);
        var offset=V(0,0,.08f);
        Profile(t,"basin",offset,"e2e3de",V(.225f,.337f,.248f),V(.244f,.38f,.269f),V(.236f,.406f,.257f),V(.17f,.406f,.199f),V(.157f,.387f,.18f),V(.102f,.239f,.123f),V(0,.202f,0));
        Profile(t,"seat ring",offset,White,V(.17f,.411f,.19f),V(.229f,.411f,.245f),V(.234f,.423f,.25f),V(.222f,.439f,.24f),V(.161f,.435f,.188f),V(.155f,.422f,.178f),V(.17f,.411f,.19f));
        lid=Node(t,V(0,.452f,-.156f));
        Profile(lid,"cover",V(0,0,.235f),"f2f1e9",V(0,-.01f,0),V(.23f,-.01f,.245f),V(.233f,0,.247f),V(.22f,.012f,.236f),V(0,.016f,0));
        Volume(lid,V(0,0,.235f),V(.44f,.03f,.47f));
        waterSurface=Rod(t,0,.333f,.08f,.287f,.009f,"668e99");waterSurface.localScale=Vector3.Scale(waterSurface.localScale,V(1,1,1.17f));
        swirl=Node(waterSurface,Vector3.zero);
        for(int i=0;i<23;i++){
            float a=i*2.4f,d=.08f+.014f*i;
            Ball(swirl,d*Mathf.Cos(a),1,d*Mathf.Sin(a),.062f,.36f,.028f,"bbd4d9");
        }
        tap=PropAt("tap","수도꼭지 틀기",0,0,0);
        tap.transform.SetParent(sink,false);tap.transform.localPosition=V(-.352f,0,0);
        Volume(tap.transform,V(.065f,.985f,-.12f),V(.207f,.34f,.18f));
        Rod(tap.transform,0,.778f,-.168f,.078f,.022f,Steel);
        Rod(tap.transform,0,.947f,-.168f,.039f,.342f,Steel);
        B(tap.transform,.071f,1.1f,-.11f,.205f,.03f,.033f,Steel).localEulerAngles=V(0,-39,0);
        Rod(tap.transform,.144f,1.085f,-.051f,.04f,.037f,Steel);
        tapLever=B(tap.transform,0,1.142f,-.17f,.027f,.016f,.108f,Steel);
        tapStream=Rod(tap.transform,.144f,.926f,-.051f,.014f,.284f,"91c3cc");
        shower=home?PropAt("spray","샤워기 틀기",2.903f,0,-2.30f,-90):PropAt("spray","샤워기 틀기",3.39f,0,10.87f,-90,57,Steel);
        t=shower.transform;
        Volume(t,V(0,1.53f,.082f),V(.43f,1.37f,.174f));
        Rod(t,0,1.59f,.054f,.028f,1.09f,Steel);
        foreach(float h in new[]{1.06f,1.97f})Disk(t,0,h,.034f,.104f,.069f,Steel);
        B(t,0,2.135f,.221f,.029f,.028f,.36f,Steel);
        Rod(t,0,2.091f,.394f,.029f,.114f,Steel);
        Rod(t,0,2.04f,.394f,.277f,.034f,Steel);
        Rod(t,0,2.021f,.394f,.259f,.011f,Black);
        B(t,0,1.06f,.102f,.336f,.052f,.074f,Steel);
        valve=Node(t,V(0,1.06f,.158f));Disk(valve,0,0,0,.096f,.065f,Dark);
        B(valve,0,.054f,.039f,.025f,.14f,.029f,Gold);
        Volume(t,V(0,2.07f,.395f),V(.29f,.122f,.28f));
        Rod(t,0,.019f,.4f,.12f,.012f,Steel);
        fallingWater=Node(t,V(0,2.02f,.394f));
        if(!sprayMesh){
            var v=new List<Vector3>();var uv=new List<Vector2>();var faces=new List<int>();
            for(int i=0;i<48;i++){
                float angle=i*2.4f,d=.112f*Mathf.Sqrt((i+1)/48f);
                var origin=V(d*Mathf.Cos(angle),0,d*Mathf.Sin(angle));
                for(int j=0;j<2;j++){
                    var w=(j==0?Vector3.right:Vector3.forward)*.0021f;
                    int n=v.Count;
                    for(int k=0;k<=1;k++){
                        var p=origin*(1+1.37f*k)-Vector3.up*(2*k);
                        v.Add(p-w);v.Add(p+w);uv.Add(new Vector2(i,k));uv.Add(new Vector2(i,k));
                    }
                    faces.AddRange(new[]{n,n+1,n+3,n+3,n+2,n});
                }
            }
            sprayMesh=new Mesh{name="Shower water",vertices=v.ToArray(),uv=uv.ToArray(),triangles=faces.ToArray()};
            drops=new Material(Resources.Load<Shader>("Spray"));
        }
        fallingWater.gameObject.AddComponent<MeshFilter>().sharedMesh=sprayMesh;
        fallingWater.gameObject.AddComponent<MeshRenderer>().sharedMaterial=drops;
        showerLoop=WaterSound(shower.transform,"shower");
        tapLoop=WaterSound(tap.transform,"tap");
        UpdateBath(0);
    }
    bool IsBath(string id)=>id=="seat"||id=="flush"||id=="spray"||id=="tap";
    void UseBath(string id){
        if(id=="seat"||id=="spray"||id=="tap"){
            bathFixture=id;
            if(atSink){if(!tapOn)Fx("valve");tapOn=true;}
            else if(washing){if(!running)Fx("valve");running=true;}
            else if(!raised){raised=true;Fx("lid");}
            bathPromptFrame=Time.frameCount;
            Show("bath");
        }
        if(id=="flush"&&flushAge>2.25f){flushAge=0;Fx("flush",toilet.transform.position);}
    }
    AudioSource WaterSound(Transform fixture,string id){
        var src=fixture.gameObject.AddComponent<AudioSource>();
        src.playOnAwake=false;src.spatialBlend=.86f;src.minDistance=1.2f;
        src.clip=sounds[id];src.loop=true;
        return src;
    }
    void SetWater(AudioSource src,float flow){
        src.volume=cfg.fx*.0032f*flow;
        if(flow>0&&!src.isPlaying)src.Play();
        else if(flow<=0&&src.isPlaying)src.Stop();
    }
    void UpdateBath(float dt){
        if(!toilet)return;
        if(!shower.gameObject.activeInHierarchy)running=false;
        if(!tap.gameObject.activeInHierarchy)tapOn=false;
        flushAge+=dt;lidOpen=Mathf.MoveTowards(lidOpen,raised?1:0,dt*1.65f);
        lid.localEulerAngles=V(-89*Ease(0,1,lidOpen),0,0);
        toilet.label=raised?"변기 사용하기":"변기 뚜껑 열기";
        float drain=Ease(.1f,1.03f,flushAge)*(1-Ease(1.17f,2.31f,flushAge));
        flushButton.localPosition=V(0,.98f-.017f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(flushAge/.42f)),-.258f);
        waterSurface.localPosition=V(0,.333f-.085f*drain,.08f);
        swirl.gameObject.SetActive(flushAge<2.19f);swirl.localRotation=Quaternion.Euler(0,flushAge*500,0);
        showerFlow=Mathf.MoveTowards(showerFlow,running?1:0,dt*2.5f);tapFlow=Mathf.MoveTowards(tapFlow,tapOn?1:0,dt*5);
        shower.label=running?"씻기":"샤워기 틀기";tap.label=tapOn?"손 씻기":"수도꼭지 틀기";
        valve.localEulerAngles=V(0,0,-105*showerFlow);
        tapLever.localEulerAngles=V(28*tapFlow,0,0);
        tapStream.gameObject.SetActive(tapFlow>.1f);fallingWater.gameObject.SetActive(showerFlow>.02f);
        fallingWater.localScale=V(1,showerFlow,1);
        SetWater(showerLoop,showerFlow);SetWater(tapLoop,tapFlow);
    }
}
