using System;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Web.Script.Serialization;
partial class OKFile {
 public class ReleaseInfo {public string tag_name; public Asset[] assets;}
 public class Asset {public string name,digest,browser_download_url;}
 internal static async System.Threading.Tasks.Task<ReleaseInfo> Query73(Func<string,System.Threading.Tasks.Task<string>> get){
 Exception last=null;
 foreach(string url in new[]{"https://api.github.com/repos/annwangahg-hub/OKFile/releases/latest","https://github.com/annwangahg-hub/OKFile/releases/latest/download/latest.json","https://raw.githubusercontent.com/annwangahg-hub/OKFile/main/latest.json"}){
 try{
 var r=new JavaScriptSerializer().Deserialize<ReleaseInfo>(await get(url));
 if(r!=null&&r.tag_name!=null&&r.assets!=null&&r.assets.Length>0)return r;
 last=new IOException("版本信息不完整");
 }catch(WebException ex){last=ex;if(ex.Response!=null)ex.Response.Close();}
 catch(ArgumentException ex){last=ex;}
 catch(InvalidOperationException ex){last=ex;}
 }
 throw new IOException("三个版本查询通道均失败。"+last.Message);
 }
 bool checking,backgroundCheck; int checkId;
 async void Online(Form d,bool silent=false){
 if(checking){if(silent)return;if(!backgroundCheck){MessageBox.Show(d,"正在检查或安装更新，请稍候。","在线更新");return;}}
 int request=++checkId; backgroundCheck=silent;
 Button trigger=null;
 foreach(Control control in d.Controls)if(control is Button&&control.Text=="检查在线更新"){trigger=(Button)control;break;}
 checking=true;
 string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".zip");
 string title=d.Text,phase="查询版本";
 try{
 if(trigger!=null){trigger.Enabled=false;trigger.Text="正在检查…";}
 if(!silent)d.Text="正在检查 GitHub 更新…";
 ServicePointManager.SecurityProtocol|=(SecurityProtocolType)3072;
 using(var c=new WebClient()){
 c.Headers["User-Agent"]="OKFile/"+AppVersion;
 using(var timeout=new System.Threading.CancellationTokenSource(60000))
 using(timeout.Token.Register(c.CancelAsync)){
 var rel=await Query73(async address=>{using(var client=new WebClient()){client.Headers["User-Agent"]="OKFile/"+AppVersion;using(var limit=new System.Threading.CancellationTokenSource(12000))using(limit.Token.Register(client.CancelAsync)){try{return await client.DownloadStringTaskAsync(address);}catch(OperationCanceledException){throw new WebException("查询超时");}}}});
 if(request!=checkId||d.IsDisposed)return;
 
 backgroundCheck=false;
 Version v;
 if(!Version.TryParse(rel.tag_name.TrimStart('v'),out v)||rel.tag_name!="v"+v.ToString(3))throw new IOException("版本号无效");
 if(v<=new Version(AppVersion)){if(!silent)MessageBox.Show(d,"已是最新版本 "+AppVersion);return;}
 string name="OKFile-"+v+"-win64.zip";
 string url="https://github.com/annwangahg-hub/OKFile/releases/download/v"+v+"/"+name;
 var parts=Array.FindAll(rel.assets,x=>Array.IndexOf(core,x.name)>=0&&x.browser_download_url=="https://github.com/annwangahg-hub/OKFile/releases/download/v"+v+"/"+x.name&&x.digest!=null&&x.digest.StartsWith("sha256:")&&x.digest.Length==71);
 if(parts.Length==core.Length&&Array.TrueForAll(core,n=>Array.Exists(parts,x=>x.name==n))){
 if(MessageBox.Show(d,"发现 "+v+"，只下载有变化的组件并校验？","增量更新",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 d.Text="正在校验组件…";timeout.CancelAfter(120000);
 phase="下载组件";bool ready=false;try{await Delta7(install,tmp,tmp+".parts",parts,(asset,dest)=>{c.Headers["User-Agent"]="OKFile/"+AppVersion;return c.DownloadFileTaskAsync(new Uri(asset.browser_download_url),dest);});ready=true;}catch(WebException ex){if(ex.Response!=null)ex.Response.Close();if(request!=checkId||d.IsDisposed)return;}if(ready){phase="安装组件";
 if(!d.IsDisposed)Upgrade(d,false,tmp,v);return;}}
 var a=Array.Find(rel.assets,x=>x.name==name&&x.browser_download_url==url);
 if(a==null||a.digest==null||!a.digest.StartsWith("sha256:"))throw new IOException("未找到带校验值的正式包");
 if(MessageBox.Show(d,(phase=="下载组件"?"组件下载失败，改用完整包。":"")+"下载 OKFile "+v+" 并校验？","发现新版本",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 timeout.CancelAfter(120000);
 phase="下载完整包";d.Text="正在下载 "+name;
 c.Headers["User-Agent"]="OKFile/"+AppVersion;
 await c.DownloadFileTaskAsync(new Uri(url),tmp);
 if(request!=checkId||d.IsDisposed)return;
 using(File.Open(tmp,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(!String.Equals("sha256:"+HashFile(tmp),a.digest,StringComparison.OrdinalIgnoreCase))throw new IOException("校验失败");
 phase="安装完整包";Upgrade(d,false,tmp,v);
 }
 }}
 }catch(Exception e){if(!silent&&!d.IsDisposed){if(MessageBox.Show(d,phase+"失败。"+e.Message+"\r\n打开 GitHub 正式版页面手动下载 ZIP？","在线更新未完成",MessageBoxButtons.YesNo)==DialogResult.Yes)try{System.Diagnostics.Process.Start("https://github.com/annwangahg-hub/OKFile/releases/latest");}catch(System.ComponentModel.Win32Exception){MessageBox.Show(d,"请访问 github.com/annwangahg-hub/OKFile/releases/latest");}}}
 finally{if(request==checkId){checking=false;backgroundCheck=false;}if(!d.IsDisposed&&!silent){d.Text=title;if(trigger!=null){trigger.Text="检查在线更新";trigger.Enabled=true;}}try{File.Delete(tmp);}catch(IOException){}}
 }
}



