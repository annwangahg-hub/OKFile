# OKFile 0.5.5
Windows x64 文件管理助手。解压到独立的可写目录后启动 OKFile.exe，保留同目录的 vault.dll。
旧版用户可在设置中选择完整 ZIP 本地升级。新版支持手动检查 GitHub Releases 正式版，核对 SHA-256 后确认安装，可回退上一版。程序未做发布者签名。
电脑清理中建议保留的普通文件可手动选择。请逐项核实路径和唯一副本，确认预览后才会移入回收站。
## 构建
在安装了 .NET Framework 4.8、Windows SDK 10.0.26100 和 Rust MSVC x64 工具链的 Windows 上进入 source 目录，执行 PowerShell 命令
```
rustc --edition=2021 --crate-type cdylib -O vault.rs -o vault.dll
.\build.ps1
```
