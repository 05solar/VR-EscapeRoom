using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Run {
    public const int LimitSeconds=15*60;
    public const string Noise="!@#$!#@%";
    public static readonly string[] Jobs={"여고생","야구선수","대학생","대학원생"};
    public static readonly string[] Level={"Easy","Normal","Hard","Extreme Hard"};
    public static readonly string[] Names={"","서랍장","새 자명종","기록 금고","서랍장","서랍장","서랍장","서랍장","기록 서랍","서랍장","주방 저울","예약 녹음기"};
    public static readonly string[] Rewards={"","배터리","새 부리 열쇠","현관 열쇠","계단 열쇠","회전륜","띠","쇠발","녹음테이프","방송 엽서","예약표","방송 메모"};
    public static readonly int[] Hp={0,55,74,148,70,85,100,125,0,60,65,82};
    // The safe and its inner cassette drawer share one physical housing.
    public static readonly string[] Containers={"p1","p2","p3","p4","p5","p6","p7","p9","p10","p11","bedBooks","atticBooks","heat"};
    public int WreckedCount{
        get{int n=0;foreach(var id in Containers)if(Has("broken"+id))n++;return n;}
    }
    // Old saves already contain one broken flag per object. Doors are not furniture.
    public int FurnitureCount{
        get{
            int n=0;
            foreach(string key in flags)
                if(key.StartsWith("broken")&&key!="brokenhall"&&key!="brokenbed"&&key!="brokenbath"&&key!="brokencloset"&&key!="brokenutility")n++;
            return n;
        }
    }
    public int Durability(string id,int baseHp){
        if(hero<=0||baseHp<=0||Array.IndexOf(Containers,id)<0)return baseHp;
        // Even the lightest reward case must outlast the 140 HP sofa for both grips.
        return 164+baseHp/7;
    }
    public bool Demolition=>result!="시간 초과"&&WreckedCount==Containers.Length;
    public static readonly int[] Grade={0,1,2,3,1,1,3,2,3,1,2,3};
    public static readonly int[] Max={160,125,90,26};
    static readonly int[,] Cost={{2,3},{6,9},{10,15},{13,20}};
    static readonly int[,] Power={{48,78},{32,52},{20,34},{10,17}};
    static readonly float[] Wait={.6f,1,1.4f,2.2f}, Regen={24,15,10,4};
    public const string Rehearsal="021201", HeatCode="0201";
    public static readonly string[] Answer={"","3657","0542","21002","2541","21102","20102","10121","201210","12010","","9482325"};
    public static readonly string[][] Symbols={null,null,null,new[]{"잎","새","달"},null,new[]{"□ 네모","△ 세모","○ 원"},new[]{"사선","민무늬","격자"},new[]{"십자","물결","별"},new[]{"발소리","박수","커튼"},new[]{"그네","맨흙","묘목"},null,null};
    public int hero=-1;
    public string phase="home",held="",result="",batRoom="거실";
    public Vector3 pos=new Vector3(2,0,2.65f);
    public float yaw=180,pitch=5,left=LimitSeconds,lift=-1,wax=-1,energy,since=5,cool;
    public int bowl,weights;
    public string[] digits={"","0000","0000","00000","0000","00000","00000","00000","","00000","","9000000"};
    public const int InitialCircuit=69;
    public int circuit=InitialCircuit,filterTurn;
    public string heatInput="";
    public string[] shelfInput={"",""};
    public void UpgradeLocks(){
        if(digits[1].Length==3){
            // Preserve already opened locks, broken furniture, items and the escape timer.
            var defaults=new Run().digits;
            foreach(int id in new[]{1,3,4,5,6,7,8,9})digits[id]=defaults[id];
            flags.RemoveAll(key=>key.StartsWith("shelf/0/")||key.StartsWith("shelf/1/"));
            circuit=InitialCircuit;
        }
        if(heatInput==null)heatInput="";
        if(shelfInput==null||shelfInput.Length!=2)shelfInput=new[]{"",""};
    }
    public List<string> flags=new List<string>(),bag=new List<string>(),used=new List<string>();
    [Serializable] public class Drop { public Vector3 p; public string item; }
    [Serializable] public class Damage { public string id; public int amount; }
    public List<Drop> drops=new List<Drop>();
    public List<Damage> damage=new List<Damage>();
    public bool Has(string f)=>flags.Contains(f);
    public bool Mark(string f){if(Has(f))return false;flags.Add(f);return true;}
    public static readonly int[] Reading={3,0,2,3};
    public static int BatPower(int index)=>Power[index,1];
    public bool Read(int p)=>hero>=0 && Grade[p]<=Reading[hero];
    public bool Done(int p)=>Has("done"+p);
    public bool DriveBuilt=>used.Contains("회전륜")&&used.Contains("띠")&&used.Contains("쇠발");
    public bool Powered=>circuit==511;
    public bool Ready=>lift>=480&&DriveBuilt&&Powered;
    public void SwitchRelay(int cell){
        if(!DriveBuilt||Powered||cell<0||cell>=9)return;
        for(int i=0;i<9;i++)
            if(Math.Abs(cell/3-i/3)+Math.Abs(cell%3-i%3)<=1)circuit^=1<<i;
    }
    public bool HeatStep(int level){
        if(wax>=0||!used.Contains("세라믹 퓨즈")||!used.Contains("초"))return false;
        heatInput+=level;
        if(heatInput.Length<HeatCode.Length)return true;
        bool ok=heatInput==HeatCode;heatInput="";
        if(ok)wax=0;
        return ok;
    }
    public bool RecordMass(){
        if(bowl!=2)return false;
        if(!Has("mass/A")){
            if(Weight!=80)return false;
            Mark("mass/A");return true;
        }
        return Weight==70;
    }
    public bool Unlocked(int p)=> p==2?used.Contains("배터리")&&used.Contains("태엽축")&&used.Contains("황동 분침"):p==3?used.Contains("새 부리 열쇠"):p==8?Done(3):p==11?bag.Contains("방송 엽서")&&bag.Contains("예약표"):true;
    public int Weight=>((weights&1)*20)+((weights&2)*15)+((weights&4)!=0?50:0);
    public void Choose(int h){hero=h;energy=Max[h];}
    public void Begin(){
        phase="play";pos=new Vector3(6.27f,0,2.55f);yaw=-90;pitch=5;
    }
    public bool Solve(int p){
        if(Done(p)||!Unlocked(p))return false;
        if(p==10?(bowl!=2||!Has("mass/A")||Weight!=70):digits[p]!=Answer[p])return false;
        if(p==11&&(!Has("read/방송 엽서")||!Has("read/예약표")))return false;
        Mark("done"+p);
        if(p==3)RecoverFrontKey();
        if(p==11)Take(Rewards[p]);
        return true;
    }
    public bool RecoverFrontKey(){
        string key=Rewards[3];
        return Done(3)&&!Has("brokenp3")&&!Has("front")&&!drops.Exists(d=>d.item==key)&&Take(key);
    }
    public bool Take(string item){
        if(bag.Contains(item)||used.Contains(item))return false;
        drops.RemoveAll(d=>d.item==item);bag.Add(item);
        if(item==Rewards[11])Mark("done11");
        if(item=="야구방망이")held=item;
        return true;
    }
    public bool Fit(string item){
        if(!bag.Remove(item))return false;
        if(held==item)held="";
        used.Add(item);return true;
    }
    public int Swing(bool two){
        int b=two?1:0;
        if(cool>0||held!="야구방망이"||energy<Cost[hero,b])return 0;
        energy-=Cost[hero,b];cool=two?.85f:.55f;since=0;
        return Power[hero,b];
    }
    public int Wound(string id)=>damage.Find(d=>d.id==id)?.amount??0;
    public bool Hit(string id,int hp,int value,int p=0){
        if(hp<=0||value<=0||Has("broken"+id))return false;
        var d=damage.Find(a=>a.id==id);
        if(d==null)damage.Add(d=new Damage{id=id});
        d.amount+=value;
        if(d.amount<Durability(id,hp))return false;
        Mark("broken"+id);
        if(p>0&&p!=11)Mark("done"+p);
        if(p==3)Mark("done8");
        if(id=="bedBooks")Mark("shelf/0");
        if(id=="atticBooks")Mark("shelf/1");
        if(id=="heat")wax=3;
        return true;
    }
    public void Tick(float dt,bool recover=true){
        if(phase!="play")return;
        left=Mathf.Max(0,left-dt);
        if(left==0){Finish("시간 초과");return;}
        if(lift>=0)lift=Mathf.Min(480,lift+dt);
        if(wax>=0)wax=Mathf.Min(3,wax+dt);
        cool=Mathf.Max(0,cool-dt);
        if(!recover)return;
        since+=dt;
        energy=Mathf.Min(Max[hero],energy+Mathf.Clamp(since-Wait[hero],0,dt)*Regen[hero]);
    }
    public void Finish(string way){
        if(phase!="play")return;
        result=left<=0?"시간 초과":way;phase="end";
    }
    public static string Clock(float t){int n=Mathf.Max(0,Mathf.CeilToInt(t));return $"{n/60:00}:{n%60:00}";}
    public static string FileName=>Path.Combine(Application.persistentDataPath,"spring.json");
    public static Run Load(string slot=null){
        slot=slot??FileName;
        foreach(string path in new[]{slot,slot+".bak"}){
            try{if(File.Exists(path)){
                var r=JsonUtility.FromJson<Run>(File.ReadAllText(path));
                if(r!=null&&r.hero>=0&&r.hero<4&&r.digits?.Length==12){
                    // Keep shorter remaining times and progress when upgrading 30-minute saves.
                    r.left=Mathf.Clamp(r.left,0,LimitSeconds);
                    return r;
                }
            }}catch(Exception e){Debug.LogWarning(e.Message);}
        }
        return null;
    }
    public void Save(string slot=null){
        if(hero<0)return;
        try{
            var path=slot??FileName;
            File.WriteAllText(path+".tmp",JsonUtility.ToJson(this));
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
        }catch(Exception e){Debug.LogError(e);}
    }
}
