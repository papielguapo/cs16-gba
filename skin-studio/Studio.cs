using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Win32;

[assembly: AssemblyTitle("CS16 Skin Studio")]
[assembly: AssemblyProduct("CS16-GBA Link4")]
[assembly: AssemblyCompany("papielguapo")]
[assembly: AssemblyVersion("1.0.0.0")]

public sealed class Studio {
    public Window Win;
    readonly List<Skin> collection=new List<Skin>();
    Cart cart;
    ListBox list;
    ComboBox target,seq,quality,act;
    Slider zoom,x,y,time;
    CheckBox mirror,compact;
    TextBox name;
    Image image;
    DispatcherTimer timer=new DispatcherTimer();
    bool sync,busy,compare,flat;
    int[] caps=new int[2];
    byte[] dust;
    Skin item;
    byte[] Data {get{return cart==null?null:cart.Source;}}
    T Get<T>(string id) where T:class{return (T)Win.FindName(id);}
    Button B(string id){return Get<Button>(id);}
    TextBlock T(string id){return Get<TextBlock>(id);}
    void Bind(string id,Action callback){B(id).Click+=(a,b)=>Safe(callback);}
    static Stream Resource(string n){return Assembly.GetExecutingAssembly().GetManifestResourceStream(n);}
    void Error(string s){MessageBox.Show(Win,s,"Skin Studio",MessageBoxButton.OK,MessageBoxImage.Warning);}
    void Safe(Action a){try{a();}catch(Exception e){Error(e.Message);}}
    [STAThread] public static void Main(string[] args){
        try{
            var app=new Application();
            var studio=new Studio();
            studio.Win.Loaded+=(o,e)=>studio.Safe(()=>studio.Start(args));
            app.Run(studio.Win);
        }catch(Exception e){MessageBox.Show(e.Message,"CS16 Skin Studio");}
    }
    public Studio(){
        using(var f=Resource("ui"))Win=(Window)XamlReader.Load(f);
        Win.Width=Math.Min(Win.Width,SystemParameters.WorkArea.Width);
        Win.Height=Math.Min(Win.Height,SystemParameters.WorkArea.Height);
        using(var f=Resource("scene"))using(var reader=new BinaryReader(f))dust=reader.ReadBytes(19200);
        using(var f=Resource("ico"))if(f!=null)Win.Icon=BitmapFrame.Create(f,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
        list=Get<ListBox>("Models");image=Get<Image>("Preview");name=Get<TextBox>("Label");
        target=Get<ComboBox>("Target");act=Get<ComboBox>("Action");quality=Get<ComboBox>("Quality");seq=Get<ComboBox>("Sequence");
        zoom=Get<Slider>("Zoom");x=Get<Slider>("Dx");y=Get<Slider>("Dy");time=Get<Slider>("Position");
        mirror=Get<CheckBox>("Flip");compact=Get<CheckBox>("Expand");
        target.ItemsSource=Skin.Names;quality.ItemsSource=new[]{"Ligero · hasta 6 por acción","Equilibrado · hasta 15","Completo · límite del juego"};
        Bind("OpenRom",()=>{var d=new OpenFileDialog{Title="Abrir la ROM Link4 original",Filter="Game Boy Advance|*.gba"};if(d.ShowDialog(Win)==true)LoadCart(d.FileName);});
        Bind("Import",()=>{var d=new OpenFileDialog{Title="Importar skins de CS 1.6",Filter="Modelos GoldSrc o ZIP|*.mdl;*.zip|Modelo GoldSrc|*.mdl|Paquete ZIP|*.zip",Multiselect=true};if(d.ShowDialog(Win)==true)Import(d.FileNames);});
        Bind("LoadPack",()=>{var d=new OpenFileDialog{Title="Abrir colección",Filter="Colección de Skin Studio|*.cspack"};if(d.ShowDialog(Win)==true)LoadPack(d.FileName);});
        Bind("SavePack",()=>{
            var d=new SaveFileDialog{Title="Guardar colección con sus modelos",DefaultExt=".cspack",Filter="Colección de Skin Studio|*.cspack",FileName="Mis-skins.cspack",OverwritePrompt=false};
            if(d.ShowDialog(Win)==true){CollectionFile.Save(d.FileName,collection,compact.IsChecked==true);T("Status").Text="Pack guardado  ·  "+Path.GetFileName(d.FileName);}
        });
        Bind("Choose",()=>{if(item==null)return;foreach(var s in collection.Where(z=>z.Slot==item.Slot))s.Active=s==item;Refresh(item);});
        Bind("Remove",()=>{
            if(item==null)return;
            int k=collection.IndexOf(item);var before=item;
            collection.RemoveAt(k);EnsureInitial(before.Slot);
            Refresh(collection.Count>0?collection[Math.Min(k,collection.Count-1)]:null);
        });
        Bind("Scene",()=>{flat=!flat;B("Scene").Content=flat?"Ver Dust II":"Fondo liso";Paint();});
        Bind("Reset",()=>{if(item==null)return;item.Scale=1;item.Dx=item.Dy=item.Angle=item.MuzzleX=item.MuzzleY=0;item.Mirror=false;item.Quality=1;item.Custom=new[]{-1,-1,-1,-1,-1};Refresh(item);});
        Bind("Turn",()=>{item.Angle=(item.Angle+1)%8;Paint();});
        Bind("Compare",()=>{compare=!compare;Paint();});
        Bind("Play",()=>{if(timer.IsEnabled)Stop();else{timer.Start();B("Play").Content="Ⅱ";}});
        timer.Interval=TimeSpan.FromMilliseconds(95);
        timer.Tick+=(o,e)=>{time.Value=time.Value>=time.Maximum?0:time.Value+1;};
        time.PreviewMouseDown+=(o,e)=>Stop();
        time.ValueChanged+=(o,e)=>{if(!sync)Paint();};
        name.TextChanged+=(o,e)=>{
            if(sync||item==null)return;
            item.Name=Name(name.Text);RepaintList();Paint();
        };
        list.SelectionChanged+=(o,e)=>{if(!sync&&list.SelectedIndex>=0)Select(collection[list.SelectedIndex]);};
        target.SelectionChanged+=(o,e)=>{
            if(sync||item==null||target.SelectedIndex<0)return;
            int dest=target.SelectedIndex,old=item.Slot;
            if(old==dest)return;
            if(collection.Count(s=>s.Slot==dest)>=15){Error("Máximo de 15 variantes por destino.");Select(item);return;}
            var next=new Skin(item.Model,dest,item.Name){SourceFile=item.SourceFile};
            next.Active=!collection.Any(s=>s.Slot==dest);
            collection[collection.IndexOf(item)]=next;EnsureInitial(old);Refresh(next);
        };
        act.SelectionChanged+=(o,e)=>{if(!sync&&act.SelectedIndex>=0)ActionChanged();};
        seq.SelectionChanged+=(o,e)=>{
            if(!sync&&item!=null&&seq.SelectedIndex>=0){
                item.Custom[act.SelectedIndex]=seq.SelectedIndex-1;
                ActionChanged();
            }
        };
        quality.SelectionChanged+=(o,e)=>{if(!sync&&item!=null){item.Quality=quality.SelectedIndex;ActionChanged();}};
        foreach(var slider in new[]{zoom,x,y})slider.ValueChanged+=(o,e)=>Move();
        mirror.Click+=(o,e)=>Move();
        compact.Click+=(o,e)=>Foot();
        image.MouseLeftButtonDown+=(o,e)=>{
            if(item==null||!item.Gun||compare||busy)return;
            double f=Math.Min(image.ActualWidth/240,image.ActualHeight/160);
            if(f<=0)return;
            var pt=e.GetPosition(image);
            int mx=(int)((pt.X-image.ActualWidth/2)/f+120),my=(int)((pt.Y-image.ActualHeight/2)/f+80);
            if(mx<16||mx>224||my<16||my>144){T("Hint").Text="Deja 16 píxeles de margen para el fogonazo.";return;}
            item.MuzzleX=mx;item.MuzzleY=my;Paint();
        };
        image.MouseRightButtonDown+=(o,e)=>{if(item!=null){item.MuzzleX=item.MuzzleY=0;Paint();}};
        Win.PreviewDragOver+=(o,e)=>{e.Effects=(!busy&&e.Data.GetDataPresent(DataFormats.FileDrop))?DragDropEffects.Copy:DragDropEffects.None;e.Handled=true;};
        Win.Drop+=(o,e)=>{if(!busy&&e.Data.GetDataPresent(DataFormats.FileDrop))Safe(()=>Import((string[])e.Data.GetData(DataFormats.FileDrop)));};
        Win.Closing+=(o,e)=>{if(busy)e.Cancel=true;};
        B("Export").Click+=async(o,e)=>{try{await Export(false);}catch(Exception err){Error(err.Message);}};
        B("Calculate").Click+=async(o,e)=>{try{await Export(true);}catch(Exception err){Error(err.Message);}};
        Refresh(null);
    }
    static string Name(string input){
        var s=input.Normalize(NormalizationForm.FormD);
        return new string(s.Where(c=>c>=32&&c<=126).Take(15).ToArray()).Trim();
    }
    void Stop(){timer.Stop();B("Play").Content="▶";}
    public void Start(string[] args){
        string dir=AppDomain.CurrentDomain.BaseDirectory;
        string[] paths={"CS16-GBA-Link4.gba","CS16-GBA.gba"};
        foreach(string file in paths) {
            var path=Path.Combine(dir,file);
            if(File.Exists(path))try{LoadCart(path);break;}catch(IOException){}catch(InvalidDataException){}
        }
        if(args.Length>0)Import(args);
    }
    public void LoadCart(string path){
        Stop();
        cart=new Cart(path);
        caps[0]=cart.Capacity(false);caps[1]=cart.Capacity(true);
        T("RomName").Text="●  "+Path.GetFileName(path)+"   /   Link4";
        T("RomName").ToolTip=cart.FileName;
        B("OpenRom").Content="Cambiar ROM";
        Refresh(item);
    }
    public void LoadPack(string path){
        Stop();
        if(collection.Count!=0&&MessageBox.Show(Win,"¿Sustituir la lista actual por la colección guardada? Los ajustes sin guardar se perderán.","Abrir pack",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
        bool more;
        var saved=CollectionFile.Load(path,out more);
        collection.Clear();collection.AddRange(saved);compact.IsChecked=more;Refresh(collection[0]);
    }
    static int Length(ModelFile f){return f.Bytes.Length+(f.Textures==null?0:f.Textures.Length);}
    public void Import(string[] paths){
        Stop();
        var problems=new List<string>();
        Skin last=null;
        foreach(string path in paths){
            try{
                if(path.EndsWith(".cspack",StringComparison.OrdinalIgnoreCase)){LoadPack(path);last=null;continue;}
                if(path.EndsWith(".gba",StringComparison.OrdinalIgnoreCase)){LoadCart(path);continue;}
                foreach(var f in ModelFile.Read(path)){
                    try{
                        int slot=f.Slot;
                        if(slot<0)slot=f.Name.IndexOf("v_",StringComparison.OrdinalIgnoreCase)>=0?0:30;
                        if(collection.Count>=64||collection.Count(s=>s.Slot==slot)>=15)throw new InvalidDataException("Máximo de 64 modelos en la lista y 15 por destino.");
                        if(collection.Sum(s=>Length(s.SourceFile))+Length(f)>96*1024*1024)throw new InvalidDataException("La colección supera los 96 MiB de modelos de origen.");
                        var g=new Gold(f.Bytes,f.Textures);
                        string proposed=ModelFile.SuggestedName(path,f);
                        if(String.IsNullOrEmpty(proposed))proposed="Skin";
                        string n=proposed;
                        for(int j=2;collection.Any(s=>s.Slot==slot&&s.Name==n);j++)n=proposed.Substring(0,Math.Min(12,proposed.Length))+" "+j;
                        var s2=new Skin(g,slot,n){SourceFile=f};
                        s2.Active=!collection.Any(s=>s.Slot==slot);
                        if(!s2.Player){
                            var test=s2.Draw(0,0,0);
                            long sum=0,count=0;
                            for(int p=0;p<test.Length;p++)if(test[p]!=65535){sum+=p%240;count++;}
                            s2.Mirror=count>0&&sum<110*count&&slot!=6;
                        }
                        if(f.Slot<0)problems.Add(f.Name+" · Destino desconocido. Comprueba el destino sugerido en Ajustes.");
                        collection.Add(s2);last=s2;
                    }catch(Exception e){problems.Add(f.Name+" · "+e.Message);}
                }
            }catch(Exception e){problems.Add(Path.GetFileName(path)+" · "+e.Message);}
        }
        Refresh(last??item);
        if(problems.Count>0)Error(String.Join("\n",problems.Take(5))+(problems.Count>5?"\nY "+(problems.Count-5)+" avisos más.":""));
    }
    void EnsureInitial(int slot){
        var variants=collection.Where(s=>s.Slot==slot).ToList();
        if(variants.Count>0&&!variants.Any(s=>s.Active))variants[0].Active=true;
    }
    void RepaintList(){
        for(int i=0;i<collection.Count;i++){
            Skin s=collection[i];var group=(StackPanel)list.Items[i];
            var title=(TextBlock)group.Children[0];title.Text=(s.Active?"★  ":"")+(s.Name.Length>0?s.Name:"Sin nombre");
            title.Foreground=s.Active?Brushes.Wheat:Brushes.White;
            ((TextBlock)group.Children[1]).Text=Skin.Names[s.Slot]+(s.Active?"  ·  inicial":"");
            group.ToolTip=s.Player?"Solo se compila el personaje inicial de cada bando.":"Select en la armería cambia la variante.";
        }
    }
    void Refresh(Skin selected){
        sync=true;list.Items.Clear();
        foreach(var s in collection){
            var group=new StackPanel();
            group.Children.Add(new TextBlock{FontWeight=FontWeights.SemiBold,FontSize=14,TextTrimming=TextTrimming.CharacterEllipsis});
            group.Children.Add(new TextBlock{Foreground=Brushes.LightSteelBlue,FontSize=12,Margin=new Thickness(0,4,0,0),TextTrimming=TextTrimming.CharacterEllipsis});
            list.Items.Add(group);
        }
        RepaintList();list.SelectedIndex=collection.IndexOf(selected);
        if(list.SelectedIndex>=0)list.ScrollIntoView(list.SelectedItem);
        T("Total").Text=collection.Count.ToString("00");
        T("Empty").Visibility=collection.Count==0?Visibility.Visible:Visibility.Collapsed;
        sync=false;Select(selected);
    }
    void Select(Skin s){
        Stop();sync=true;item=s;compare=false;
        Get<StackPanel>("Settings").IsEnabled=s!=null;
        Get<StackPanel>("Settings").Opacity=s==null?.55:1;
        B("Choose").IsEnabled=s!=null&&!s.Active;
        B("Choose").Content=s!=null&&s.Active?"★  Inicial":"Usar al iniciar";
        B("Remove").IsEnabled=s!=null;
        target.SelectedIndex=s==null?0:s.Slot;
        name.Text=s==null?"Original":s.Name;
        zoom.Value=s==null?100:s.Scale*100;x.Value=s==null?0:s.Dx;y.Value=s==null?0:s.Dy;
        mirror.IsChecked=s!=null&&s.Mirror;quality.SelectedIndex=s==null?1:s.Quality;
        bool pl=s!=null&&s.Player;
        B("Turn").Visibility=pl?Visibility.Visible:Visibility.Collapsed;
        Get<StackPanel>("QualityPanel").Visibility=pl?Visibility.Collapsed:Visibility.Visible;
        act.ItemsSource=pl?Skin.Poses:Skin.Actions;act.SelectedIndex=0;
        sync=false;ActionChanged();
    }
    void Move(){
        if(sync||item==null)return;
        item.Scale=zoom.Value/100.0;item.Dx=(int)x.Value;item.Dy=(int)y.Value;item.Mirror=mirror.IsChecked==true;
        item.MuzzleX=item.MuzzleY=0;compare=false;Paint();Foot();
    }
    void ActionChanged(){
        sync=true;Stop();
        int a=act.SelectedIndex;
        seq.Items.Clear();seq.Items.Add("Automática");
        if(item!=null){
            for(int i=0;i<item.Model.Labels.Length;i++)seq.Items.Add(i+"  /  "+item.Model.Labels[i]);
            seq.SelectedIndex=item.Custom[a]+1;
            if(item.Custom[a]<0)seq.Items[0]="Auto · "+item.Caption(a);
            seq.SelectedIndex=item.Custom[a]+1;
        }else seq.SelectedIndex=0;
        int n=item==null?(cart==null?1:Skin.Clip(Data,0,Math.Min(a,3),1)):item.Count(Data,a);
        time.Value=0;time.Maximum=Math.Max(0,n-1);time.IsEnabled=B("Play").IsEnabled=n>1;
        sync=false;Paint();Foot();
    }
    static int Rgb(int c){
        return unchecked((int)0xff000000)|((c&31)*255/31<<16)|(((c>>5)&31)*255/31<<8)|((c>>10)&31)*255/31;
    }
    void Paint(){
        if(sync)return;
        int action=Math.Max(0,act.SelectedIndex),index=(int)time.Value,count=1+(int)time.Maximum;
        bool pl=item!=null&&item.Player;
        int slot=item==null?0:item.Slot;
        bool stock=item==null||compare;
        T("SizeText").Text=zoom.Value+" %";T("XText").Text=x.Value+" px";T("YText").Text=y.Value+" px";
        T("Frame").Text=(index+1).ToString("00")+" / "+count.ToString("00");
        T("PreviewTitle").Text=Skin.Names[slot]+"   /   "+(stock?"Original":item.Name);
        T("Subtitle").Text=(pl?"48 × 64 px  ·  Personaje":"240 × 160 px  ·  Primera persona")+"  ·  "+(flat?"Estudio":"Dust II");
        B("Compare").IsEnabled=item!=null&&cart!=null&&action<4&&(!pl||action!=3);
        B("Compare").Content=compare?"Ver mi skin":"Ver original";
        T("Hint").Text=pl?"Se incluirá un personaje por equipo. Marca tu favorito con «Usar al iniciar».":item==null?"Importa una skin de CS 1.6 para ver cómo quedará en la ROM.":item.Gun?"Clic en la boca del cañón para situar el fogonazo. Clic derecho para restablecer.":"En la armería del juego pulsa Select para alternar las skins.";
        if(compare&&!B("Compare").IsEnabled){compare=false;stock=false;B("Compare").Content="Ver original";}
        int[] canvas=new int[38400];
        for(int p=0;p<38400;p++){
            int u=p%240,v=p/240;
            canvas[p]=flat?unchecked((int)(u%16==0||v%16==0?0xff273039:0xff20272e)):Rgb(BitConverter.ToUInt16(dust,2*((v/2)*120+u/2)));
        }
        try{
            int angle=item==null?0:item.Angle;
            double t=item==null?(double)index/count:item.Time(action,index,count);
            var pix=stock?(cart==null?null:cart.Stock(slot,action,t,angle)):item.Draw(action,t,angle);
            if(pix!=null)for(int j=0;j<pix.Length;j++){
                if(pix[j]==65535)continue;
                int col=Rgb(pix[j]);
                if(pl){
                    int q=(15+2*(j/48))*240+72+2*(j%48);
                    canvas[q]=canvas[q+1]=canvas[q+240]=canvas[q+241]=col;
                }else canvas[j]=col;
            }
            if(!stock&&item.Gun&&cart!=null){
                int[] m=item.Muzzle(Data);
                if(m[0]>0)for(int j=-4;j<=4;j++)if(Math.Abs(j)>1){
                    int o=m[1]*240+m[0];canvas[o+j]=canvas[o+j*240]=unchecked((int)0xffffca59);
                }
            }
        }catch(Exception ex){Stop();T("Hint").Text=ex.Message;}
        image.Source=BitmapSource.Create(240,160,96,96,PixelFormats.Bgra32,null,canvas,960);
    }
    void Foot(){
        if(busy)return;
        bool valid=cart!=null;
        if(!valid)T("RomName").Text="Abre CS16-GBA.gba de Link4";
        B("SavePack").IsEnabled=collection.Count>0;
        B("Calculate").IsEnabled=B("Export").IsEnabled=valid&&collection.Count>0;
        int cap=caps[compact.IsChecked==true?1:0];
        int used=collection.Where(s=>!s.Player&&s.Signature()==s.Config).Sum(s=>s.ByteSize);
        bool dirty=collection.Any(s=>!s.Player&&s.Signature()!=s.Config);
        T("Status").Text=!valid?"Se necesita la ROM original":collection.Count==0?"Lista para importar":"Se guardará una copia nueva de 32 MiB";
        string info=dirty?"Pulsa Calcular para medir":(used/1024.0).ToString("0.#")+" KiB utilizados";
        T("Capacity").Text=valid?info+"   /   "+(cap/1024.0).ToString("0.#")+" KiB disponibles":"Los archivos de la comunidad se procesan en este equipo.";
        Get<ProgressBar>("Measure").Value=valid?Math.Min(100.0,100.0*used/cap):0;
    }
    async Task Export(bool measure){
        Stop();
        if(busy||cart==null||collection.Count==0)return;
        if(collection.Any(s=>s.Name.Length==0))throw new InvalidDataException("Pon un nombre a cada skin usando letras o números.");
        string folder=Path.GetDirectoryName(cart.FileName);
        string label="CS16-Mis-skins";
        for(int k=2;File.Exists(Path.Combine(folder,label+".gba"));k++)label="CS16-Mis-skins-"+k;
        var d=new SaveFileDialog{Title="Compilar una nueva ROM de Game Boy Advance",Filter="Game Boy Advance|*.gba",DefaultExt=".gba",InitialDirectory=folder,FileName=label+".gba",OverwritePrompt=false};
        if(!measure&&d.ShowDialog(Win)!=true)return;
        if(!measure&&File.Exists(d.FileName))throw new IOException("Ese archivo ya existe. Usa otro nombre para guardar una copia.");
        string path=d.FileName;
        bool more=compact.IsChecked==true;
        busy=true;
        Get<Grid>("Shell").IsEnabled=false;
        Get<ProgressBar>("Measure").IsIndeterminate=true;
        IProgress<string> progress=new Progress<string>(v=>{if(busy)T("Status").Text=v;});
        try{
            await Task.Run(()=>{var result=cart.Build(collection,more,progress.Report);if(!measure)Cart.SaveNew(path,result);});
        }finally{
            busy=false;Get<Grid>("Shell").IsEnabled=true;
            Get<ProgressBar>("Measure").IsIndeterminate=false;Foot();
        }
        if(measure){T("Status").Text="El pack cabe  ·  "+(cart.Free/1024.0).ToString("0.#")+" KiB libres para otras skins";return;}
        T("Status").Text="ROM verificada  ·  "+Path.GetFileName(path);
        MessageBox.Show(Win,"Copia guardada y verificada\n\n"+path+"\n\nArranca la ROM desde cero. En Armería, elige el arma y pulsa Select para cambiar de skin.","ROM lista",MessageBoxButton.OK,MessageBoxImage.Information);
    }
}
