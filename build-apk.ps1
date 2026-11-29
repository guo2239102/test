# 一键打包安卓 APK
# 用法:  powershell -ExecutionPolicy Bypass -File .\build-apk.ps1
$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$jdk  = "E:\developtools\jdk-17"
$sdk  = "E:\developtools\android-sdk"

$env:JAVA_HOME        = $jdk
$env:ANDROID_HOME     = $sdk
$env:ANDROID_SDK_ROOT = $sdk
$env:DOTNET_ROOT      = "E:\developtools\dotnet"
$env:Path             = "E:\developtools\dotnet;$jdk\bin;" + $env:Path

$keystore = Join-Path $root "android\keys\hello.keystore"
if (-not (Test-Path $keystore)) {
    throw "缺少签名密钥 $keystore（见 README 里的 keytool 命令）"
}

$out = Join-Path $root "android\dist"

dotnet publish (Join-Path $root "android\HelloWorld.Android.csproj") `
    -c Release -f net10.0-android -o $out `
    -p:AndroidSdkDirectory="$sdk" `
    -p:JavaSdkDirectory="$jdk" `
    -p:AndroidPackageFormat=apk `
    -p:AndroidKeyStore=true `
    -p:AndroidSigningKeyStore="$keystore" `
    -p:AndroidSigningKeyAlias="helloworld" `
    -p:AndroidSigningKeyPass="helloworld123" `
    -p:AndroidSigningStorePass="helloworld123"

if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码 $LASTEXITCODE" }

$apk = Get-ChildItem $out -Filter "*.apk" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $apk) { throw "没有生成 APK，检查上面的输出" }

Write-Host ""
Write-Host "APK: $($apk.FullName)" -ForegroundColor Green
Write-Host ("大小: {0:N1} MB" -f ($apk.Length / 1MB))
