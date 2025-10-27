using CoreGraphics;
using Foundation;
using UIKit;

namespace PHMauiControls.Platforms.iOS;

public class SimpleExpandableLabeliOS : UILabel
{
    private string? _fullText;
    private int _initialMaxLines = 2;
    private UITapGestureRecognizer? _tap;
    private bool _isUpdatingText;

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value) return;
            _isExpanded = value;

            if (IsExpanded)
                SetExpand(_fullText ?? string.Empty);
            else
                SetCollapse(_fullText ?? string.Empty);
        }
    }
    private bool _isExpanded;

    public SimpleExpandableLabeliOS() => Initialize();

    public SimpleExpandableLabeliOS(CGRect frame) : base(frame) => Initialize();

    private void Initialize()
    {
        UserInteractionEnabled = true;
        Lines = 0;
        LineBreakMode = UILineBreakMode.WordWrap;
        _tap = new UITapGestureRecognizer(HandleTap);
        AddGestureRecognizer(_tap);
        if (Font == null)
        {
            Font = UIFont.SystemFontOfSize(12);
        }
    }


    private void HandleTap()
    {
        IsExpanded = !IsExpanded;
    }

    public void SetText(string text, int maxLines = 3)
    {
        _fullText = text ?? string.Empty;
        _initialMaxLines = Math.Max(1, maxLines);
        IsExpanded = false;
        UpdateText();
    }

    private void UpdateText()
    {
        if (string.IsNullOrEmpty(_fullText) || _isUpdatingText)
        {
            if (!_isUpdatingText)
                AttributedText = new NSAttributedString(string.Empty);
            return;
        }

        _isUpdatingText = true;

        SetCollapse(_fullText);

        // if (IsExpanded)
        // {
        //     Lines = 0;
        //     var expanded = _fullText + " Less";
        //     var expandedAttr = new NSMutableAttributedString(expanded, new UIStringAttributes
        //     {
        //         Font = Font,
        //         ForegroundColor = UIColor.Label
        //     });
        //     var lessRange = new NSRange(expanded.Length - 4, 4);
        //     expandedAttr.AddAttributes(new UIStringAttributes
        //     {
        //         ForegroundColor = UIColor.Blue
        //     }, lessRange);
        //     AttributedText = expandedAttr;
        //     SetNeedsLayout();
        // }
        // else
        // {
        //     Lines = _initialMaxLines;
        //     var truncated = CalculateTruncatedText(_fullText, _initialMaxLines);
        //     var collapsed = truncated + " More";
        //     var collapsedAttr = new NSMutableAttributedString(collapsed, new UIStringAttributes
        //     {
        //         Font = Font,
        //         ForegroundColor = UIColor.Label
        //     });
        //     var moreRange = new NSRange(collapsed.Length - 4, 4);
        //     collapsedAttr.AddAttributes(new UIStringAttributes
        //     {
        //         ForegroundColor = UIColor.Blue
        //     }, moreRange);
        //     AttributedText = collapsedAttr;
        //     SetNeedsLayout();
        // }

        _isUpdatingText = false;
        // SetNeedsLayout();
    }

    private void SetExpand(string text)
    {

        Lines = -1;
        var expanded = _fullText + " Less";
        var expandedAttr = new NSMutableAttributedString(expanded, new UIStringAttributes
        {
            Font = Font,
            ForegroundColor = UIColor.Label
        });
        var lessRange = new NSRange(expanded.Length - 4, 4);
        expandedAttr.AddAttributes(new UIStringAttributes
        {
            ForegroundColor = UIColor.Blue
        }, lessRange);
        AttributedText = expandedAttr;
        // SetNeedsLayout();
    }

    private void SetCollapse(string text)
    {
        _fullText = text;
        Lines = _initialMaxLines;
        var truncated = CalculateTruncatedText(_fullText, _initialMaxLines);
        var collapsed = truncated + " More";
        var collapsedAttr = new NSMutableAttributedString(collapsed, new UIStringAttributes
        {
            Font = Font,
            ForegroundColor = UIColor.Label
        });
        var moreRange = new NSRange(collapsed.Length - 4, 4);
        collapsedAttr.AddAttributes(new UIStringAttributes
        {
            ForegroundColor = UIColor.Blue
        }, moreRange);
        AttributedText = collapsedAttr;
        // SetNeedsLayout();
    }

    private string CalculateTruncatedText(string text, int maxLines)
    {
        if (Bounds.Width <= 0 || string.IsNullOrEmpty(text))
            return text;

        var font = Font ?? UIFont.SystemFontOfSize(12);
        var width = Bounds.Width;

        var attributed = new NSAttributedString(text, new UIStringAttributes { Font = font });

        using var textStorage = new NSTextStorage();
        textStorage.SetString(attributed);

        using var layoutManager = new NSLayoutManager();
        textStorage.AddLayoutManager(layoutManager);

        using var textContainer = new NSTextContainer(new CGSize(width, nfloat.MaxValue))
        {
            LineFragmentPadding = 0,
            LineBreakMode = LineBreakMode,
            MaximumNumberOfLines = 0
        };
        layoutManager.AddTextContainer(textContainer);

        // Force layout (GlyphRangeForTextContainer may not be available in some bindings; EnsureLayoutForTextContainer is sufficient)
        layoutManager.EnsureLayoutForTextContainer(textContainer);
        // Optional (if available in your SDK):
        // var glyphRange = layoutManager.GlyphRangeForTextContainer(textContainer);

        var lineEndCharacterIndices = new System.Collections.Generic.List<nint>();
        var fullGlyphRange = new NSRange(0, (nint)layoutManager.NumberOfGlyphs);
        layoutManager.EnumerateLineFragments(fullGlyphRange,
            (CGRect rect, CGRect rectangle, NSTextContainer container, NSRange range, out bool stop) =>
            {
                var charRange = layoutManager.GetCharacterRange(range);
                lineEndCharacterIndices.Add(charRange.Location + charRange.Length);
                if (lineEndCharacterIndices.Count >= maxLines)
                {
                    stop = true;
                }
                else
                {
                    stop = false;
                }

            });
        //layoutManager.EnumerateLineFragments(fullGlyphRange,(rect, usedRect, container, glyphRange, out stop) =>
        //{
        //    var charRange = layoutManager.GetCharacterRange(glyphRange);
        //    lineEndCharacterIndices.Add(charRange.Location + charRange.Length);
        //    if (lineEndCharacterIndices.Count >= maxLines)
        //        stop = true;
        //});

        if (lineEndCharacterIndices.Count < maxLines)
            return text;

        var cutIndex = lineEndCharacterIndices[^1];
        if (cutIndex <= 0 || cutIndex >= text.Length)
            return text;

        var truncated = text.Substring(0, ((int)cutIndex - 10)).TrimEnd();
        if (truncated.Length < text.Length)
            truncated += " …";

        return truncated;
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        // if (!IsExpanded && _fullText != null)
        //     UpdateText();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _tap != null)
        {
            RemoveGestureRecognizer(_tap);
            _tap.Dispose();
            _tap = null;
        }
        base.Dispose(disposing);
    }
}