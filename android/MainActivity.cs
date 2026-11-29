using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace HelloWorld.Droid;

[Activity(Label = "Hello World", MainLauncher = true, Theme = "@android:style/Theme.Material.NoActionBar")]
public class MainActivity : Activity
{
    private static readonly Color Background = Color.Rgb(24, 26, 33);
    private static readonly Color Accent = Color.Rgb(52, 120, 246);
    private static readonly Color Subtle = Color.Rgb(140, 147, 162);

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        root.SetGravity(GravityFlags.Center);
        root.SetBackgroundColor(Background);
        var pad = Dp(28);
        root.SetPadding(pad, pad, pad, pad);

        var greeting = new TextView(this) { Text = "Hello, World!" };
        greeting.SetTextSize(Android.Util.ComplexUnitType.Sp, 34f);
        greeting.SetTypeface(Typeface.Create("sans-serif", TypefaceStyle.Bold), TypefaceStyle.Bold);
        greeting.SetTextColor(Color.White);
        greeting.Gravity = GravityFlags.Center;

        var subtitle = new TextView(this) { Text = "我的第一个 APK · 项目 test" };
        subtitle.SetTextSize(Android.Util.ComplexUnitType.Sp, 14f);
        subtitle.SetTextColor(Subtle);
        subtitle.Gravity = GravityFlags.Center;
        var subtitleTop = Dp(14);
        subtitle.SetPadding(0, subtitleTop, 0, 0);

        var close = new Button(this) { Text = "关闭" };
        close.SetTextColor(Color.White);
        close.SetTextSize(Android.Util.ComplexUnitType.Sp, 15f);
        close.SetTypeface(Typeface.Create("sans-serif", TypefaceStyle.Bold), TypefaceStyle.Bold);
        var shape = new GradientDrawable();
        shape.SetColor(Accent);
        shape.SetCornerRadius(Dp(10));
        close.Background = shape;
        var hp = Dp(34);
        var vp = Dp(12);
        close.SetPadding(hp, vp, hp, vp);
        close.Click += (_, _) => Finish();

        root.AddView(greeting, MatchWrap());
        root.AddView(subtitle, MatchWrap());
        root.AddView(new Space(this), new LinearLayout.LayoutParams(1, Dp(26)));
        root.AddView(close, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent)
        {
            Gravity = GravityFlags.CenterHorizontal,
        });

        SetContentView(root);
    }

    private static LinearLayout.LayoutParams MatchWrap() =>
        new(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);

    private int Dp(int value) => (int)(value * (Resources?.DisplayMetrics?.Density ?? 1f));
}
