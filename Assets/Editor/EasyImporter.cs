using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class EasyImporter {
 const string Folder="Assets/Easy/";
 const string Prefab="Assets/Resources/Easy.prefab";
 static T Save<T>(T obj,string path) where T:UnityEngine.Object {
    var old=AssetDatabase.LoadAssetAtPath<T>(path);
    if(!old){AssetDatabase.CreateAsset(obj,path);return obj;}
    EditorUtility.CopySerialized(obj,old);EditorUtility.SetDirty(old);
    UnityEngine.Object.DestroyImmediate(obj);return old;
 }
 public static void Ensure(){
    if(!File.Exists(Prefab)||File.GetLastWriteTimeUtc("Characters/Easy/Easy.skin")>File.GetLastWriteTimeUtc(Prefab))Import();
 }
 [MenuItem("Last Spring/Import Easy outfit")]
 public static void Import(){
    if(!AssetDatabase.IsValidFolder("Assets/Easy"))AssetDatabase.CreateFolder("Assets","Easy");
    using var f=new BinaryReader(File.OpenRead("Characters/Easy/Easy.skin"));
    string Text()=>Encoding.UTF8.GetString(f.ReadBytes(f.ReadInt32()));
    float F()=>f.ReadSingle();int I()=>f.ReadInt32();
    int count=I(),parts=I();
    var root=new GameObject("Easy");
    var rig=root.AddComponent<EasyRig>();
    var bones=new Transform[count];var bind=new Matrix4x4[count];
    for(int i=0;i<count;i++){
        var t=bones[i]=new GameObject(Text()).transform;int parent=I();
        t.SetParent(parent<0?root.transform:bones[parent],false);
        t.position=new Vector3(F(),F(),F());bind[i]=t.worldToLocalMatrix;
    }
    rig.joints=bones;rig.origin=bones[0].localPosition;
    var materials=new Dictionary<string,Material>();
    for(int p=0;p<parts;p++){
        string name=Text(),key=Text(),hex=Text();
        if(!materials.TryGetValue(key,out var mat)){
            mat=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/House.shader")){name=key};
            ColorUtility.TryParseHtmlString("#"+hex,out var color);mat.color=color;
            mat.SetFloat("_Role",key=="Hair"?-2:-1);
            if(key=="Flannel"||key=="Wool"||key=="Roots"||key=="Hair")mat.SetFloat("_CullMode",0);
            if(key=="Hair"||key=="Sneaker"){
                string tex=key=="Hair"?"schoolgirl-in-uniform":"man-in-varsity-jacket";
                mat.SetFloat("_Map",2);mat.color=key=="Hair"?new Color(.61f,.58f,.55f):Color.white;
                foreach(var k in new[]{"_Base","_Bump","_Mask"}){
                    string suffix=k=="_Base"?"Diffuse":k=="_Bump"?"nor_gl":"arm";
                    mat.SetTexture(k,AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Art/"+tex+"_"+suffix+".jpg"));
                }
            }
            if(key=="Knit"||key=="Rib"||key=="Flannel"||key=="Wool")mat.SetFloat("_Kind",5);
            materials[key]=mat=Save(mat,Folder+key+".mat");
        }
        int nv=I(),nt=I();var v=new Vector3[nv];var uv=new Vector2[nv];var weights=new BoneWeight[nv];
        for(int j=0;j<nv;j++){
            v[j]=new Vector3(F(),F(),F());uv[j]=new Vector2(F(),F());
            weights[j]=new BoneWeight{boneIndex0=I(),boneIndex1=I(),boneIndex2=I(),boneIndex3=I(),weight0=F(),weight1=F(),weight2=F(),weight3=F()};
        }
        int[] tri=new int[nt*3];for(int j=0;j<tri.Length;j++)tri[j]=I();
        var mesh=new Mesh{name=name,vertices=v,uv=uv,triangles=tri,bindposes=bind,boneWeights=weights};
        if(I()==1){
            var delta=new Vector3[nv];
            for(int j=0;j<nv;j++)delta[j]=new Vector3(F(),F(),F());
            mesh.AddBlendShapeFrame("Seated",100,delta,null,null);
        }
        mesh.SetUVs(1,v.ToList());mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
        var obj=new GameObject(name);obj.transform.SetParent(root.transform,false);
        var renderer=obj.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMesh=Save(mesh,Folder+name+".asset");renderer.sharedMaterial=mat;
        renderer.bones=bones;renderer.rootBone=bones[0];renderer.updateWhenOffscreen=true;
        renderer.localBounds=new Bounds(Vector3.zero,new Vector3(2.6f,2.6f,2.6f));
    }
    AssetDatabase.SaveAssets();
    PrefabUtility.SaveAsPrefabAsset(root,Prefab);UnityEngine.Object.DestroyImmediate(root);
    Debug.Log($"EASY PREFAB {count} bones, {parts} skinned pieces");
 }
}
