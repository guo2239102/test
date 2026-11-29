# test

我的第一个 GitHub 项目，包含两个平台的 Hello World：

| 平台 | 源码 | 产物 |
|---|---|---|
| Windows | `Program.cs`（WinForms） | `HelloWorld.exe` |
| Android | `android/`（.NET for Android） | `HelloWorld.apk` |

两边都是同一个界面：深色背景、大字 **Hello, World!**、副标题「我的第一个 exe · 项目 test」、
一个「关闭」按钮（点一下退出）。

## 安卓版

- 包名 `com.guo2239102.helloworld`，版本 1.0
- minSdk 21（Android 5.0+），targetSdk 36
- 架构：`arm64-v8a`（真机）+ `x86_64`（模拟器），APK 约 7 MB
- 用 RSA 2048 证书签名，可直接侧载安装

安装方式：把 `HelloWorld.apk` 传到手机（微信/网盘/USB 均可），点开允许「安装未知来源应用」。

也可以在仓库的 **Releases** 页面直接下载。

### 模拟器调试

本机已配好 Android 模拟器（WHPX 硬件加速，实测冷启动约 3 分钟）：

| 项 | 值 |
|---|---|
| AVD 名称 | `hello`（Pixel 7 / Android 16 / API 36，x86_64） |
| AVD 位置 | `E:\developtools\android-avd`（`ANDROID_AVD_HOME`） |
| 模拟器 | `E:\developtools\android-sdk\emulator\emulator.exe` |
| adb | `E:\developtools\android-sdk\platform-tools\adb.exe` |

一键调试脚本：

```powershell
.\debug-android.ps1          # 编译 + 启动模拟器 + 安装 + 打开
.\debug-android.ps1 -NoBuild # 跳过编译
.\debug-android.ps1 -Log     # 打开后持续看 logcat
```

手动操作：

```powershell
$adb = "E:\developtools\android-sdk\platform-tools\adb.exe"
& $adb devices
& $adb -s emulator-5554 install -r android\dist\com.guo2239102.helloworld-Signed.apk
& $adb -s emulator-5554 shell monkey -p com.guo2239102.helloworld -c android.intent.category.LAUNCHER 1
& $adb -s emulator-5554 logcat -s monodroid:V mono-rt:V DOTNET:V AndroidRuntime:E
```

> 注意：环境里可能同时存在其他 adb 设备（例如 `192.168.83.217:5555`），
> 命令要显式带 `-s emulator-5554`，否则 adb 会报 `more than one device`。

### 自己打包


```powershell
powershell -ExecutionPolicy Bypass -File .\build-apk.ps1
```

产物在 `android\dist\com.guo2239102.helloworld-Signed.apk`。

## Windows 版

双击 `HelloWorld.exe` 即弹出窗口；点「关闭」、按 `Esc` 或 `Enter` 退出。

### 自己编译

```powershell
dotnet publish -c Release
```

产物：`bin\Release\net10.0-windows\win-x64\publish\HelloWorld.exe`（自包含单文件，约 47 MB，
拷到别的 Windows 电脑也能直接运行）。

## 目录结构

```
test/
├── HelloWorld.csproj          # Windows 版工程
├── Program.cs                 # Windows 版代码
├── build-apk.ps1              # 安卓一键打包脚本
├── android/
│   ├── HelloWorld.Android.csproj
│   ├── MainActivity.cs        # 安卓版代码（纯代码写界面）
│   ├── Properties/AndroidManifest.xml
│   ├── Resources/mipmap-*/    # 启动器图标
│   └── keys/hello.keystore    # 签名密钥（已 gitignore）
├── .gitignore
└── README.md
```

## 本机开发环境

工具链都装在 E 盘（C 盘空间紧张）：

| 工具 | 路径 | 环境变量 |
|---|---|---|
| .NET SDK 10.0.404 | `E:\developtools\dotnet` | `DOTNET_ROOT` |
| JDK 17 | `E:\developtools\jdk-17` | `JAVA_HOME` |
| Android SDK | `E:\developtools\android-sdk` | `ANDROID_HOME` / `ANDROID_SDK_ROOT` |
| NuGet 包缓存 | `E:\developtools\nuget-packages` | `NUGET_PACKAGES` |
| NuGet HTTP 缓存 | `E:\developtools\nuget-http-cache` | `NUGET_HTTP_CACHE_PATH` |

.NET SDK 是**免安装（file-based）布局**：没有 MSI / 注册表记录，`PATH` 和 `DOTNET_ROOT` 都指向
`E:\developtools\dotnet`。因此**不要**用 `winget upgrade/uninstall` 管理它，升级方式：

```powershell
# 升级 .NET SDK（会自动覆盖到 E 盘，保留 workload 记录）
Invoke-WebRequest https://dot.net/v1/dotnet-install.ps1 -OutFile dotnet-install.ps1
.\dotnet-install.ps1 -Channel 10.0 -InstallDir E:\developtools\dotnet
dotnet workload install android   # 升级后重新补齐 workload

# 升级 Android SDK
E:\developtools\android-sdk\cmdline-tools\latest\bin\sdkmanager.bat `
  --sdk_root=E:\developtools\android-sdk --package_file=packages.txt
```


## 安卓签名

`android/keys/hello.keystore`（PKCS12，别名 `helloworld`，密码 `helloworld123`）不提交到仓库。
丢了也不要紧，重新生成即可 —— 但手机上已装的应用必须先卸载才能覆盖安装。

```powershell
keytool -genkeypair -v -keystore android\keys\hello.keystore -alias helloworld `
  -keyalg RSA -keysize 2048 -validity 10000 -storetype PKCS12 `
  -storepass helloworld123 -keypass helloworld123 `
  -dname "CN=Hello World, OU=test, O=test, L=Beijing, ST=Beijing, C=CN"
```
