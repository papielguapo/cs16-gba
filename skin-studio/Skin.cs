using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

// Frames contain only graphics. No commands, scripts, or native code are loaded from MDLs.
public sealed class Skin
{
    public static readonly string[] Names = {
        "AK-47","M4A1","Glock 18","USP","Desert Eagle","P228","Dual Elite","Five-SeveN",
        "M3","XM1014","MP5 Navy","TMP","P90","MAC-10","UMP45","Galil","FAMAS","SG 552",
        "AUG","Scout","AWP","G3SG1","SG 550","M249","Cuchillo","Granada HE","Flash",
        "Humo","C4","Escudo con USP","T · Terrorista","CT · Antiterrorista"
    };
    public static readonly string[] Actions = {"Reposo","Ataque","Recarga","Equipar","Inspección"};
    public static readonly string[] Poses = {"En guardia","Caminar","Saltar","Caer"};
    public string Name;
    public ModelFile SourceFile;
    public Gold Model;
    public int Slot, Dx, Dy, Quality = 1;
    public int[] Custom = {-1,-1,-1,-1,-1};
    public double Scale = 1;
    public bool Mirror, Active=true;
    public bool Player { get {return Slot >= 30;} }
    public byte[][][] Encoded;
    public ushort[][] People;
    public int ByteSize;
    public string Config;
    public int Angle;
    public int MuzzleX,MuzzleY;
    public bool Gun {get{return Slot<24||Slot==29;}}
    public int[] Muzzle(byte[] source) {
        if(!Gun)return new[]{0,0};
        if(MuzzleX>0)return new[]{MuzzleX,MuzzleY};
        int x=source[0x23e4f+Slot*2],y=source[0x23e50+Slot*2];
        if(x==0)return new[]{0,0};
        x=(int)Math.Round((Mirror?119:120)+(Mirror?-1:1)*(x-120)*Scale+Dx);
        y=(int)Math.Round(76+(y-76)*Scale+Dy);
        return x<16||x>224||y<16||y>144?new[]{0,0}:new[]{x,y};
    }
    public override string ToString(){return Name+"   /   "+Names[Slot];}
    public Skin(Gold model, int slot, string name) {
        Model=model; Slot=slot; Name=name;
        if(Player) {
            var a=Assembly.GetExecutingAssembly().GetManifestResourceStream(Slot==30?"ak":"m4");
            if(a!=null) using(a) Model.HeldWeapon=new Gold(a);
        }
    }
    int Find(params string[] labels) {
        foreach(string s in labels)
            for(int i=0;i<Model.Labels.Length;i++)
                if(Model.Labels[i].StartsWith(s,StringComparison.OrdinalIgnoreCase))return i;
        return -1;
    }
    int[] PathFor(int a) {
        if(Custom[a]>=0)return new[]{Custom[a]};
        int id=-1;
        if(Player) {
            if(a==0)id=Find(Slot==30?"ref_aim_ak47":"ref_aim_carbine","ref_aim_rifle","ref_aim","aim","idle");
            if(a==1)id=Find("walk","run");
            if(a==2)id=Find("jump","hop","leap");
            if(a==3)id=Find("death1","death","die","headshot","gutshot","crouch_die","dead");
        } else {
            if(a==0)id=Find("idle_unsil","idle","rest");
            if(a==1) {
                if(Slot==24)id=Find("stab","midslash","slash","attack","hit");
                else if(Slot>=25 && Slot<=27) {
                    var q=Find("pullpin","pin");var w=Find("throw","toss");
                    if(q>=0&&w>=0)return new[]{q,w};
                    id=w;
                } else if(Slot==28)id=Find("pressbutton","plant","use");
                else id=Find("shoot_unsil","shoot1_unsil","shoot_right","shoot","fire","attack","shot");
            }
            if(a==2) {
                int start=Find("start_reload"), insert=Find("insert"), end=Find("after_reload");
                if(start>=0&&insert>=0&&end>=0)return new[]{start,insert,end};
                id=Find("reload_unsil","reload","refill","insert");
            }
            if(a==3)id=Find("draw_unsil","draw","deploy","equip","raise");
            if(a==4)id=Find("inspect","lookat","look_at","examine");
        }
        if(a==0)id=Math.Max(0,id);
        return id<0?new int[0]:new[]{id};
    }
    public string Caption(int a) {
        var path=PathFor(a);
        return path.Length==0?"—":String.Join(" + ",path.Select(x=>Model.Labels[x]));
    }
    double Seconds(int i) {return Math.Max(1,Model.Counts[i]-1)/Math.Max(1.0,Model.Fps[i]);}
    public ushort[] Draw(int action,double t,int angle) {
        var path=PathFor(action);
        if(path.Length==0){path=PathFor(0);t=0;}
        if(Player)Model.AimSequence=(action==1||action==2)?PathFor(0)[0]:-1;
        if(action==0)t=0;
        double pos=t*path.Sum(x=>Seconds(x));int seq=path.Last();
        foreach(int s in path){seq=s;if(pos<=Seconds(s))break;pos-=Seconds(s);}
        return Model.Draw(seq,Math.Max(0,Math.Min(1,pos/Seconds(seq))),Player,angle,Mirror,Scale,Dx,Dy);
    }
    public static int Clip(byte[] rom,int slot,int act,int prop) {
        return BitConverter.ToUInt16(rom,0x1759c+24*slot+6*act+2*prop);
    }
    public int Count(byte[] rom,int act) {
        if(Player)return new[]{1,4,2,7}[act];
        if(act==0)return 1;
        var path=PathFor(act);
        if(path.Length==0)return act==4?0:1;
        int maximum=act==4?24:rom==null?64:Clip(rom,Slot,act,1);
        int target=Math.Min(maximum,path.Sum(i=>Model.Counts[i]));
        int cap=new[]{6,15,64}[Quality];
        return Math.Max(1,Math.Min(target,act==1?new[]{4,9,24}[Quality]:cap));
    }
    public double Time(int act,int j,int count) {
        if(Player) {
            if(act==1)return new[]{.18,.43,.68,.93}[j];
            if(act==2)return j==0?.25:.57;
            return act==0?0:j/6.0;
        }
        if(act==1 && Slot>=25 && Slot<=27 && Custom[1]<0 && PathFor(1).Length==2) {
            if(count==4)return new[]{.125,.375,.792,1}[j];
            if(count==9)return new[]{0,.1,.2,.3,.375,.5,.75,.792,1}[j];
        }
        return count<=1?0:(double)j/(act==1?count-1:count);
    }
    public string Signature() {
        return String.Join("|",new object[]{Slot,Scale,Dx,Dy,Quality,Mirror,String.Join(",",Custom)});
    }
    public void Bake(byte[] original, Action<string> progress) {
        var key=Signature();if(key==Config)return;
        Config=null;
        if(Player){
            var people=new ushort[63][];
            for(int a=0;a<4;a++){
                progress(Name+" · "+Poses[a]);
                int n=Count(original,a);
                for(int angle=0;angle<(a==3?1:8);angle++)for(int j=0;j<n;j++){
                    int i=a==3?56+j:a==2?40+angle*2+j:angle*5+(a==0?0:1+j);
                    people[i]=Draw(a,Time(a,j,n),angle);
                    if(a==0 && people[i].Count(c=>c!=65535)<40)
                        throw new InvalidDataException("El jugador queda fuera de cámara. Ajusta la escala, la posición o la pose.");
                }
            }
            People=people;ByteSize=0;
        }else{
            var cache=new Dictionary<string,byte[]>();
            var frames=new byte[5][][];
            for(int a=0;a<5;a++){
                int n=Count(original,a);
                frames[a]=new byte[n][];
                progress(Name+" · "+Actions[a]);
                for(int j=0;j<n;j++){
                    var pix=Draw(a,Time(a,j,n),0);
                    if(a==0&&pix.Count(c=>c!=65535)<60)
                        throw new InvalidDataException("El arma no aparece en reposo. Ajusta la posición o elige otra secuencia.");
                    var b=Pack(pix);
                    var hash=Cart.Hash(b);
                    if(!cache.ContainsKey(hash))cache.Add(hash,b);
                    frames[a][j]=cache[hash];
                }
            }
            Encoded=frames;ByteSize=cache.Values.Sum(p=>p.Length)+32+frames.Sum(p=>p.Length*4);
        }
        Config=key;
    }

