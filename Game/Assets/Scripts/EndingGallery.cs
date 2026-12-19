using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Spring {
    const int FilmsPerPage=5;
    bool replayingEnding;
    int galleryPage;
    EndingHistory history;

    // Each clip uses the original cutscene and a private copy of its world state.
    // Only the arrest sequence has two different exits under the same title.
    static string FilmTitle(Run run){
        if(run.result=="시간 초과")return "배드 엔딩";
        if(run.Demolition)return "파괴왕";
        if(run.bag.Contains(TapeName)||run.Done(11))return "범인 검거";
        return run.result=="지하 운반문"?"지하 탈출":"현관 탈출";
    }
    static bool SameFilm(Run a,Run b){
        if(a.hero!=b.hero)return false;
        string title=FilmTitle(a);
        return title==FilmTitle(b)&&(title!="범인 검거"||a.result==b.result);
    }
    [Serializable]
    sealed class EndingHistory {
        public List<Run> films=new List<Run>();
        public static string FileName=>Path.Combine(Application.persistentDataPath,"endings.json");
        static bool Valid(Run run)=>run!=null&&(run.phase=="result"||run.phase=="end")&&
            run.hero>=0&&run.hero<Run.Jobs.Length&&run.digits?.Length==Run.Answer.Length&&
            run.flags!=null&&!run.flags.Contains(null)&&run.bag!=null&&
            (run.result=="시간 초과"||run.result=="현관"||run.result=="지하 운반문");
        public static Run Copy(Run run)=>JsonUtility.FromJson<Run>(JsonUtility.ToJson(run));
        public bool Record(Run run,bool import=false){
            if(!Valid(run))return false;
            int old=films.FindIndex(f=>SameFilm(f,run));
            if(old>=0){
                if(import)return false;
                films.RemoveAt(old);
            }
            films.Insert(0,Copy(run));
            return true;
        }
        public static EndingHistory Read(string path){
            foreach(var file in new[]{path,path+".bak"}){
                if(!File.Exists(file))continue;
                try{
                    var data=JsonUtility.FromJson<EndingHistory>(File.ReadAllText(file));
                    if(data?.films!=null&&data.films.TrueForAll(Valid))return data;
                }catch(Exception e){Debug.LogWarning(e.Message);}
            }
            return new EndingHistory();
        }
        public void Write(string path){
            try{
                File.WriteAllText(path+".tmp",JsonUtility.ToJson(this));
                if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
                else File.Move(path+".tmp",path);
            }catch(Exception e){Debug.LogError("엔딩 기록 저장 실패 "+e.Message);}
        }
        public void Import(string slot){
            Record(Run.Load(slot),true);
            Record(Run.Load(slot+".bak"),true);
        }
    }
    void LoadEndings(){
        if(history!=null)return;
        if(testing){history=new EndingHistory();return;}
        history=EndingHistory.Read(EndingHistory.FileName);
        int before=history.films.Count;
        history.Import(Path.Combine(Application.persistentDataPath,"..","마지막 태엽","spring.json"));
        history.Import(Run.FileName);
        if(before!=history.films.Count)history.Write(EndingHistory.FileName);
    }
    void OpenGallery(){
        galleryPage=0;Show("endings");
    }
    void ReplayEnding(Run film){
        replayingEnding=true;
        r=EndingHistory.Copy(film);
        r.UpgradeLocks();r.phase="end";
        if(r.result=="시간 초과"){ActivateStage();BuildWorld("house");}
        End();
    }
    void ReturnToGallery(){
        Main();Show("endings");
    }
    void Gallery(){
        int count=history.films.Count;
        int pages=Mathf.Max(1,(count+FilmsPerPage-1)/FilmsPerPage);
        if(Input.GetKeyDown(KeyCode.LeftArrow))galleryPage--;
        if(Input.GetKeyDown(KeyCode.RightArrow))galleryPage++;
        galleryPage=Mathf.Clamp(galleryPage,0,pages-1);
        Card("엔딩 다시보기");
        Label("감상 가능한 영상  "+count+"편",904,171,255,61,21,Muted,true);
        if(count==0){
            Center("아직 도달한 엔딩이 없습니다.",373,31);
            Center("엔딩을 보면 이곳에서 다시 감상할 수 있습니다.",445,22,Muted);
        }
        for(int row=0;row<FilmsPerPage;row++){
            int index=galleryPage*FilmsPerPage+row;
            if(index>=count)break;
            var film=history.films[index];
            string title=FilmTitle(film);
            float y=265+row*74;
            Btn("",344,y,909,66,()=>ReplayEnding(film));
            Label((index+1).ToString("00"),366,y,52,66,20,Muted);
            Label(title,428,y,241,66,27);
            Label(Run.Jobs[film.hero],685,y,148,66,22);
            if(title=="범인 검거")Label(film.result,852,y,145,66,21,Muted);
            Label(Run.Clock(FilmLength(film)),1005,y,92,66,20,Muted,true);
            Label("▶  재생",1110,y,123,66,23,"c1e3d2",true);
        }
        if(pages>1){
            if(galleryPage>0)Btn("이전",344,652,130,58,()=>{galleryPage--;uiFocus=-1;});
            Label((galleryPage+1)+"  /  "+pages,480,652,134,58,22,Muted,true);
            if(galleryPage+1<pages)Btn("다음",623,652,130,58,()=>{galleryPage++;uiFocus=-1;});
        }
        Btn("메인으로",1043,652,210,58,()=>Show(""));
    }
}
