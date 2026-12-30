// GoldSrc v10 Studio model reader and software rasterizer for CS16-GBA.
// The input is data only. No path, script, command or native library in an MDL
// is followed. Both files (if using a separate texture file) come from the UI.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed partial class Gold
{
    public readonly string[] Labels;
    public readonly int[] Counts;
    public readonly float[] Fps;
    public Gold HeldWeapon;
    public int AimSequence = -1;

    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidDataException("MDL · " + detail);
    }
    sealed class Data
    {
        internal readonly byte[] Bytes;
        int limit;
        internal Data(byte[] bytes)
        {
            Check(bytes != null && bytes.Length >= 244 && bytes.Length <= 64 * 1024 * 1024,
                  "tamaño no válido (máximo 64 MiB).");
            Bytes = bytes;
            limit = bytes.Length;
            Check(I(0) == 0x54534449 && I(4) == 10, "se requiere un modelo GoldSrc IDST versión 10.");
            int size = I(72);
            Check(size >= 244 && size <= limit, "cabecera dañada o archivo incompleto.");
            limit = size;
        }
        internal int Block(int at, int n, int stride)
        {
            Check(at >= 0 && n >= 0 && at + (long)n * stride <= limit,
                  "referencia fuera del archivo.");
            return at;
        }
        internal int I(int p) { return BitConverter.ToInt32(Bytes, Block(p,1,4)); }
        internal int U(int p) { return BitConverter.ToUInt16(Bytes, Block(p,1,2)); }
        internal int S(int p) { return BitConverter.ToInt16(Bytes, Block(p,1,2)); }
        internal float F(int p)
        {
            float v = BitConverter.ToSingle(Bytes,Block(p,1,4));
            Check(Math.Abs(v) < 1000000, "valor numérico incorrecto.");
            return v;
        }
        internal string Text(int p, int n)
        {
            Block(p,n,1);
            int i=0;
            while (i<n && Bytes[p+i]!=0) ++i;
            return Encoding.ASCII.GetString(Bytes,p,i).Trim().ToLowerInvariant();
        }
    }

    struct V
    {
        public double X,Y,Z;
        public V(double x,double y,double z) { X=x; Y=y; Z=z; }
        public static V operator +(V a,V b) { return new V(a.X+b.X,a.Y+b.Y,a.Z+b.Z); }
        public static V operator -(V a,V b) { return new V(a.X-b.X,a.Y-b.Y,a.Z-b.Z); }
        public static V operator *(V a,double b) { return new V(a.X*b,a.Y*b,a.Z*b); }
        public double Dot(V a) { return X*a.X+Y*a.Y+Z*a.Z; }
        public V Cross(V a) { return new V(Y*a.Z-Z*a.Y, Z*a.X-X*a.Z, X*a.Y-Y*a.X); }
    }
    struct Rotation
    {
        public double X,Y,Z,W;
        public Rotation(double x,double y,double z,double w) { X=x; Y=y; Z=z; W=w; }
        public static Rotation Euler(double x,double y,double z)
        {
            double a=Math.Sin(.5*x), b=Math.Sin(.5*y), c=Math.Sin(.5*z);
            double u=Math.Cos(.5*x), v=Math.Cos(.5*y), w=Math.Cos(.5*z);
            return new Rotation(a*v*w-u*b*c,u*b*w+a*v*c,u*v*c-a*b*w,u*v*w+a*b*c);
        }
        public Rotation Mix(Rotation r,double f)
        {
            double d=X*r.X+Y*r.Y+Z*r.Z+W*r.W;
            double angle=Math.Acos(Math.Min(1,Math.Abs(d)));
            double a=angle<1e-8 ? 1-f : Math.Sin((1-f)*angle);
            double b=angle<1e-8 ? f : Math.Sin(f*angle);
            if (d<0) b=-b;
            double x=X*a+r.X*b,y=Y*a+r.Y*b,z=Z*a+r.Z*b,w=W*a+r.W*b;
            double s=1/Math.Sqrt(x*x+y*y+z*z+w*w);
            return new Rotation(x*s,y*s,z*s,w*s);
        }
    }
    struct Matrix
    {
        // Rotation columns and translation, all in model coordinates.
        public V A,B,C,P;
        public Matrix(Rotation q,V p)
        {
            double x=q.X,y=q.Y,z=q.Z,w=q.W;
            A=new V(1-2*(y*y+z*z),2*(x*y+z*w),2*(x*z-y*w));
            B=new V(2*(x*y-z*w),1-2*(x*x+z*z),2*(y*z+x*w));
            C=new V(2*(x*z+y*w),2*(y*z-x*w),1-2*(x*x+y*y));
            P=p;
        }
        V Rotate(V v) { return A*v.X + B*v.Y + C*v.Z; }
        public V Apply(V v) { return Rotate(v)+P; }
        public Matrix Compose(Matrix b)
        {
            return new Matrix { A=Rotate(b.A),B=Rotate(b.B),C=Rotate(b.C),P=Apply(b.P) };
        }
        public Matrix Inverse()
        {
            return new Matrix { A=new V(A.X,B.X,C.X), B=new V(A.Y,B.Y,C.Y),
                C=new V(A.Z,B.Z,C.Z), P=new V(-A.Dot(P),-B.Dot(P),-C.Dot(P)) };
        }
    }

    sealed class Tex
    {
        public Tex() { }
        public byte[] Bytes;
        public int Width,Height,Start;
        public bool Arm,Masked;
        public readonly V[] Colors=new V[256];
        public int At(int x,int y)
        {
            x%=Width; if (x<0) x+=Width;
            y%=Height; if (y<0) y+=Height;
            return Bytes[Start+y*Width+x];
        }
        public Tex(Data data,int p)
        {
            Bytes=data.Bytes;
            string name=data.Text(p,64);
            Masked=(data.I(p+64)&64)!=0 || name.StartsWith("{");
            Arm=name.Contains("view_skin") || name=="t_leet_arms.bmp";
            bool glove=name.Contains("glove");
            double factor=name.Contains("wood") ? 1.33 : name.Contains("finger") ? .73 : 1;
            Width=data.I(p+68); Height=data.I(p+72);
            Check(Width>=1 && Width<=4096 && Height>=1 && Height<=4096, "textura fuera de rango.");
            Start=data.Block(data.I(p+76),Width*Height+768,1);
            int pal=Start+Width*Height;
            for (int i=0;i<256;i++)
            {
                double r=Bytes[pal++], g=Bytes[pal++], b=Bytes[pal++];
                Colors[i]=new V(Tone(r,glove,factor),Tone(g,glove,factor),Tone(b,glove,factor));
            }
        }
        static int Tone(double c,bool glove,double factor)
        {
            if (glove) c=Math.Max(5,Math.Min(121,(c-10)*1.95+10));
            return (int)Math.Min(255,c*factor);
        }
    }
    struct Vertex { public V Base; public int Bone; }
    struct Corner { public int Vertex,U,V; }
    struct Tri { public Corner A,B,C; public Tex Texture; }
    readonly List<Vertex> points = new List<Vertex>();
    readonly List<Tri> triangles = new List<Tri>();
    readonly Data model;
    readonly int[] parent;
    readonly double[,] origin,scaleUnit;
    readonly int seqAt,hand=-1,pelvis=-1,thigh=-1;

    public Gold(byte[] model, byte[] textures)
    {
        Data d=this.model=new Data(model);
        int bones=d.I(140),seq=d.I(164);
        Check(bones>=1 && bones<=256 && seq>=1 && seq<=4096,"esqueleto o animaciones no compatibles.");
        int boneAt=d.Block(d.I(144),bones,112);
        seqAt=d.Block(d.I(168),seq,176);
        parent=new int[bones];
        origin=new double[bones,6]; scaleUnit=new double[bones,6];
        for (int i=0;i<bones;i++)
        {
            int p=boneAt+112*i;
            parent[i]=d.I(p+32);
            Check(parent[i]>=-1 && parent[i]<i,"jerarquía de huesos incorrecta.");
            string name=d.Text(p,32).Replace('_',' ');
            if (name.EndsWith(" r hand")) hand=i;
            if (name.EndsWith(" pelvis")) pelvis=i;
            if (name.EndsWith(" l thigh")) thigh=i;
            for (int k=0;k<6;k++)
            {
                origin[i,k]=d.F(p+64+4*k);
                scaleUnit[i,k]=d.F(p+88+4*k);
            }
        }
        Labels=new string[seq]; Counts=new int[seq]; Fps=new float[seq];
        for (int i=0;i<seq;i++)
        {
            int p=seqAt+176*i;
            Labels[i]=d.Text(p,32);
            Counts[i]=d.I(p+56); Fps[i]=d.F(p+32);
            Check(Counts[i]>=0 && Counts[i]<=65536,"duración de animación no válida.");
            if (Counts[i]==0) Counts[i]=1;
            if (Fps[i]<=0 || Fps[i]>1000) Fps[i]=30;
        }
        Check(d.I(180)>0 || textures!=null,"faltan texturas. Incluye también el archivo T.mdl.");
        Data skin=d.I(180)==0 ? new Data(textures) : d;
        int nTex=skin.I(180),refs=skin.I(192),parts=d.I(204);
        Check(nTex>=1 && nTex<=1024 && refs>=1 && refs<=4096 && parts>=1 && parts<=256,
              "tabla de materiales o partes no válida.");
        int texAt=skin.Block(skin.I(184),nTex,80);
        int refAt=skin.Block(skin.I(200),refs,2);
        int partAt=d.Block(d.I(208),parts,76);
        Tex[] table=new Tex[nTex];
        for (int i=0;i<nTex;i++) table[i]=new Tex(skin,texAt+80*i);
        int meshBudget=16384;
        for (int i=0;i<parts;i++)
        {
            int bp=partAt+76*i;
            // Body value 0 and skin family 0 are the engine defaults.
            Check(d.I(bp+64)>0,"grupo de cuerpo vacío.");
            int m=d.Block(d.I(bp+72),1,112);
            int count=d.I(m+80),meshes=d.I(m+72);
            Check(count>=0 && count<=65535 && points.Count+count<=160000 &&
                  meshes>=0 && meshes<=meshBudget,"modelo demasiado complejo.");
            meshBudget-=meshes;
            if (count==0) continue;
            int baseIndex=points.Count;
            int links=d.Block(d.I(m+84),count,1),verts=d.Block(d.I(m+88),count,12);
            for (int j=0;j<count;j++)
            {
                int p=verts+j*12,bone=d.Bytes[links+j];
                Check(bone<bones,"vértice sin hueso.");
                points.Add(new Vertex{Base=new V(d.F(p),d.F(p+4),d.F(p+8)),Bone=bone});
            }
            int meshAt=d.Block(d.I(m+76),meshes,20);
            for (int j=0;j<meshes;j++)
            {
                int p=meshAt+j*20,refIndex=d.I(p+8);
                Check(refIndex>=0 && refIndex<refs,"índice de material incorrecto.");
                int texId=skin.U(refAt+2*refIndex);
                Check(texId<nTex,"índice de textura incorrecto.");
                ReadStrip(d.I(p+4),baseIndex,count,table[texId]);
            }
        }
        Check(triangles.Count>0,"modelo sin geometría visible.");
    }

    void ReadStrip(int p,int baseIndex,int count,Tex texture)
    {
        for (;;)
        {
            int code=model.S(p); p+=2;
            if (code==0) return;
            int n=Math.Abs(code);
            Check(n>=3 && triangles.Count+n-2<=240000,"tira de triángulos no válida o demasiado grande.");
            model.Block(p,n,8);
            Corner a=new Corner(),b=new Corner();
            for (int i=0;i<n;i++,p+=8)
            {
                int k=model.U(p);
                Check(k<count,"índice de vértice fuera de rango.");
                Corner c=new Corner{Vertex=baseIndex+k,U=model.S(p+4),V=model.S(p+6)};
                if (i==0) a=c;
                if (i>=2)
                {
                    triangles.Add(new Tri{A=a,B=b,C=c,Texture=texture});
                    if (code>0) a=b;
                }
                b=c;
            }
        }
    }

    // One compressed channel is a succession of explicit samples followed by
    // repeats of the last one. Only the two samples being interpolated are read.
    int Sample(int p,int frame,ref int budget)
    {
        for (;;)
        {
            Check(--budget>=0,"animación demasiado compleja.");
            model.Block(p,1,2);
            int valid=model.Bytes[p],total=model.Bytes[p+1];
            Check(valid>0 && valid<=total,"canal de animación incorrecto.");
            p+=2;
            model.Block(p,valid,2);
            if (frame<total) return model.S(p+2*Math.Min(frame,valid-1));
            frame-=total;
            p+=valid*2;
        }
    }
    Matrix[] Pose(int seq,double t)
    {
        Check(seq>=0 && seq<Counts.Length && !Double.IsNaN(t),"secuencia incorrecta.");
        int h=seqAt+seq*176,n=parent.Length,blends=model.I(h+120);
        Check(model.I(h+156)==0,"esta secuencia requiere un grupo de animación externo.");
        Check(blends>=1 && blends<=256,"mezcla de animación incorrecta.");
        int anim=model.Block(model.I(h+124),blends*n,12)+12*n*(blends/2);
        double frame=Math.Max(0,Math.Min(1,t))*(Counts[seq]-1);
        int a=(int)frame, b=Math.Min(a+1,Counts[seq]-1),budget=2000000;
        double f=frame-a;
        double[] x=new double[6],y=new double[6];
        Matrix[] pose=new Matrix[n];
        for (int i=0;i<n;i++)
        {
            int p=anim+12*i;
            for (int j=0;j<6;j++)
            {
                int offset=model.U(p+2*j);
                x[j]=y[j]=origin[i,j];
                if (offset==0) continue;
                x[j]+=scaleUnit[i,j]*Sample(p+offset,a,ref budget);
                if (f>0) y[j]+=scaleUnit[i,j]*Sample(p+offset,b,ref budget);
            }
            V pos=new V(x[0],x[1],x[2])*(1-f) + new V(y[0],y[1],y[2])*f;
            Rotation q=Rotation.Euler(x[3],x[4],x[5]);
            if (f>1e-8) q=q.Mix(Rotation.Euler(y[3],y[4],y[5]),f);
            Matrix mat=new Matrix(q,pos);
            pose[i]=parent[i]<0 ? mat : pose[parent[i]].Compose(mat);
        }
        return pose;
    }
    struct Projected
    {
        public float X,Y,Z,U,V;
        public Projected(float x,float y,float z,float u,float v)
        { X=x; Y=y; Z=z; U=u; V=v; }
    }
    sealed class Raster
    {
        const float Near=.25f;
        readonly bool player;
        readonly float zoom,hx,hy;
        readonly double sin,cos;
        readonly int ss,width,height;
        readonly V[] rgb;
        readonly float[] depth;
        readonly bool[] arms;
        readonly Projected[] input=new Projected[3],clipped=new Projected[5];
        int budget=24000000;
        double low=double.MaxValue,high=double.MinValue,center,horizontal;

        public Raster(bool isPlayer,int angle,double scale,int dx,int dy)
        {
            player=isPlayer;
            Check(scale>0 && scale<=16 && Math.Abs((long)dx)<=2048 && Math.Abs((long)dy)<=2048,
                  "escala o posición fuera de rango.");
            zoom=(float)scale;
            ss=player?4:2;
            width=(player?48:240)*ss;
            height=(player?64:160)*ss;
            hx=dx+(player?24:120);
            hy=dy+(player?28:76);
            double a=.16-(angle&7)*Math.PI/4;
            sin=Math.Sin(a); cos=Math.Cos(a);
            rgb=new V[width*height]; depth=new float[rgb.Length]; arms=new bool[rgb.Length];
        }
        public V[] Transform(Gold mesh,Matrix[] pose)
        {
            V[] pts=new V[mesh.points.Count];
            for (int i=0;i<pts.Length;i++)
            {
                Vertex point=mesh.points[i];
                V v=pose[point.Bone].Apply(point.Base);
                Check(Math.Abs(v.X)<65536 && Math.Abs(v.Y)<65536 && Math.Abs(v.Z)<65536,
                      "coordenadas de vértice fuera de rango.");
                if (player)
                {
                    double abscissa=v.Y*cos-v.X*sin;
                    low=Math.Min(low,abscissa);
                    high=Math.Max(high,abscissa);
                }
                pts[i]=v;
            }
            return pts;
        }
        public void Add(Gold mesh,V[] pts)
        {
            // Fit the combined silhouette, not the torso and rifle separately.
            if (player)
            {
                horizontal=Math.Min(.89,46/Math.Max(.001,high-low));
                center=Math.Max(1-low*horizontal,Math.Min(47-high*horizontal,24+2*cos));
                center=hx+(center-24)*zoom;
                horizontal*=zoom;
            }
            foreach (Tri tri in mesh.triangles)
            {
                V a=pts[tri.A.Vertex], b=pts[tri.B.Vertex], c=pts[tri.C.Vertex];
                if (player)
                {
                    V normal=(b-a).Cross(c-a);
                    if (normal.X*cos+normal.Y*sin<0) normal=normal*(-1);
                    V light=new V(.55*cos+.37*sin,.55*sin-.37*cos,.78);
                    double lum=.98+.32*normal.Dot(light)/Math.Max(.001,Math.Sqrt(normal.Dot(normal)));
                    Fill(Ortho(a,tri.A),Ortho(b,tri.B),Ortho(c,tri.C),tri.Texture,lum);
                }
                else
                {
                    input[0]=Camera(a,tri.A);
                    input[1]=Camera(b,tri.B);
                    input[2]=Camera(c,tri.C);
                    int n=0;
                    for (int i=0;i<3;i++)
                    {
                        Projected f=input[i],g=input[(i+1)%3];
                        if (f.Z>=Near) clipped[n++]=Project(f);
                        if ((f.Z>=Near)!=(g.Z>=Near))
                        {
                            float t=(Near-f.Z)/(g.Z-f.Z);
                            clipped[n++]=Project(new Projected(f.X+t*(g.X-f.X),f.Y+t*(g.Y-f.Y),Near,
                                f.U+t*(g.U-f.U),f.V+t*(g.V-f.V)));
                        }
                    }
                    for (int i=2;i<n;i++) Fill(clipped[0],clipped[i-1],clipped[i],tri.Texture,1);
                }
            }
        }
        Projected Ortho(V v,Corner uv)
        {
            return new Projected((float)((center+horizontal*(v.Y*cos-v.X*sin))*ss-.5),
                (float)((hy-.92*zoom*v.Z)*ss-.5),
                (float)(v.X*cos+v.Y*sin+100000),uv.U,uv.V);
        }
        static Projected Camera(V v,Corner uv)
        {
            return new Projected((float)v.Y,(float)v.Z,(float)v.X+1,uv.U,uv.V);
        }
        Projected Project(Projected v)
        {
            float iz=1/v.Z,k=120*zoom;
            return new Projected((hx+k*v.X*iz)*ss-.5f,(hy-k*v.Y*iz)*ss-.5f,
                                 iz,v.U*iz,v.V*iz);
        }
        static V Lerp(V a,V b,double t) { return a*(1-t)+b*t; }
        void Fill(Projected a,Projected b,Projected c,Tex tex,double lum)
        {
            int left=Math.Max(0,(int)Math.Ceiling(Math.Min(a.X,Math.Min(b.X,c.X))));
            int right=Math.Min(width-1,(int)Math.Floor(Math.Max(a.X,Math.Max(b.X,c.X))));
            int top=Math.Max(0,(int)Math.Ceiling(Math.Min(a.Y,Math.Min(b.Y,c.Y))));
            int bottom=Math.Min(height-1,(int)Math.Floor(Math.Max(a.Y,Math.Max(b.Y,c.Y))));
            if (right<left || bottom<top) return;
            float det=(b.X-a.X)*(c.Y-a.Y)-(b.Y-a.Y)*(c.X-a.X);
            if (Math.Abs(det)<.00001f) return;
            budget-=(right-left+1)*(bottom-top+1);
            Check(budget>=0,"demasiadas superficies superpuestas. Reduce la escala del modelo.");
            float jx=(c.Y-a.Y)/det,jy=-(c.X-a.X)/det,kx=-(b.Y-a.Y)/det,ky=(b.X-a.X)/det;
            for (int y=top;y<=bottom;y++)
            {
                int o=y*width+left;
                for (int x=left;x<=right;x++,o++)
                {
                    float j=jx*(x-a.X)+jy*(y-a.Y),k=kx*(x-a.X)+ky*(y-a.Y),i=1-j-k;
                    if (i<-.00003f || j<-.00003f || k<-.00003f) continue;
                    float z=i*a.Z+j*b.Z+k*c.Z;
                    if (z<=depth[o]) continue;
                    float u=i*a.U+j*b.U+k*c.U,v=i*a.V+j*b.V+k*c.V;
                    if (!player) { u=u/z-.5f; v=v/z-.5f; }
                    int U=(int)Math.Floor(u),Vv=(int)Math.Floor(v);
                    if (tex.Masked && tex.At((int)Math.Floor(u+.5),(int)Math.Floor(v+.5))==255) continue;
                    if (player || tex.Masked)
                    {
                        int id=tex.At((int)Math.Floor(u+.5),(int)Math.Floor(v+.5));
                        rgb[o]=tex.Colors[id]*lum;
                    }
                    else
                    {
                        V aa=tex.Colors[tex.At(U,Vv)],bb=tex.Colors[tex.At(U+1,Vv)];
                        V cc=tex.Colors[tex.At(U,Vv+1)],dd=tex.Colors[tex.At(U+1,Vv+1)];
                        rgb[o]=Lerp(Lerp(aa,bb,u-U),Lerp(cc,dd,u-U),v-Vv);
                    }
                    depth[o]=z;
                    arms[o]=!player && tex.Arm;
                }
            }
        }
        static int Quantize(double x) { return Math.Min(31,Math.Max(0,(int)(x/8))); }
        public ushort[] Finish(bool mirror)
        {
            int w=width/ss,h=height/ss;
            ushort[] result=new ushort[w*h];
            for (int y=0;y<h;y++)
            for (int x=0;x<w;x++)
            {
                V total=new V();
                int count=0,sleeve=0;
                for (int j=0;j<ss;j++)
                {
                    int pos=(y*ss+j)*width+x*ss;
                    for (int k=0;k<ss;k++,pos++)
                    {
                        if (depth[pos]<=0) continue;
                        count++;
                        if (arms[pos]) sleeve++;
                        total=total+rgb[pos];
                    }
                }
                int color=65535;
                if (count>=2)
                {
                    double boost=player?1.23:1.065;
                    double lift=player?-2.2:2.5;
                    V c=total*(boost/count);
                    color=Quantize(c.X+lift) | (Quantize(c.Y+lift)<<5) | (Quantize(c.Z+lift)<<10);
                    if (sleeve*2>=count) color=32768+Math.Min(color,32766);
                }
                result[y*w+(mirror?w-1-x:x)]=(ushort)color;
            }
            return result;
        }
    }

    // t is normalized on [0,1]. Reflection is applied after rendering, so a
    // positive dx always moves the result to the right in screen coordinates.
    public ushort[] Draw(int seq,double t,bool player,int angle,bool mirror,double scale,int dx,int dy)
    {
        Matrix[] pose=Pose(seq,t);
        Raster raster=new Raster(player,angle,scale,mirror?-dx:dx,dy);
        bool movement=player && (Labels[seq]=="walk" || Labels[seq]=="run" ||
            Labels[seq]=="jump" || Labels[seq]=="longjump");
        if (movement && AimSequence>=0 && AimSequence<Labels.Length && thigh>0 && pelvis>=0)
        {
            Matrix[] stance=Pose(AimSequence,0);
            V shift=pose[pelvis].P-stance[pelvis].P;
            for (int i=0;i<thigh;i++)
            {
                pose[i]=stance[i];
                pose[i].P=pose[i].P+shift;
            }
        }
        V[] body=raster.Transform(this,pose),held=null;
        Gold gun=HeldWeapon;
        if (player && gun!=null && hand>=0 && gun.hand>=0 &&
            !Labels[seq].StartsWith("death") && !Labels[seq].Contains("die"))
        {
            Matrix[] grip=new[]{pose[hand]};
            if(gun.model!=null){
                grip=gun.Pose(0,0);
                Matrix attach=pose[hand].Compose(grip[gun.hand].Inverse());
                for (int i=0;i<grip.Length;i++) grip[i]=attach.Compose(grip[i]);
            }
            held=raster.Transform(gun,grip);
        }
        raster.Add(this,body);
        if (held!=null) raster.Add(gun,held);
        return raster.Finish(mirror);
    }
}
