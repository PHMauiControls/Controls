using Android.Graphics;
using Android.Text;
using Android.Widget;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using PHMauiControls.Controls;
using PHMauiControls.Enums;
using ALayout = Android.Text.Layout;
using AMethod = Android.Text.Method;
using AView = Android.Views;
using Font = Microsoft.Maui.Font;

namespace PHMauiControls.Platforms.Android.Handlers;

public class ExpandableLabelHandlerAndroid : ViewHandler<ExpandableLabel, ExpandableLabelAndroid>
{
    private static bool _isExpanded = false;

    public static IPropertyMapper<ExpandableLabel, ExpandableLabelHandlerAndroid> Mapper =
        new PropertyMapper<ExpandableLabel, ExpandableLabelHandlerAndroid>(ViewHandler.ViewMapper)
        {
            [nameof(ExpandableLabel.Text)] = MapText,
            [nameof(ExpandableLabel.MaxLines)] = MapMaxLines,
            [nameof(ExpandableLabel.FontSize)] = MapFontSize,
            [nameof(ExpandableLabel.TextColor)] = MapTextColor,
            [nameof(ExpandableLabel.FontFamily)] = MapFontSize,
            [nameof(ExpandableLabel.FontAttributes)] = MapFontSize,
            [nameof(ExpandableLabel.FontWeight)] = MapFontSize,
            [nameof(ExpandableLabel.VerticalTextAlignment)] = MapVerticalAlignment,
            [nameof(ExpandableLabel.HorizontalTextAlignment)] = MapHorizontalAlignment,
            [nameof(ExpandableLabel.TextDecorations)] = MapLineBreakMode,
        };

    private static void MapLineBreakMode(ExpandableLabelHandlerAndroid handler, ExpandableLabel label)
    {
        var textDecorations = label.TextDecorations;

        if ((textDecorations & TextDecorations.Strikethrough) == 0)
            handler.PlatformView.PaintFlags &= ~PaintFlags.StrikeThruText;
        else
            handler.PlatformView.PaintFlags |= PaintFlags.StrikeThruText;

        if ((textDecorations & TextDecorations.Underline) == 0)
            handler.PlatformView.PaintFlags &= ~PaintFlags.UnderlineText;
        else
            handler.PlatformView.PaintFlags |= PaintFlags.UnderlineText;
    }

    private static void MapVerticalAlignment(ExpandableLabelHandlerAndroid handler, ExpandableLabel label)
    {
        handler.PlatformView.UpdateVerticalAlignment(label.VerticalTextAlignment);
    }

    private static void MapHorizontalAlignment(ExpandableLabelHandlerAndroid handler, ExpandableLabel label)
    {
        handler.PlatformView.Gravity = AView.GravityFlags.Top | label.HorizontalTextAlignment.ToHorizontalGravityFlags();
    }

    private static void MapTextColor(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        handler.PlatformView.SetTextColor(view.TextColor.ToPlatform());
    }


    public ExpandableLabelHandlerAndroid() : base(Mapper)
    {
    }

    protected override ExpandableLabelAndroid CreatePlatformView()
    {
        return new ExpandableLabelAndroid(Context);
    }

    private static void MapText(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        handler.PlatformView?.SetText(view.Text, TextView.BufferType.Spannable);

        handler?.PlatformView?.Post(() =>
        {
            if (handler.PlatformView?.LineHeight > view.MaxLines)
            {
                CollapseText(handler, view);
            }

        });
    }

    private static void MapFontSize(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        var fontManager = handler.GetRequiredService<IFontManager>();

        var font = fontManager.GetFontSize(Font.OfSize(view.FontFamily, view.FontSize, GetFontWeight(view.FontWeight), enableScaling: false).WithAttributes(view.FontAttributes));

        handler.PlatformView?.SetTextSize(font.Unit, font.Value);
    }

    private static FontWeight GetFontWeight(TextFontWeight fontWeight)
    {
        switch (fontWeight)
        {
            case TextFontWeight.FontWeight200:
                return FontWeight.Ultralight;
            case TextFontWeight.FontWeight300:
                return FontWeight.Light;
            case TextFontWeight.FontWeight400:
                return FontWeight.Regular;
            case TextFontWeight.FontWeight500:
                return FontWeight.Medium;
        }

        return FontWeight.Thin;
    }

