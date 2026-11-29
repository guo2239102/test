using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HelloWorld;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private const int DwmUseImmersiveDarkMode = 20;

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static readonly Color Accent = Color.FromArgb(52, 120, 246);

    public MainForm()
    {
        Text = "Hello World";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24, 26, 33);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.None;
        MinimizeBox = true;

        // 让窗口大小由内容决定，避免不同 DPI 下固定像素导致的截断
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        MinimumSize = new Size(420, 240);
        DoubleBuffered = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(44, 34, 44, 32),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var greeting = new Label
        {
            Text = "Hello, World!",
            AutoSize = true,
            Margin = new Padding(0),
            Anchor = AnchorStyles.None,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
        };

        var subtitle = new Label
        {
            Text = "我的第一个 exe · 项目 test",
            AutoSize = true,
            Margin = new Padding(0, 10, 0, 0),
            Anchor = AnchorStyles.None,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Microsoft YaHei UI", 10F),
            ForeColor = Color.FromArgb(140, 147, 162),
        };

        var button = new Button
        {
            Text = "关闭",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(26, 9, 26, 9),
            Margin = new Padding(0),
            Anchor = AnchorStyles.None,
            FlatStyle = FlatStyle.Flat,
            BackColor = Accent,
            ForeColor = Color.White,
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 140, 255);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 96, 210);
        button.Click += (_, _) => Close();

        layout.Controls.Add(greeting, 0, 0);
        layout.Controls.Add(subtitle, 0, 1);
        layout.Controls.Add(button, 0, 3);
        Controls.Add(layout);

        AcceptButton = button;
        CancelButton = button;
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Close();
        };
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // 标题栏跟随暗色主题（Windows 10 1809+ / 11），失败时忽略。
        try
        {
            var enabled = 1;
            DwmSetWindowAttribute(Handle, DwmUseImmersiveDarkMode, ref enabled, sizeof(int));
        }
        catch
        {
            // 老系统不支持，无妨。
        }
    }
}
