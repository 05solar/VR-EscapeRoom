using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Run {
    public const string Noise="!@#$!#@%";
    public static readonly string[] Jobs={"여고생","야구선수","대학생","대학원생"};
    public static readonly string[] Level={"Easy","Normal","Hard","Extreme Hard"};
    public static readonly string[] Names={"","서랍장","새 자명종","기록 금고","찬장","회전륜 보관함","운송함","공구함","기록 서랍","사진장","주방 저울","예약 녹음기"};
    public static readonly string[] Rewards={"","배터리","새 부리 열쇠","현관 열쇠","계단 열쇠","회전륜","띠","쇠발","녹음테이프","방송 엽서","예약표","방송 메모"};
    public static readonly int[] Hp={0,55,0,0,70,85,100,125,0,60,65,0};
    public static readonly int[] Grade={0,1,2,3,1,1,3,2,3,1,2,3};
    public static readonly int[] Max={160,125,90,26};
    static readonly int[,] Cost={{2,3},{6,9},{10,15},{13,20}};
    static readonly int[,] Power={{48,78},{32,52},{20,34},{10,17}};
    static readonly float[] Wait={.6f,1,1.4f,2.2f}, Regen={24,15,10,4};
    public static readonly string[] Answer={"","241","0640","201","312","120","201","102","201","120","","9462110"};
    public static readonly string[][] Symbols={null,null,null,new[]{"잎","새","달"},null,new[]{"□ 네모","△ 세모","○ 원"},new[]{"사선","민무늬","격자"},new[]{"십자","물결","별"},new[]{"발소리","박수","커튼"},new[]{"그네","맨흙","묘목"},null,null};
    public int hero=-1;
    public string phase="home",held="",result="",batRoom="거실";
    public Vector3 pos=new Vector3(2,0,2.65f);
    public float yaw=180,pitch=5,left=1800,lift=-1,wax=-1,energy,since=5,cool;
    public int bowl,weights;
    public string[] digits={"","000","0000","000","000","000","000","000","","012","","9000000"};
    public List<string> flags=new List<string>(),bag=new List<string>(),used=new List<string>();
    [Serializable] public class Drop { public Vector3 p; public string item; }
    [Serializable] public class Damage { public string id; public int amount; }
    public List<Drop> drops=new List<Drop>();
    public List<Damage> damage=new List<Damage>();
    public bool Has(string f)=>flags.Contains(f);
    public bool Mark(string f){if(Has(f))return false;flags.Add(f);return true;}
    public bool Read(int p)=>hero>=0 && Grade[p]<=new[]{3,0,2,3}[hero];
    public bool Done(int p)=>Has("done"+p);
    public bool Ready=>lift>=480 && used.Contains("회전륜")&&used.Contains("띠")&&used.Contains("쇠발");
    public bool Unlocked(int p)=> p==2?used.Contains("배터리")&&used.Contains("태엽축"):p==3?used.Contains("새 부리 열쇠"):p==8?Done(3):p==11?bag.Contains("방송 엽서")&&bag.Contains("예약표"):true;
    public int Weight=>((weights&1)*20)+((weights&2)*15)+((weights&4)!=0?50:0);
    public void Choose(int h){hero=h;energy=Max[h];}
    public void Begin(){
        phase="play";pos=new Vector3(6.27f,0,2.55f);yaw=-90;pitch=5;
    }
    public bool Solve(int p){
        if(Done(p)||!Unlocked(p))return false;
        if(p==10?(bowl!=2 || weights!=5):digits[p]!=Answer[p])return false;
        Mark("done"+p);
        if(p==11)Take(Rewards[p]);
        return true;
    }
    public bool Take(string item){
        if(bag.Contains(item)||used.Contains(item))return false;
        drops.RemoveAll(d=>d.item==item);bag.Add(item);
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
        if(d.amount<hp)return false;
        Mark("broken"+id);if(p>0)Mark("done"+p);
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
                if(r!=null&&r.hero>=0&&r.hero<4&&r.digits?.Length==12)return r;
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
