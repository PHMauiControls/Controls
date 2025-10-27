using CoreGraphics;
using Foundation;
using UIKit;
using RectangleF = CoreGraphics.CGRect;
using SizeF = CoreGraphics.CGSize;


namespace PHMauiControls.Platforms.iOS
{
    public class MauiLabel : UILabel
    {
        private UIColor _expandCollapseButtonTextColor = UIColor.Blue;
        private NSRange? _actionTextRange;
        private string? _expandButtonText = "More";
        private string? _collapseButtonText = "Less";
        private int _initialMaxLines = 2;
        private string? _fullText;
        private bool _isUpdatingLayout = false;
        private bool _isUpdatingText = false;
        private UIControlContentVerticalAlignment _verticalAlignment;
        private bool _isExpanded;

        public UIEdgeInsets TextInsets { get; set; }
        public UIControlContentVerticalAlignment VerticalAlignment
        {
            get => _verticalAlignment;
            set
            {
                _verticalAlignment = value;
                SetNeedsDisplay();
            }
        }

        public UIColor ExpandCollapseButtonTextColor
        {
            get => _expandCollapseButtonTextColor;
            set
            {
                if (_expandCollapseButtonTextColor == value) return;
                _expandCollapseButtonTextColor = value;
                if (!IsExpanded)
                {
                    SetCollapse(_fullText ?? string.Empty, _initialMaxLines);
                }
                else
                {
                    SetExpand(_fullText ?? string.Empty);
                }
            }
        }

        public string? ExpandButtonText
        {
            get => _expandButtonText;
            set
            {
                if (_expandButtonText == value) return;
                _expandButtonText = value;
                if (!IsExpanded)
                {
                    SetCollapse(_fullText ?? string.Empty, _initialMaxLines);
                }
            }
        }

        public string? CollapseButtonText
        {
            get => _collapseButtonText;
            set
            {
                if (_collapseButtonText == value) return;
                _collapseButtonText = value;
                if (IsExpanded)
                {
                    SetExpand(_fullText ?? string.Empty);
                }
            }
        }

