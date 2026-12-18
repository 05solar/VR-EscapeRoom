using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only workshop. Every part remains a separate, editable Unity Cube.
public static class CubeDresser {
    const string Folder="Assets/Workshop";
    const string Prefab="Assets/Resources/BlockDresser.prefab";
    [MenuItem("Last Spring/Rebuild cube dresser")]
    public static void Build(){
        if(!Application.isBatchMode&&!EditorUtility.DisplayDialog("Cube dresser","Replace the workshop scene, prefab and captures?","Rebuild","Cancel"))return;
        Directory.CreateDirectory(Folder);
        Directory.CreateDirectory("Docs/Dresser");
        AssetDatabase.Refresh();
        if(Application.isBatchMode)EditorSceneManager.OpenScene("Assets/LastSpring.unity");
        else if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var previous=SceneManager.GetActiveScene();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        Material Finish(string name,string html){
            string path=Folder+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){
                m=new Material(Shader.Find("Standard"));
                ColorUtility.TryParseHtmlString("#"+html,out var color);
                m.color=color;m.SetFloat("_Glossiness",.11f);AssetDatabase.CreateAsset(m,path);
            }
            return m;
        }
        var walnut=Finish("Frame","895137");
        var pine=Finish("Face","D59962");
        var dark=Finish("Handle","553A30");
        var root=new GameObject("BlockDresser");
        var cam=new GameObject("Workshop Camera").AddComponent<Camera>();
        cam.transform.position=new Vector3(1.53f,1.51f,2.89f);
        cam.transform.LookAt(new Vector3(0,.51f,.015f));
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.16f,.205f,.25f);
        cam.orthographic=true;cam.orthographicSize=.87f;cam.allowHDR=false;
        void Illuminate(string name,Vector3 angle,float intensity){
            var light=new GameObject(name).AddComponent<Light>();light.type=LightType.Directional;
            light.transform.eulerAngles=angle;light.intensity=intensity;
        }
        Illuminate("Key",new Vector3(44,146,0),1.22f);
        Illuminate("Fill",new Vector3(27,-62,0),.56f);
        var rt=RenderTexture.GetTemporary(1152,864,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;
        var image=new Texture2D(1152,864,TextureFormat.RGB24,false);
        int n=0;
        void Block(string name,float x,float y,float z,float w,float h,float d,Material material,float tilt=0){
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name=(++n).ToString("00")+" "+name;
            var t=cube.transform;
            t.SetParent(root.transform,false);t.localPosition=new Vector3(x,y,z);
            t.localScale=new Vector3(w,h,d);t.localEulerAngles=new Vector3(0,0,tilt);
            cube.GetComponent<Renderer>().sharedMaterial=material;
            // Capture the live Unity editor scene immediately after this cube is added.
            cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();
            File.WriteAllBytes($"Docs/Dresser/{n:00}.png",image.EncodeToPNG());
            Debug.Log("Dresser cube "+cube.name+" at "+t.localPosition+" size "+t.localScale);
        }
        Block("Base",0,.065f,0,1.17f,.13f,.56f,walnut);
        Block("Left",-.51f,.55f,0,.09f,.84f,.52f,walnut);
        Block("Right",.51f,.55f,0,.09f,.84f,.52f,walnut);
        Block("Back",0,.55f,-.232f,.93f,.84f,.056f,dark);
        Block("Shelf low",0,.4f,.018f,.93f,.035f,.44f,walnut);
        Block("Shelf high",0,.685f,.018f,.93f,.035f,.44f,walnut);
        Block("Top",.012f,1.026f,0,1.22f,.112f,.62f,walnut);
        Block("Drawer low",0,.256f,.044f,.90f,.228f,.46f,pine);
        Block("Drawer middle",.005f,.543f,.067f,.90f,.229f,.46f,pine,-.65f);
        Block("Drawer high",-.005f,.834f,.047f,.90f,.232f,.46f,pine,.45f);
        Block("Pull low",.018f,.258f,.313f,.218f,.061f,.085f,dark);
        Block("Pull middle",-.021f,.538f,.335f,.218f,.061f,.085f,dark,-2);
        Block("Pull high",.008f,.839f,.316f,.218f,.061f,.085f,dark,1);
        cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(image);
        PrefabUtility.SaveAsPrefabAssetAndConnect(root,Prefab,InteractionMode.AutomatedAction);
        EditorSceneManager.SaveScene(scene,Folder+"/BlockDresser.unity");
        SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);
        AssetDatabase.SaveAssets();Debug.Log("DRESSER WORKSHOP COMPLETE "+n);
    }
}
