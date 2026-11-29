# test

我的第一个 GitHub 项目，也是第一个 Windows 桌面程序。

## 效果

双击 `HelloWorld.exe`，会弹出一个窗口，中间大字显示 **Hello, World!**；
点「关闭」按钮、按 `Esc` 或 `Enter` 即可退出。

## 目录结构

```
test/
├── HelloWorld.csproj   # 项目配置（.NET 10 / WinForms）
├── Program.cs          # 全部程序代码
├── .gitignore
└── README.md
```

## 自己编译

需要 [.NET 10 SDK](https://dotnet.microsoft.com/download)。

```powershell
dotnet publish -c Release
```

产物路径：

```
bin\Release\net10.0-windows\win-x64\publish\HelloWorld.exe
```

这是一个**自包含单文件 exe**（约 47 MB），把 .NET 运行时一起打进去了，
所以拷到别的 Windows 电脑上也能直接双击运行，不需要另外装 .NET。

## 代码在做什么

- `Program.Main` 启动消息循环
- `MainForm` 画界面：一个 `TableLayoutPanel` 分四行（标题 / 副标题 / 间隔 / 按钮）
- 窗口用 `AutoSize` 由内容撑开，高 DPI 缩放下也不会截断文字
- `DwmSetWindowAttribute` 把标题栏调成暗色（老系统不支持会自动忽略）
- 界面全部用代码写，没有设计器文件，方便读

