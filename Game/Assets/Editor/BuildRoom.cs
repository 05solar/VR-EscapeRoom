using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using System;
using System.Linq;

public static class BuildRoom {
 static string[] StagePaths=>Enum.GetValues(typeof(RoomStage.Id)).Cast<RoomStage.Id>().Select(RoomStage.PathFor).ToArray();
 [MenuItem("방탈출/Prepare game scenes")]
 public static void PrepareStages(){
    if(!AssetDatabase.IsValidFolder("Assets/Scenes"))AssetDatabase.CreateFolder("Assets","Scenes");
    var main=RoomStage.PathFor(RoomStage.Id.MainMenu);
    bool migrate=System.IO.File.Exists("Assets/LastSpring.unity")&&!System.IO.File.Exists(main);
    if(migrate){
        string error=AssetDatabase.MoveAsset("Assets/LastSpring.unity",main);
        if(error!="")throw new Exception(error);
    }
    if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
    void Create(RoomStage.Id id,string layout,Vector3 position,float yaw=0,float pitch=0){
        var path=RoomStage.PathFor(id);
        var scene=System.IO.File.Exists(path)?EditorSceneManager.OpenScene(path,OpenSceneMode.Single):
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(scene.GetRootGameObjects().Any(g=>g.GetComponent<RoomStage>()))return;
        var root=new GameObject("Stage · "+id);
        var stage=root.AddComponent<RoomStage>();stage.role=id;stage.layout=layout;
        stage.entry=new GameObject("Entry · "+id).transform;stage.entry.SetParent(root.transform,false);
        stage.entry.SetPositionAndRotation(position,Quaternion.Euler(pitch,yaw,0));
        if(!EditorSceneManager.SaveScene(scene,path))throw new Exception(path);

    }
    Create(RoomStage.Id.MainMenu,"menu",new Vector3(3.49f,1.37f,1.87f),-88,4);
    Create(RoomStage.Id.Home,"home",new Vector3(2,0,2.65f),180,5);
    Create(RoomStage.Id.Alley,"forest",Vector3.zero);
    Create(RoomStage.Id.EscapeRoom,"house",new Vector3(2.43f,1.43f,2.59f),-90,3);
    Create(RoomStage.Id.Ending,"forest",new Vector3(3.1f,1.37f,2.55f),-90,5);
    EditorSceneManager.OpenScene(main,OpenSceneMode.Single);
    EditorBuildSettings.scenes=StagePaths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
    AssetDatabase.SaveAssets();
 }
 [MenuItem("방탈출/Setup")]
 public static void Setup(){
    PlayerSettings.companyName="Studio 946";
    PlayerSettings.productName="방탈출";
    PlayerSettings.defaultScreenWidth=1600;
    PlayerSettings.defaultScreenHeight=900;
    PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
    PlayerSettings.runInBackground=false;
    PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
    PrepareStages();
    var group=BuildTargetGroup.Standalone;
    var per=(XRGeneralSettingsPerBuildTarget)typeof(XRGeneralSettingsPerBuildTarget).GetMethod("GetOrCreate",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);
    if(!per.HasSettingsForBuildTarget(group))per.CreateDefaultSettingsForBuildTarget(group);
    if(!per.HasManagerSettingsForBuildTarget(group))per.CreateDefaultManagerSettingsForBuildTarget(group);
    var g=per.SettingsForBuildTarget(group);
    g.InitManagerOnStart=false;
    var m=per.ManagerSettingsForBuildTarget(group);
    XRPackageMetadataStore.AssignLoader(m,"UnityEngine.XR.OpenXR.OpenXRLoader",group);
    typeof(FeatureHelpers).Assembly.GetType("UnityEditor.XR.OpenXR.OpenXRPackageSettings").GetMethod("GetOrCreateInstance").Invoke(null,null);
    FeatureHelpers.RefreshFeatures(group);
    var xr=OpenXRSettings.GetSettingsForBuildTargetGroup(group);
    xr.latencyOptimization=OpenXRSettings.LatencyOptimization.PrioritizeInputPolling;
    foreach(var f in xr.GetFeatures()) {
       if(new[]{"OculusTouchControllerProfile","ValveIndexControllerProfile","HTCViveControllerProfile","MicrosoftMotionControllerProfile","KHRSimpleControllerProfile"}.Contains(f.GetType().Name)){
          f.enabled=true; Debug.Log("Controller "+f.name); EditorUtility.SetDirty(f);
       }
    }
    foreach(var a in new UnityEngine.Object[]{xr,g,m,per})EditorUtility.SetDirty(a);
    AssetDatabase.SaveAssets();
 }
 [MenuItem("방탈출/Build Windows")]
 public static void Build(){
   EasyImporter.Ensure();
   string folder=Environment.GetCommandLineArgs().Contains("-checkBuild")?"Logs/CheckBuild":"Play";
   var r=BuildPipeline.BuildPlayer(StagePaths,folder+"/LastSpring.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Build failed");
   System.IO.File.Copy("Assets/Resources/NoteLicense.txt",folder+"/NoteLicense.txt",true);
   System.IO.File.Copy("Assets/Resources/GamdasalLicense.txt",folder+"/GamdasalLicense.txt",true);
   System.IO.File.Copy("ASSETS.md",folder+"/CREDITS.md",true);
 }
}
