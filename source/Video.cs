using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using W=System.Windows;
using C=System.Windows.Controls;
using M=System.Windows.Media;
using I=System.Windows.Media.Imaging;
partial class OKFile{
 static Image Image64(string path){
 try{return Image.FromFile(path);}
 catch(OutOfMemoryException){using(var f=File.OpenRead(path)){
 var image=I.BitmapDecoder.Create(f,I.BitmapCreateOptions.None,I.BitmapCacheOption.OnLoad).Frames[0];
 var encoder=new I.PngBitmapEncoder();encoder.Frames.Add(image);
 using(var ms=new MemoryStream()){encoder.Save(ms);ms.Position=0;using(var pic=Image.FromStream(ms))return new Bitmap(pic);}}}}
 void Video64(string path){
 var bg=new M.SolidColorBrush(M.Color.FromRgb(38,33,30));
 var win=new W.Window{Title="OKFile   /   "+Path.GetFileName(path),Width=880,Height=548,MinWidth=460,MinHeight=200,WindowStartupLocation=W.WindowStartupLocation.CenterScreen,Background=bg};
 var dock=new C.DockPanel();win.Content=dock;
 var controls=new C.DockPanel{Height=48,Margin=new W.Thickness(15,0,15,0)};
 C.DockPanel.SetDock(controls,C.Dock.Bottom);dock.Children.Add(controls);
 var video=new C.MediaElement{LoadedBehavior=C.MediaState.Manual,UnloadedBehavior=C.MediaState.Close,Stretch=M.Stretch.Uniform};
 var layer=new C.Grid();dock.Children.Add(layer);layer.Children.Add(video);
 var msg=new C.TextBlock{Text="正在打开…",Foreground=M.Brushes.Gainsboro,VerticalAlignment=W.VerticalAlignment.Center,HorizontalAlignment=W.HorizontalAlignment.Center,IsHitTestVisible=false};layer.Children.Add(msg);
 var play=new C.Button{Content="Ⅱ",Width=58,Height=30,Foreground=M.Brushes.White,Background=new M.SolidColorBrush(M.Color.FromRgb(58,52,49)),BorderThickness=new W.Thickness(0)};
 var time=new C.TextBlock{Foreground=M.Brushes.Gainsboro,VerticalAlignment=W.VerticalAlignment.Center,Margin=new W.Thickness(10,0,10,0)};
 var volume=new C.Slider{Minimum=0,Maximum=100,Value=65,Width=100,IsMoveToPointEnabled=true,VerticalAlignment=W.VerticalAlignment.Center};
 var pos=new C.Slider{Minimum=0,Maximum=1,IsMoveToPointEnabled=true,VerticalAlignment=W.VerticalAlignment.Center,Margin=new W.Thickness(0,0,15,0)};
 controls.Children.Add(play);controls.Children.Add(time);C.DockPanel.SetDock(volume,C.Dock.Right);controls.Children.Add(volume);controls.Children.Add(pos);
 var timer=new W.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
 bool playing=true,sync=false,ended=false;double duration=0;
 Action flip=()=>{if(playing){video.Pause();play.Content="▶";}else{if(ended)video.Position=TimeSpan.Zero;ended=false;video.Play();play.Content="Ⅱ";}playing=!playing;};
 play.Click+=(s,e)=>flip();video.MouseLeftButtonDown+=(s,e)=>flip();
 volume.ValueChanged+=(s,e)=>video.Volume=volume.Value/100;video.Volume=.65;
 win.MouseWheel+=(s,e)=>volume.Value+=Math.Sign(e.Delta)*8;
 pos.ValueChanged+=(s,e)=>{if(!sync&&duration>0){ended=false;video.Position=TimeSpan.FromSeconds(duration*pos.Value);}};
 timer.Tick+=(s,e)=>{if(pos.IsMouseCaptureWithin)return;sync=true;var t=video.Position.TotalSeconds;time.Text=Code6(t)+" / "+Code6(duration);if(duration>0)pos.Value=t/duration;sync=false;};
 video.MediaOpened+=(s,e)=>{duration=video.NaturalDuration.HasTimeSpan?video.NaturalDuration.TimeSpan.TotalSeconds:0;msg.Text=video.NaturalVideoWidth>0?"":Path.GetFileName(path);timer.Start();};
 video.MediaEnded+=(s,e)=>{ended=true;playing=false;play.Content="▶";};
 video.MediaFailed+=(s,e)=>{Error7("视频解码失败");timer.Stop();msg.Text="Windows 无法解码此媒体，请检查格式或系统解码器。";play.IsEnabled=false;};
 win.PreviewKeyDown+=(s,e)=>{if(e.Key==W.Input.Key.Space||e.Key==W.Input.Key.Escape){e.Handled=true;win.Close();}};
 win.Loaded+=(s,e)=>{var area=Screen.FromPoint(Cursor.Position).WorkingArea;var src=W.PresentationSource.FromVisual(win);var mat=src.CompositionTarget.TransformFromDevice;var center=mat.Transform(new W.Point(area.Left+area.Width/2,area.Top+area.Height/2));win.Left=center.X-win.ActualWidth/2;win.Top=center.Y-win.ActualHeight/2;video.Source=new Uri(Path.GetFullPath(path));video.Play();};
 win.Closed+=(s,e)=>{timer.Stop();video.Close();};win.ShowDialog();}
}

