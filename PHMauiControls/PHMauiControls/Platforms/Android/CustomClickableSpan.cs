using Android.Text;
using Android.Text.Style;
using Microsoft.Maui.Platform;
using Color = Android.Graphics.Color;
using View = Android.Views.View;

namespace PHMauiControls.Platforms.Android;

public class CustomClickableSpan(Action onClickAction, Color color) : ClickableSpan
{
    public override void OnClick(View widget)
    {
        onClickAction?.Invoke();
    }

    public override void UpdateDrawState(TextPaint ds)
    {
        base.UpdateDrawState(ds);
        ds.Color = color; // Example: Set text color to blue
        ds.UnderlineText = true;
    }
}
