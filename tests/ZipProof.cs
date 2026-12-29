using System;using System.Reflection;using System.IO;using System.Collections.Generic;using System.IO.Compression;using System.Diagnostics;
class ZipProof {
static int Main(){
var t=Assembly.LoadFrom("OKFile.exe").GetType("OKFile");var flags=BindingFlags.NonPublic;
var validate=t.GetMethod("ValidateItem",flags|BindingFlags.Static);var proofType=t.GetNestedType("ZipProof82",flags);
for(int i=0;i<8;i++){
var root=Directory.CreateDirectory(Guid.NewGuid().ToString("N")).FullName;
var dir=Directory.CreateDirectory(Path.Combine(root,"sound")).FullName;
var path=Path.Combine(dir,"asset.wav");var zip=dir+".zip";var data=new byte[i==0?16777216:4096];File.WriteAllBytes(path,data);
using(var f=File.Create(zip))using(var arc=new ZipArchive(f,ZipArchiveMode.Create))using(var stream=arc.CreateEntry("asset.wav").Open())stream.Write(data,0,data.Length);
var c=t.GetNestedType("Candidate",flags);var a=Activator.CreateInstance(c,new object[]{new FileInfo(zip)});c.GetField("kind").SetValue(a,"已解压 ZIP");
var proof=Activator.CreateInstance(proofType,true);var safe=new List<string>();
var sw=Stopwatch.StartNew();validate.Invoke(null,new object[]{a,safe,proof,false,System.Threading.CancellationToken.None});long first=sw.ElapsedMilliseconds;
var prior=File.GetLastWriteTimeUtc(path);System.Threading.Thread.Sleep(30);
if(i==1||i==2){if(i==2)File.Move(path,path+".old");data[0]=1;File.WriteAllBytes(path,data);File.SetLastWriteTimeUtc(path,prior);}
if(i==3)File.Move(path,path+".old");
if(i==4)safe.Add(dir);
if(i==5)File.SetLastWriteTimeUtc(path,prior.AddSeconds(10));
if(i==6)File.AppendAllText(zip,"x");
if(i==7){data[0]=1;File.WriteAllBytes(path,data);}
sw.Restart();bool ok=true;
try{validate.Invoke(null,new object[]{a,safe,i==7?null:proof,true,System.Threading.CancellationToken.None});}catch(TargetInvocationException e){if(!(e.InnerException is IOException))throw;ok=false;}
var fast=(bool)proofType.GetField("fast").GetValue(proof);
Console.WriteLine(i+" accepted="+ok+" fast="+fast+" ms="+first+"/"+sw.ElapsedMilliseconds);
if(ok!=(i==0||i==5)||fast!=(i==0))return i+1;
}return 0;}}

