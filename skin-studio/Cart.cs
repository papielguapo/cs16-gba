using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Reflection;
using System.Text;

public sealed class Cart
{
    const int Base=0x8000000, Start=0x181e90, Table=0xc22c80, Header=484, End=0xcc16d0;
    public const string Fingerprint="dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37";
    public readonly byte[] Source;
    public readonly string FileName;
    public int CacheCount, Free;
    int offsets,bounds,fallmeta,fallframes,blocks;
    static int U(byte[] b,int p){return BitConverter.ToUInt16(b,p);}
    static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
    static void W(byte[] b,int p,int x){b[p]=(byte)x;b[p+1]=(byte)(x>>8);}
    static void D(byte[] b,int p,int x){W(b,p,x);W(b,p+2,x>>16);}
    static void Check(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
    public static string Hash(byte[] data){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
    }
    public Cart(string file){
        FileName=Path.GetFullPath(file);
        using(var s=File.OpenRead(FileName))using(var r=new BinaryReader(s)){
            Check(s.Length==33554432,"Select an original 32 MiB Link4 ROM.");
            Source=r.ReadBytes(33554432);
        }
        if(Hash(Source)=="9d097d808212bd06f14e09c5d2d51c512bc88582a2482edb0a874601b111d83d"){
            var original=Engine(true);
            Buffer.BlockCopy(original,0,Source,0,Source.Length);
        }
        Check(Hash(Source)==Fingerprint,"Select CS16-GBA.gba (World or original Link4) without modifications.");
    }
    byte[] Engine(bool reverse=false){
        var b=(byte[])Source.Clone();
        using(var f=Assembly.GetExecutingAssembly().GetManifestResourceStream("engine"))
        using(var zip=new GZipStream(f,CompressionMode.Decompress))
        using(var r=new BinaryReader(zip)){
            Check(r.ReadInt32()==0x314d5343,"Unsupported engine.");
            offsets=r.ReadInt32();bounds=r.ReadInt32();fallmeta=r.ReadInt32();
            fallframes=r.ReadInt32();r.ReadInt32();blocks=r.ReadInt32();
            for(int i=0;i<3;i++){
                int a=r.ReadInt32(),n=r.ReadInt32();
                var diff=r.ReadBytes(n);
                for(int j=0;j<n;j++)b[a+j]^=diff[j];
            }
            if(!reverse)using(var sha=SHA256.Create())Check(sha.ComputeHash(b).SequenceEqual(r.ReadBytes(32)),"Damaged engine data.");
        }
        return b;
    }
    static int Original(int i,byte[] b){return Start+I(b,0x17884+4*i);}
    static int Size(byte[] b,int a){
        int n=U(b,a),p=a+4+2*U(b,a+2);
        int e=p+4*n,size=e+2+U(b,e)*2-a;
        for(int i=0;i<n;i++)size+=U(b,p+4*i+2);
        return (size+3)&~3;
    }
    public ushort[] Stock(int slot,int action,double t,int angle){
        if(slot>=30){
            int team=slot-30;
            int k=action==2?80+(team*8+angle)*2+Math.Min(1,(int)(t*2)):
                (team*8+angle)*5+(action==1?1+Math.Min(3,(int)(t*4)):0);
            int a=k>=80?0xd550b0+6144*(k-80):0xd1740+6144*k;
            var img=new ushort[3072];
            for(int i=0;i<3072;i++){int c=U(Source,a+i*2);img[i]=(ushort)(c==0?65535:c&32767);}
            return img;
        }
        int act=action>3?3:action;
        int n=Skin.Clip(Source,slot,act,1);
        int idx=Skin.Clip(Source,slot,act,0)+Math.Min(n-1,(int)(t*n));
        return Unpack(Source,Original(idx,Source));
    }
    public static ushort[] Unpack(byte[] b,int start){
        int n=U(b,start),pal=start+4,nc=U(b,start+2),run=pal+2*nc;
        int extra=run+n*4+2,idx=extra+U(b,extra-2)*2,end=idx;
        var pixels=Enumerable.Repeat((ushort)65535,38400).ToArray();
        for(int i=0;i<n;i++,run+=4){
            int p=U(b,run),w=U(b,run+2);
            Check(p+w<=38400 && p%240+w<=240,"Weapon row outside frame.");
            for(int j=0;j<w;j++){
                int x=b[idx++];
                if(x==255){pixels[p++]=(ushort)U(b,extra);extra+=2;}
                else{Check(x<nc,"Invalid color index.");pixels[p++]=(ushort)U(b,pal+x*2);}
            }
        }
        Check(extra==end,"Incomplete palette.");
        return pixels;
    }
    // Both arenas are four-byte aligned. The 484-byte directory in the middle
    // stays at its original address so the game can read it without relocation.
    sealed class Arena {
        int a=Start,b=Table+Header;
        public int Available {get{return Table-a+End-b;}}
        public int Allocate(int n,bool optional=false) {
            if(n<0||(n&3)!=0)throw new InvalidDataException("Invalid alignment.");
            if(a+n<=Table){int p=a;a+=n;return p;}
            if(b+n<=End){int p=b;b+=n;return p;}
            if(optional)return -1;
            throw new InvalidDataException("Over 32 MiB. Expand space, reduce sampling or remove a model.");
        }
    }
    int[] Remap(bool compact){
        var index=Enumerable.Range(0,1728).ToArray();
        if(compact)for(int w=0;w<30;w++)for(int a=2;a<=3;a++){
            int first=Skin.Clip(Source,w,a,0),n=Skin.Clip(Source,w,a,1);
            if(n<9)continue;
            for(int j=1;j<n-1;j+=2)index[first+j]=first+j-1;
        }
        return index;
    }
    public int Capacity(bool compact){
        return End-Start-Header-Remap(compact).Select(i=>Original(i,Source)).Distinct().Sum(a=>Size(Source,a));
    }
    static int RawSize(byte[] b,int a){
        int k=a;
        while(U(b,k)!=65535){int n=U(b,k+2)+(U(b,k)&1);k+=4+2*((n+1)&~1);}
        return k+4-a;
    }
    public byte[] Build(List<Skin> items,bool compact,Action<string> progress,byte[] spray=null){
        Check(items.Count>0||spray!=null,"Import at least one skin.");
        foreach(var group in items.GroupBy(s=>s.Slot)){
            Check(group.Key>=0&&group.Key<32&&group.Count()<=15,"Up to 15 variants per slot.");
            Check(group.Count(s=>s.Active)==1,"Choose a default for "+Skin.Names[group.Key]+".");
        }
        foreach(var s in items.Where(s=>!s.Player||s.Active))s.Bake(Source,progress);
        int used=items.Sum(s=>s.ByteSize),cap=Capacity(compact);
        Check(used<=cap,"Short by "+((used-cap+1023)/1024)+" KiB. "+(compact?"Reduce sampling or remove a model.":"Expand space or reduce sampling."));
        progress("Packing weapons");
        var b=Engine();
        Array.Clear(b,Start,End-Start);
        var bank=new Arena();var packed=new Dictionary<int,int>();
        var remap=Remap(compact);
        foreach(int i in remap.Select(x=>Original(x,Source)).Distinct().OrderByDescending(a=>Size(Source,a))){
            var length=Size(Source,i);var p=bank.Allocate(length);
            Buffer.BlockCopy(Source,i,b,p,length);packed[i]=p;
        }
        for(int j=0;j<remap.Length;j++){
            D(b,offsets+4*j,packed[Original(remap[j],Source)]-Start);
            Buffer.BlockCopy(Source,0x1a4c2+remap[j]*10,b,blocks+j*10,10);
        }
        foreach(var g in items.Where(x=>!x.Player).GroupBy(x=>x.Slot)){
            var set=g.ToList();
            int p=Table+8*g.Key,dir=bank.Allocate(4*set.Count);
            b[p]=(byte)set.Count;b[p+1]=(byte)(set.FindIndex(x=>x.Active)+1);D(b,p+4,Base+dir);
            for(int j=0;j<set.Count;j++){
                var s=set[j];var flat=s.Encoded.SelectMany(x=>x).ToArray();
                int head=bank.Allocate(28+flat.Length*4);
                D(b,dir+4*j,Base+head);
                var name=Encoding.ASCII.GetBytes(new string(s.Name.Where(c=>c>=32&&c<=126).Take(15).ToArray()));
                Check(name.Length>0,"Enter a valid name for "+Skin.Names[s.Slot]+".");
                Buffer.BlockCopy(name,0,b,head,name.Length);
                var muzzle=s.Muzzle(Source);
                b[head+26]=(byte)muzzle[0];b[head+27]=(byte)muzzle[1];
                for(int a=0;a<5;a++)W(b,head+16+2*a,s.Encoded[a].Length);
                var poses=new Dictionary<byte[],int>();
                foreach(var data in flat.Distinct().OrderByDescending(d=>d.Length)){
                    int address=bank.Allocate(data.Length);
                    Buffer.BlockCopy(data,0,b,address,data.Length);
                    poses.Add(data,address);
                }
                for(int f=0;f<flat.Length;f++)D(b,head+28+f*4,Base+poses[flat[f]]);
            }
        }
        Free=bank.Available;CacheCount=0;
        // Restore the fast path for the most common loadouts first.
        foreach(int w in Enumerable.Range(0,30))foreach(int i in new[]{w,30+w}){
            int old=I(Source,Table+i*4);if(old==0)continue;
            int n=RawSize(Source,Table+old),pos=bank.Allocate(n,true);if(pos<0)continue;
            Buffer.BlockCopy(Source,Table+old,b,pos,n);D(b,Table+244+i*4,Base+pos);CacheCount++;
        }
        foreach(Skin s in items.Where(x=>x.Player&&x.Active))WritePlayer(b,s);
        progress("Verifying 32 MiB ROM");
        using(var sha=SHA256.Create())Buffer.BlockCopy(sha.ComputeHash(b),0,b,Table+240,4);
        Check(b.Take(192).SequenceEqual(Source.Take(192))&&b.Length==33554432,"GBA header changed.");
        for(int i=0;i<1728;i++){
            int p=I(b,offsets+4*i)+Start;
            Check(p==packed[Original(remap[i],Source)]&&Size(b,p)==Size(Source,Original(remap[i],Source)),"Invalid animation pointer.");
        }
        foreach(var g in items.Where(x=>!x.Player).GroupBy(x=>x.Slot)){
            int dir=I(b,Table+8*g.Key+4)-Base,ix=0;
            foreach(var s in g){
                int head=I(b,dir+ix++*4)-Base,k=0;
                foreach(var data in s.Encoded.SelectMany(e=>e)){
                    int a=I(b,head+28+4*k++)-Base;
                    Check(a>=Start&&a+data.Length<=End&&Size(b,a)==data.Length,"Could not verify an animation.");
                    Unpack(b,a);
                }
            }
        }
        if(spray!=null){
            Check(spray.Length==2048,"Invalid spray.");
            Buffer.BlockCopy(spray,0,b,0x1fff000,2048);
        }
        return b;
    }
    static int Delta(int a,int b){
        int r=(a&31)-(b&31),g=((a>>5)&31)-((b>>5)&31),z=((a>>10)&31)-((b>>10)&31);
        return r*r+2*g*g+z*z;
    }
    void WritePlayer(byte[] b,Skin s){
        int team=s.Slot-30;
        for(int i=0;i<56;i++){
            int f=i<40?team*40+i:80+team*16+i-40;
            int p=f<80?0xd1740+6144*f:0xd550b0+6144*(f-80);
            var pix=s.People[i];
            for(int y=0;y<64;y++){
                int lo=48,hi=0;
                for(int x=0;x<48;x++){
                    int j=y*48+x,v=pix[j];
                    if(v!=65535){lo=Math.Min(lo,x);hi=x+1;}
                    W(b,p+j*2,v==65535?0:32768|v);
                }
                W(b,bounds+2*(f*64+y),hi==0?0:lo+256*hi);
            }
        }
        for(int i=0;i<7;i++){
            int m=fallmeta+(team*7+i)*10,a=fallframes+U(b,m);
            int w=U(b,m+6)-U(b,m+2),h=U(b,m+8)-U(b,m+4);
            var pix=s.People[56+i];
            var ids=Enumerable.Range(0,3072).Where(j=>pix[j]!=65535).ToArray();
            if(ids.Length<10)continue;
            int x0=ids.Min(j=>j%48),y0=ids.Min(j=>j/48),tw=ids.Max(j=>j%48)+1-x0,th=ids.Max(j=>j/48)+1-y0;
            var pal=ids.GroupBy(j=>pix[j]).OrderByDescending(g=>g.Count()).Take(15).Select(g=>(int)g.Key).ToArray();
            for(int j=0;j<pal.Length;j++)W(b,a+2+2*j,pal[j]);
            Array.Clear(b,a+32,(w*h+1)/2);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int v=pix[(y0+y*th/h)*48+x0+x*tw/w];if(v==65535)continue;
                int best=0;for(int z=1;z<pal.Length;z++)if(Delta(v,pal[z])<Delta(v,pal[best]))best=z;
                int k=y*w+x;b[a+32+k/2]|=(byte)((best+1)<<((k&1)*4));
            }
        }
    }
    public static void SaveNew(string path,byte[] rom){
        if(!path.EndsWith(".gba",StringComparison.OrdinalIgnoreCase))throw new IOException("Use the .gba extension.");
        if(File.Exists(path))throw new IOException("File already exists. Choose another name.");
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var s=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){s.Write(rom,0,rom.Length);s.Flush(true);}
            Check(Hash(File.ReadAllBytes(tmp))==Hash(rom),"Saved file verification failed.");
            File.Move(tmp,path);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}
