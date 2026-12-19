using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Each scene owns its level geometry and its own editable entry marker.
// Rig, UI, audio and Run live across switches, including the OpenXR session.
public sealed class RoomStage : MonoBehaviour {
    public enum Id {MainMenu,Home,Alley,EscapeRoom,Ending}
    public Id role;
    public Transform entry;
    public string layout;
    public static string PathFor(Id role)=>"Assets/Scenes/"+role+".unity";
}

public partial class Spring {
    readonly RoomStage[] levels=new RoomStage[5];
    RoomStage activeLevel;
    IEnumerator LoadStages(){
        // Preload only the small entry roots. Build the rooms when they become active.
        foreach(RoomStage.Id id in Enum.GetValues(typeof(RoomStage.Id))){
            var path=RoomStage.PathFor(id);
            var scene=SceneManager.GetSceneByPath(path);
            if(!scene.isLoaded){
                yield return SceneManager.LoadSceneAsync(path,LoadSceneMode.Additive);
                scene=SceneManager.GetSceneByPath(path);
            }
            RoomStage stage=null;
            foreach(var root in scene.GetRootGameObjects())
                if(root.TryGetComponent(out stage))break;
            if(!stage||stage.role!=id||!stage.entry)throw new InvalidOperationException("Invalid stage "+path);
            levels[(int)id]=stage;
            stage.gameObject.SetActive(false);
        }
    }
    RoomStage.Id PhaseStage()=>r.phase switch {
        "menu"=>RoomStage.Id.MainMenu,
        "home" or "news"=>RoomStage.Id.Home,
        "forest" or "abduct"=>RoomStage.Id.Alley,
        "tv" or "play"=>RoomStage.Id.EscapeRoom,
        "end" or "result"=>RoomStage.Id.Ending,
        _=>throw new InvalidOperationException("Unexpected phase "+r.phase)
    };
    void ActivateStage(){
        var next=levels[(int)PhaseStage()];
        if(activeLevel==next)return;
        if(activeLevel)activeLevel.gameObject.SetActive(false);
        var destination=next.gameObject.scene;
        if(SceneManager.GetActiveScene()!=destination)SceneManager.SetActiveScene(destination);
        if(SceneManager.GetActiveScene()!=destination)throw new InvalidOperationException(next.name);
        activeLevel=next;
        next.gameObject.SetActive(true);
        Debug.Log($"[Stage] {next.role} / {r.phase}");
    }
    void StageEntry(){
        var entry=activeLevel.entry;
        Place(entry.position,entry.eulerAngles.y,Mathf.DeltaAngle(0,entry.eulerAngles.x));
    }
    void BuildStage(){
        ActivateStage();
        BuildWorld(activeLevel.layout);
    }
    void BeginTimeoutStage(){
        // Keep the exact room, open doors and player view for the mist shot.
        if(world.parent==levels[(int)RoomStage.Id.Ending].transform)return;
        world.SetParent(null,true);
        ActivateStage();
        SceneManager.MoveGameObjectToScene(world.gameObject,activeLevel.gameObject.scene);
        world.SetParent(activeLevel.transform,true);
    }
}