        public void UpdateExpandCollanseButtonColor()
        {
            if (IsExpanded)
            {
                SetExpand(_fullText ?? string.Empty);
            }
            else
            {
                SetCollapse(_fullText ?? string.Empty, _initialMaxLines);
            }
        }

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
                    SetCollapse(_fullText ?? string.Empty, _initialMaxLines);
            }
        }

        public void UpdateTextPlainText(string text, int maxLines)
        {
            Text = text ?? string.Empty;
            Font = UIFont.SystemFontOfSize(12);
            Lines = 0;
        }

        public void UpdateMaxLines(string text, int maxLines)
        {
            AttributedText = new NSAttributedString(text);
            _fullText = text ?? string.Empty;
            _initialMaxLines = Math.Max(1, maxLines);
        }

        public override void DrawText(RectangleF rect)
        {
            rect = TextInsets.InsetRect(rect);

            if (_verticalAlignment != UIControlContentVerticalAlignment.Center
                && _verticalAlignment != UIControlContentVerticalAlignment.Fill)
            {
                rect = AlignVertical(rect);
            }

            base.DrawText(rect);
        }

        private void SetExpand(string text)
        {
            Lines = 0;
            var expanded = text + $" {CollapseButtonText}";
            LineBreakStrategy = NSLineBreakStrategy.None;

            var expandedAttr = new NSMutableAttributedString(expanded, new UIStringAttributes
            {
                Font = Font,
                ForegroundColor = TextColor
            });

            var lessRange = new NSRange(expanded.Length - CollapseButtonText.Length, CollapseButtonText.Length);
            expandedAttr.AddAttributes(new UIStringAttributes
            {
                ForegroundColor = ExpandCollapseButtonTextColor

            }, lessRange);

            _actionTextRange = lessRange;
            AttributedText = expandedAttr;
            SetNeedsLayout();
        }

        public override void TouchesEnded(NSSet touches, UIEvent? evt)
        {
            base.TouchesEnded(touches, evt);

            if (_actionTextRange == null || AttributedText == null)
                return;

            var touch = touches.AnyObject as UITouch;
            if (touch == null)
                return;

            var location = touch.LocationInView(this);

            int charIndex = GetCharacterIndexAtPoint(location);

            if (charIndex != -1 && IsLocationInRange(charIndex, _actionTextRange.Value))
            {
                IsExpanded = !IsExpanded;
            }
        }

        private bool IsLocationInRange(int location, NSRange range)
        {
            return location >= range.Location && location < (range.Location + range.Length);
        }

        private int GetCharacterIndexAtPoint(CGPoint point)
        {
            if (AttributedText == null)
            {
                return -1;
            }

            var textStorage = new NSTextStorage();
            textStorage.SetString(AttributedText);

            var layoutManager = new NSLayoutManager();
            textStorage.AddLayoutManager(layoutManager);

            var textContainer = new NSTextContainer(Bounds.Size)
            {
                LineFragmentPadding = 0,
                MaximumNumberOfLines = (nuint)(Lines <= 0 ? 0 : Lines),
                LineBreakMode = LineBreakMode
            };

            layoutManager.AddTextContainer(textContainer);

            var location = new CGPoint(point.X, point.Y);
            var gryphIndecx = layoutManager.GetGlyphIndex(location, textContainer);

            var range = (int)layoutManager.GetCharacterIndex(gryphIndecx);

            return range;
        }

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();

            if (_isUpdatingLayout)
            {
                return;
            }

            if (Bounds.Width > 0)
            {
                if (!IsExpanded)
                {
                    SetCollapse(_fullText ?? string.Empty, _initialMaxLines);
                    _isUpdatingLayout = true;
                }
            }
        }

        private void SetCollapse(string text, int maxLine)
        {
            var truncated = CalculateTruncatedText(text, maxLine);
            var collapsed = truncated + $"{ExpandButtonText}";
            var collapsedAttr = new NSMutableAttributedString(collapsed, new UIStringAttributes
            {
                Font = Font,
                ForegroundColor = TextColor
            });
            var moreRange = new NSRange(collapsed.Length - ExpandButtonText.Length, ExpandButtonText.Length);
            collapsedAttr.AddAttributes(new UIStringAttributes
            {
                ForegroundColor = ExpandCollapseButtonTextColor
            }, moreRange);

            _actionTextRange = moreRange;

            AttributedText = collapsedAttr;
            SetNeedsLayout();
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

            layoutManager.EnsureLayoutForTextContainer(textContainer);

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


            if (lineEndCharacterIndices.Count < maxLines)
                return text;

            var cutIndex = lineEndCharacterIndices[^1];
            if (cutIndex <= 0 || cutIndex >= text.Length)
                return text;

            int lastIndex = (int)cutIndex - (($"...{ExpandButtonText}".Length) + 4);
            var truncated = text.Substring(0, lastIndex).TrimEnd();
            if (truncated.Length < text.Length)
                truncated += " …";

            return truncated;
        }

        RectangleF AlignVertical(RectangleF rect)
        {
            var availableSize = rect.Size;
            var requiredHeight = Lines == 1 ? Font.LineHeight : base.SizeThatFits(rect.Size).Height;

            if (requiredHeight < availableSize.Height)
            {
                if (_verticalAlignment == UIControlContentVerticalAlignment.Top)
                {
                    rect.Height = requiredHeight;
                }
                else if (_verticalAlignment == UIControlContentVerticalAlignment.Bottom)
                {
                    rect = new RectangleF(rect.X, rect.Bottom - requiredHeight, rect.Width, requiredHeight);
                }
            }

            return rect;
        }

        public override SizeF SizeThatFits(SizeF size)
        {
            var adjustedWidth = size.Width - TextInsets.Left - TextInsets.Right;
            var adjustedHeight = size.Height - TextInsets.Top - TextInsets.Bottom;
            var requestedSize = base.SizeThatFits(new SizeF(adjustedWidth, adjustedHeight));

            return AddInsets(new Microsoft.Maui.Graphics.Size
            {
                Width = nfloat.Min(requestedSize.Width, size.Width),
                Height = nfloat.Min(requestedSize.Height, size.Height),
            });
        }

        SizeF AddInsets(SizeF size) => new SizeF(
            width: size.Width + TextInsets.Left + TextInsets.Right,
            height: size.Height + TextInsets.Top + TextInsets.Bottom);

        public override void MovedToWindow()
        {
            base.MovedToWindow();
        }
    }
}