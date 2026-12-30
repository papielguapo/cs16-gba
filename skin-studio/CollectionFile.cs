using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// A local project is a bounded ZIP of the actual models, plus a fixed-size
// manifest. No absolute paths, executable serialization, or extraction.
public static class CollectionFile {
    static void Check(bool valid){
        if(!valid)throw new InvalidDataException("Pack incompleto o incompatible. Usa un .cspack creado con Skin Studio.");
    }
    static string Key(int id){return "model"+id.ToString("D2");}
    static void Write(ZipArchive z,string name,byte[] bytes){
        using(var s=z.CreateEntry(name,CompressionLevel.Fastest).Open())s.Write(bytes,0,bytes.Length);
    }
    public static void Save(string path,List<Skin> items,bool expand){
        Check(items.Count>0&&items.Count<=64);
        if(!path.EndsWith(".cspack",StringComparison.OrdinalIgnoreCase)||File.Exists(path))
            throw new IOException("Elige un nombre nuevo con extensión .cspack.");
        if(items.Any(s=>s.SourceFile==null||s.Name.Length==0))throw new InvalidDataException("Revisa los nombres de las skins.");
        using(var file=new MemoryStream()){
            using(var z=new ZipArchive(file,ZipArchiveMode.Create,true))
            using(var m=new MemoryStream())
            using(var w=new BinaryWriter(m)){
                w.Write(0x314b5053);w.Write(expand);w.Write((byte)items.Count);
                for(int i=0;i<items.Count;i++){
                    var s=items[i];string key=Key(i);
                    Write(z,key+".mdl",s.SourceFile.Bytes);
                    if(s.SourceFile.Textures!=null)Write(z,key+"T.mdl",s.SourceFile.Textures);
                    w.Write((byte)s.Slot);w.Write(s.Active);w.Write(s.Mirror);w.Write((byte)s.Quality);
                    w.Write((short)s.Dx);w.Write((short)s.Dy);w.Write((byte)Math.Round(s.Scale*100));
                    w.Write((byte)s.MuzzleX);w.Write((byte)s.MuzzleY);w.Write((byte)s.Angle);
                    foreach(var j in s.Custom)w.Write((short)j);
                    w.Write(Encoding.ASCII.GetBytes(s.Name.PadRight(15).Substring(0,15)));
                }
                Write(z,"studio.dat",m.ToArray());
            }
            using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))file.WriteTo(output);
        }
    }
    public static List<Skin> Load(string file,out bool expanded){
        var all=ModelFile.Read(file);
        using(var f=File.OpenRead(file))
        using(var zip=new ZipArchive(f,ZipArchiveMode.Read)){
            var meta=zip.GetEntry("studio.dat");
            Check(meta!=null&&meta.Length<=4096);
            using(var r=new BinaryReader(meta.Open())){
                Check(r.ReadInt32()==0x314b5053);
                expanded=r.ReadBoolean();int n=r.ReadByte();
                Check(n>0&&n<=64&&n==all.Count&&meta.Length==6+n*37);
                var result=new List<Skin>();
                for(int i=0;i<n;i++){
                    var src=all.FirstOrDefault(e=>e.Name==Key(i)+".mdl");
                    int slot=r.ReadByte();Check(src!=null&&slot<32);
                    var s=new Skin(new Gold(src.Bytes,src.Textures),slot,"");
                    s.SourceFile=src;s.Active=r.ReadBoolean();s.Mirror=r.ReadBoolean();s.Quality=r.ReadByte();
                    s.Dx=r.ReadInt16();s.Dy=r.ReadInt16();s.Scale=r.ReadByte()/100.0;
                    s.MuzzleX=r.ReadByte();s.MuzzleY=r.ReadByte();s.Angle=r.ReadByte();
                    Check(Math.Abs(s.Dx)<=90&&Math.Abs(s.Dy)<=70&&s.Quality<3&&s.Scale>=.35&&s.Scale<=1.8&&s.Angle<8);
                    Check((s.MuzzleX==0&&s.MuzzleY==0)||(s.MuzzleX>=16&&s.MuzzleX<=224&&s.MuzzleY>=16&&s.MuzzleY<=144));
                    for(int j=0;j<5;j++){s.Custom[j]=r.ReadInt16();Check(s.Custom[j]>=-1&&s.Custom[j]<s.Model.Labels.Length);}
                    s.Name=Encoding.ASCII.GetString(r.ReadBytes(15)).Trim();
                    Check(s.Name.Length>0&&s.Name.All(c=>c>=32&&c<=126));
                    result.Add(s);
                }
                Check(result.GroupBy(s=>s.Slot).All(g=>g.Count()<=15&&g.Count(s=>s.Active)==1));
                return result;
            }
        }
    }
}