    // Same stream consumed by decodepose on the GBA. Frequent colours form the
    // palette. An index of 255 escapes to a verbatim RGB555 word.
    public static byte[] Pack(ushort[] pix) {
        if(pix.Length!=38400)throw new InvalidDataException("Tamaño de fotograma incorrecto.");
        var runs=new List<ushort>();var freq=new Dictionary<ushort,int>();
        var words=new List<ushort>();
        for(int p=0;p<38400;){
            if(pix[p]==65535){p++;continue;}
            int start=p;
            do {
                var c=pix[p++];int k;
                freq.TryGetValue(c,out k);freq[c]=k+1;words.Add(c);
            }while(p%240!=0&&pix[p]!=65535);
            runs.Add((ushort)start);runs.Add((ushort)(p-start));
        }
        var palette=freq.OrderByDescending(e=>e.Value).ThenBy(e=>e.Key).Take(255).Select(e=>e.Key).ToArray();
        using(var s=new MemoryStream())using(var w=new BinaryWriter(s)){
            w.Write((ushort)(runs.Count/2));w.Write((ushort)palette.Length);
            var map=new Dictionary<ushort,byte>();
            foreach(ushort col in palette){map[col]=(byte)map.Count;w.Write(col);}
            foreach(ushort x in runs)w.Write(x);
            int extras=words.Count-palette.Sum(col=>freq[col]);
            w.Write((ushort)extras);
            var bytes=new byte[words.Count];
            for(int i=0;i<bytes.Length;i++){
                byte idx;
                if(!map.TryGetValue(words[i],out idx)){idx=255;w.Write(words[i]);}
                bytes[i]=idx;
            }
            w.Write(bytes);while((s.Length&3)!=0)w.Write((byte)0);
            return s.ToArray();
        }
    }
}
