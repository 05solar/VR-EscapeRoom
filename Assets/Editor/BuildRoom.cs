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
 const string Path="Assets/LastSpring.unity";
 [MenuItem("방탈출/Setup")]
 public static void Setup(){
    PlayerSettings.companyName="Studio 946";
    PlayerSettings.productName="방탈출";
    PlayerSettings.defaultScreenWidth=1600;
    PlayerSettings.defaultScreenHeight=900;
    PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
    PlayerSettings.runInBackground=false;
    PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
    var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
    EditorSceneManager.SaveScene(scene,Path);
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Path,true)};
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
   var r=BuildPipeline.BuildPlayer(new[]{Path},folder+"/LastSpring.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Build failed");
   System.IO.File.Copy("Assets/Resources/NoteLicense.txt",folder+"/NoteLicense.txt",true);
   System.IO.File.Copy("Assets/Resources/GamdasalLicense.txt",folder+"/GamdasalLicense.txt",true);
   System.IO.File.Copy("ASSETS.md",folder+"/CREDITS.md",true);
 }
}
