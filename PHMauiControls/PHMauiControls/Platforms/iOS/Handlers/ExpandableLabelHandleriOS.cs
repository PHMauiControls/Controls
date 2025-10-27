using Microsoft.Maui.Handlers;
using PHMauiControls.Controls;
using UIKit;
using PHMauiControls.Enums;
using Microsoft.Maui.Platform;

namespace PHMauiControls.Platforms.iOS.Handlers;

public class ExpandableLabelHandleriOS : ViewHandler<ExpandableLabel, MauiLabel>
{
    public static IPropertyMapper<ExpandableLabel, ExpandableLabelHandleriOS> Mapper =
        new PropertyMapper<ExpandableLabel, ExpandableLabelHandleriOS>(ViewHandler.ViewMapper)
        {
            [nameof(ExpandableLabel.Text)] = MapText,
            [nameof(ExpandableLabel.MaxLines)] = MapMaxLines,
            [nameof(ExpandableLabel.ExpandButtonText)] = MapExpandButtonText,
            [nameof(ExpandableLabel.CollapseButtonText)] = MapCollapseButtonText,
            [nameof(ExpandableLabel.FontSize)] = MapFontSize,
            [nameof(ExpandableLabel.TextColor)] = MapTextColor,
            [nameof(ExpandableLabel.FontFamily)] = MapFontSize,
            [nameof(ExpandableLabel.FontAttributes)] = MapFontSize,
            [nameof(ExpandableLabel.FontWeight)] = MapFontSize,
            [nameof(ExpandableLabel.VerticalTextAlignment)] = MapVerticalAlignment,
            [nameof(ExpandableLabel.HorizontalTextAlignment)] = MapHorizontalAlignment,
            [nameof(ExpandableLabel.TextDecorations)] = MapDecorations,
            [nameof(ExpandableLabel.ExpandCollapseButtonColor)] = MapExpandCollapseButtonColor

        };

    private static void MapDecorations(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        var attrMod = handler.PlatformView.AttributedText?.WithDecorations(label.TextDecorations);
        if (attrMod != null)
        {
            handler.PlatformView.AttributedText = attrMod;
        }
    }

    private static void MapExpandCollapseButtonColor(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        handler.PlatformView.ExpandCollapseButtonTextColor = label.ExpandCollapseButtonColor.ToPlatform();
    }

    private static void MapHorizontalAlignment(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        switch (label.HorizontalTextAlignment)
        {
            case TextAlignment.Start:
                handler.PlatformView.TextAlignment = UITextAlignment.Left;
                break;
            case TextAlignment.Center:
                handler.PlatformView.TextAlignment = UITextAlignment.Center;
                break;
            case TextAlignment.End:
                handler.PlatformView.TextAlignment = UITextAlignment.Right;
                break;
        }
    }

    private static void MapVerticalAlignment(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        switch (label.VerticalTextAlignment)
        {
            case TextAlignment.Start:
                handler.PlatformView.VerticalAlignment = UIControlContentVerticalAlignment.Top;
                break;
            case TextAlignment.Center:
                handler.PlatformView.VerticalAlignment = UIControlContentVerticalAlignment.Center;
                break;
            case TextAlignment.End:
                handler.PlatformView.VerticalAlignment = UIControlContentVerticalAlignment.Bottom;
                break;
        }
    }

    private static void MapTextColor(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        handler.PlatformView.TextColor = label.TextColor.ToPlatform();
        handler.PlatformView.UpdateExpandCollanseButtonColor();
    }

    private static void MapFontSize(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        var fontManager = handler.GetRequiredService<IFontManager>();
        var font = fontManager.GetFont(Microsoft.Maui.Font.OfSize(label.FontFamily, label.FontSize, weight: GetFontWeight(label.FontWeight)), UIFont.LabelFontSize);
        handler.PlatformView.Font = font;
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

    private static void MapCollapseButtonText(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        handler.PlatformView.CollapseButtonText = label.CollapseButtonText;
    }

    private static void MapExpandButtonText(ExpandableLabelHandleriOS handler, ExpandableLabel label)
    {
        handler.PlatformView.ExpandButtonText = label.ExpandButtonText;
    }

    public ExpandableLabelHandleriOS() : base(Mapper)
    {
    }

    public override bool NeedsContainer =>
            VirtualView?.Background != null ||
            base.NeedsContainer;

    private static void MapText(ExpandableLabelHandleriOS handler, ExpandableLabel view)
    {
        handler.PlatformView?.UpdateTextPlainText(view.Text, view.MaxLines);
    }

    private static void MapMaxLines(ExpandableLabelHandleriOS handler, ExpandableLabel view)
    {
        handler.PlatformView?.UpdateMaxLines(view.Text, view.MaxLines);
    }

    protected override MauiLabel CreatePlatformView()
    {
        return new MauiLabel();
    }
}