# 安卓模拟器调试一键脚本
#   .\debug-android.ps1            编译 + 启动模拟器 + 安装 + 打开 App
#   .\debug-android.ps1 -NoBuild   跳过编译，直接装现有的 APK
#   .\debug-android.ps1 -Log       打开 App 后持续输出 logcat
param(
    [switch]$NoBuild,
    [switch]$Log
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$sdk  = "E:\developtools\android-sdk"
$avdHome = "E:\developtools\android-avd"

$env:ANDROID_HOME     = $sdk
$env:ANDROID_SDK_ROOT = $sdk
$env:ANDROID_AVD_HOME = $avdHome
$env:JAVA_HOME        = "E:\developtools\jdk-17"
$env:Path             = "E:\developtools\dotnet;E:\developtools\jdk-17\bin;$sdk\platform-tools;" + $env:Path

$adb      = Join-Path $sdk "platform-tools\adb.exe"
$emulator = Join-Path $sdk "emulator\emulator.exe"
$apk      = Join-Path $root "android\dist\com.guo2239102.helloworld-Signed.apk"

if (-not $NoBuild) {
    & (Join-Path $root "build-apk.ps1")
    if ($LASTEXITCODE -ne 0) { throw "编译失败" }
}

if (-not (Test-Path $apk)) { throw "找不到 APK: $apk" }

# 1) 没有模拟器在跑就启动一个
$running = & $adb devices | Select-String "emulator-\d+\s+device"
if (-not $running) {
    Write-Host "启动模拟器 hello ..." -ForegroundColor Cyan
    Start-Process -FilePath $emulator -ArgumentList "-avd", "hello", "-no-snapshot", "-no-boot-anim"
    & $adb wait-for-device
    Write-Host "等待系统启动完成 ..." -ForegroundColor Cyan
    do {
        Start-Sleep -Seconds 2
        $boot = (& $adb shell getprop sys.boot_completed 2>$null | Out-String).Trim()
    } while ($boot -ne "1")
    Start-Sleep -Seconds 2
}

# 2) 安装并启动
Write-Host "安装 APK ..." -ForegroundColor Cyan
& $adb install -r $apk
Write-Host "启动 App ..." -ForegroundColor Cyan
& $adb shell monkey -p com.guo2239102.helloworld -c android.intent.category.LAUNCHER 1 | Out-Null

Write-Host ""
Write-Host "完成。设备列表：" -ForegroundColor Green
& $adb devices

if ($Log) {
    Write-Host "logcat（Ctrl+C 退出）..." -ForegroundColor Cyan
    & $adb logcat -v time "monodroid:V" "mono-rt:V" "DOTNET:V" "AndroidRuntime:E" "*:S"
}
