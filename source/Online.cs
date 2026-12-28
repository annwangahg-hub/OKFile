using System;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Web.Script.Serialization;
partial class OKFile {
 public class ReleaseInfo {public string tag_name; public Asset[] assets;}
 public class Asset {public string name,digest,browser_download_url;}
 bool checking;
 async void Online(Form d,bool silent=false){
 if(checking)return;
 checking=true;
 string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".zip");
 string title=d.Text;
 try{
 if(!silent)d.Text="正在检查 GitHub 更新…";
 ServicePointManager.SecurityProtocol|=(SecurityProtocolType)3072;
 using(var c=new WebClient()){
 c.Headers["User-Agent"]="OKFile/"+AppVersion;
 using(var timeout=new System.Threading.CancellationTokenSource(60000))
 using(timeout.Token.Register(c.CancelAsync)){
 var json=await c.DownloadStringTaskAsync("https://api.github.com/repos/annwangahg-hub/OKFile/releases/latest");
 if(d.IsDisposed)return;
 var rel=new JavaScriptSerializer().Deserialize<ReleaseInfo>(json);
 Version v;
 if(!Version.TryParse(rel.tag_name.TrimStart('v'),out v)||rel.tag_name!="v"+v.ToString(3))throw new IOException("版本号无效");
 if(v<=new Version(AppVersion)){if(!silent)MessageBox.Show(d,"已是最新版本 "+AppVersion);return;}
 string name="OKFile-"+v+"-win64.zip";
 string url="https://github.com/annwangahg-hub/OKFile/releases/download/v"+v+"/"+name;
 var parts=Array.FindAll(rel.assets,x=>Array.IndexOf(core,x.name)>=0&&x.browser_download_url=="https://github.com/annwangahg-hub/OKFile/releases/download/v"+v+"/"+x.name&&x.digest!=null&&x.digest.StartsWith("sha256:")&&x.digest.Length==71);
 if(parts.Length==core.Length&&Array.TrueForAll(core,n=>Array.Exists(parts,x=>x.name==n))){
 if(MessageBox.Show(d,"发现 "+v+"，只下载有变化的组件并校验？","增量更新",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 d.Text="正在校验组件…";timeout.CancelAfter(120000);
 await Delta7(install,tmp,tmp+".parts",parts,(asset,dest)=>{c.Headers["User-Agent"]="OKFile/"+AppVersion;return c.DownloadFileTaskAsync(new Uri(asset.browser_download_url),dest);});
 if(!d.IsDisposed)Upgrade(d,false,tmp,v);return;}
 var a=Array.Find(rel.assets,x=>x.name==name&&x.browser_download_url==url);
 if(a==null||a.digest==null||!a.digest.StartsWith("sha256:"))throw new IOException("未找到带校验值的正式包");
 if(MessageBox.Show(d,"下载 OKFile "+v+" 并校验？","发现新版本",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 timeout.CancelAfter(120000);
 d.Text="正在下载 "+name;
 c.Headers["User-Agent"]="OKFile/"+AppVersion;
 await c.DownloadFileTaskAsync(new Uri(url),tmp);
 if(d.IsDisposed)return;
 using(File.Open(tmp,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(!String.Equals("sha256:"+HashFile(tmp),a.digest,StringComparison.OrdinalIgnoreCase))throw new IOException("校验失败");
 Upgrade(d,false,tmp,v);
 }
 }}
 }catch(Exception e){if(!silent&&!d.IsDisposed)MessageBox.Show(d,e.Message+"\r\n可稍后重试或选择本地更新包。","在线更新未完成");}
 finally{checking=false;if(!d.IsDisposed)d.Text=title;try{File.Delete(tmp);}catch(IOException){}}
 }
}


