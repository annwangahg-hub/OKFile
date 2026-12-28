#[no_mangle]
pub unsafe extern "C" fn category(p:*const u16,n:usize)->i32{
let s=String::from_utf16_lossy(std::slice::from_raw_parts(p,n)).to_lowercase();
let ext=s.rsplit('.').next().unwrap_or("");
if ["rpp","rpp-bak","uproject","wproj","wwu","unity","sln"].contains(&ext){return 1}
if ["wav","mp3","ogg","aiff","aif","flac","wem","m4a","opus","wma"].contains(&ext){return 2}
if ["mp4","mov","webm","avi","mkv","m4v"].contains(&ext){return 3}
if ["png","jpg","jpeg","webp","heic","gif","bmp","tiff"].contains(&ext){return 4}
if ["doc","docx","pdf","md","xlsx","xls","ppt","pptx","txt","csv"].contains(&ext){return 5}
if ["js","ts","html","css","cpp","cs","rs","py","lua","json","toml"].contains(&ext){return 6}
if ["zip","7z","rar","gz","tar","exe","msi","msix"].contains(&ext){return 7}
8
}