    private static void MapMaxLines(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        handler.PlatformView.SetMaxLines(view.MaxLines);
    }

    private static StaticLayout BuildStaticLayout(string text, TextView tv, ExpandableLabel view)
    {
#pragma warning disable CA1416
        var width = Math.Max(0, tv.Width - tv.PaddingLeft - tv.PaddingRight);
        return StaticLayout.Builder.Obtain(text, 0, text.Length, tv.Paint, width)
            .SetAlignment(ALayout.Alignment.AlignNormal)
            .SetIncludePad(tv.IncludeFontPadding)
            .SetLineSpacing(tv.LineSpacingExtra, tv.LineSpacingMultiplier)
            .SetEllipsize(null)
            .Build();
#pragma warning restore CA1416
    }

    private static void CollapseText(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        handler.PlatformView.SetLines(view.MaxLines);

        string text = view.Text;

        var layout = BuildStaticLayout(text, handler.PlatformView, view);

        int targetLine = view.MaxLines - 1;

        int lineStart = layout.GetLineStart(targetLine);
        int lineEnd = layout.GetLineEnd(targetLine);
        string ellipsis = "...";

        int cutIndex = lineEnd;
        var paint = handler.PlatformView.Paint;
        int availableWidth = handler.PlatformView.Width - handler.PlatformView.PaddingLeft - handler.PlatformView.PaddingRight;
        string candidate;
        string suffix = ellipsis + view.ExpandButtonText;

        do
        {
            cutIndex--;
            if (cutIndex <= lineStart) break;
            candidate = text.Substring(0, cutIndex).TrimEnd();
        }
        while (cutIndex > lineStart &&
               MeasureLastLineWidth(candidate, paint, lineStart, suffix) > availableWidth);

        // Final visible portion
        var visible = text.Substring(0, Math.Max(cutIndex, lineStart)).TrimEnd();
        var finalText = visible + suffix;

        var spannable = new SpannableString(finalText);

        int expandStart = finalText.Length - view.ExpandButtonText.Length;
        var clickSpan = new CustomClickableSpan(() => ExpandedText(handler, view), view.ExpandCollapseButtonColor.ToPlatform())
        {
        };

        spannable.SetSpan(clickSpan, expandStart, finalText.Length, SpanTypes.ExclusiveExclusive);

        handler.PlatformView.SetMaxLines(view.MaxLines);
        handler.PlatformView.SetText(spannable, TextView.BufferType.Spannable);
        handler.PlatformView.MovementMethod = AMethod.LinkMovementMethod.Instance;
        _isExpanded = false;
    }

    private static float MeasureLastLineWidth(string candidate, TextPaint paint, int lastLineStart, string suffix)
    {
        // Only measure the last line segment + suffix
        string lastLineSegment = candidate.Substring(lastLineStart);
        return paint.MeasureText(lastLineSegment + suffix);
    }


    private static void ExpandedText(ExpandableLabelHandlerAndroid handler, ExpandableLabel view)
    {
        string text = view.Text;

        var collapseToken = $" {view.CollapseButtonText}";
        var fullWithToken = text + collapseToken;

        var spannable = new SpannableString(fullWithToken);
        int collapseStart = fullWithToken.Length - view.CollapseButtonText.Length;

        var clickSpan = new CustomClickableSpan(() => CollapseText(handler, view), view.ExpandCollapseButtonColor.ToPlatform());
        spannable.SetSpan(clickSpan, collapseStart, fullWithToken.Length, SpanTypes.ExclusiveExclusive);

        handler.PlatformView.SetMaxLines(int.MaxValue);
        handler.PlatformView.SetText(spannable, TextView.BufferType.Spannable);
        handler.PlatformView.MovementMethod = AMethod.LinkMovementMethod.Instance;
        _isExpanded = true;
    }
}

public static class AlignmentExtensions
{
    public static AView.GravityFlags ToHorizontalGravityFlags(this TextAlignment alignment)
    {
        return alignment switch
        {
            TextAlignment.Start => AView.GravityFlags.Start,
            TextAlignment.Center => AView.GravityFlags.CenterHorizontal,
            TextAlignment.End => AView.GravityFlags.End,
            _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, null)
        };
    }
}