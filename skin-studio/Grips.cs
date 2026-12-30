using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;

// Static hand-relative triangle meshes for the 48 x 64 player sprites.
public sealed partial class Gold {
    internal Gold(Stream asset){
        using(var z=new GZipStream(asset,CompressionMode.Decompress))
        using(var r=new BinaryReader(z)){
            hand=0;
            int n=r.ReadUInt16();
            for(int i=0;i<n;i++)points.Add(new Vertex{Bone=0,Base=new V(r.ReadInt16()/128.0,r.ReadInt16()/128.0,r.ReadInt16()/128.0)});
            Tex[] textures=new Tex[r.ReadUInt16()];
            for(int i=0;i<textures.Length;i++){
                var t=new Tex{Width=r.ReadUInt16(),Height=r.ReadUInt16(),Masked=r.ReadBoolean()};
                t.Bytes=r.ReadBytes(t.Width*t.Height);
                for(int j=0;j<256;j++)t.Colors[j]=new V(r.ReadByte()*8,r.ReadByte()*8,r.ReadByte()*8);
                textures[i]=t;
            }
            int m=r.ReadUInt16();
            Func<Corner> read=()=>new Corner{Vertex=r.ReadUInt16(),U=r.ReadInt16(),V=r.ReadInt16()};
            for(int i=0;i<m;i++)triangles.Add(new Tri{Texture=textures[r.ReadUInt16()],A=read(),B=read(),C=read()});
        }
    }
#if PREPARE_GRIPS
    public static void Main(string[] args){
        var mesh=new Gold(File.ReadAllBytes(args[0]),null);
        Matrix[] pose=mesh.Pose(0,0);
        Matrix origin=pose[mesh.hand].Inverse();
        using(var z=new GZipStream(File.Create(args[1]),CompressionMode.Compress))
        using(var w=new BinaryWriter(z)){
            w.Write((ushort)mesh.points.Count);
            foreach(var v in mesh.points){
                var p=origin.Apply(pose[v.Bone].Apply(v.Base));
                foreach(double c in new[]{p.X,p.Y,p.Z})w.Write(checked((short)Math.Round(c*128)));
            }
            var textures=new List<Tex>();foreach(var t in mesh.triangles)if(!textures.Contains(t.Texture))textures.Add(t.Texture);
            w.Write((ushort)textures.Count);
            foreach(var t in textures){
                w.Write((ushort)t.Width);w.Write((ushort)t.Height);w.Write(t.Masked);
                w.Write(t.Bytes,t.Start,t.Width*t.Height);
                foreach(var c in t.Colors){w.Write((byte)(c.X/8));w.Write((byte)(c.Y/8));w.Write((byte)(c.Z/8));}
            }
            w.Write((ushort)mesh.triangles.Count);
            foreach(var t in mesh.triangles){
                w.Write((ushort)textures.IndexOf(t.Texture));
                foreach(var v in new[]{t.A,t.B,t.C}){w.Write((ushort)v.Vertex);w.Write((short)v.U);w.Write((short)v.V);}
            }
        }
    }
#endif
}
