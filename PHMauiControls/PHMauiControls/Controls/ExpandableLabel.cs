
using PHMauiControls.Enums;

namespace PHMauiControls.Controls;

public class ExpandableLabel : View, IElement
{
    #region Properties

    /// <summary>
    /// SET or GET the Text to be displayed in the ExpandableLabel
    /// </summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// SET or GET the Expand Button Text
    /// </summary>

    public string ExpandButtonText
    {
        get => (string)GetValue(ExpandButtonTextProperty);
        set => SetValue(ExpandButtonTextProperty, value);
    }

    /// <summary>
    /// SET or GET the Collapse Button Text
    /// </summary>
    public string CollapseButtonText
    {
        get => (string)GetValue(CollapseButtonTextProperty);
        set => SetValue(CollapseButtonTextProperty, value);
    }

    /// <summary>
    /// SET or GET the Maximum number of lines to be displayed when the label is in collapsed state
    /// deafult is 2
    /// </summary>
    public int MaxLines
    {
        get => (int)GetValue(MaxLinesProperty);
        set => SetValue(MaxLinesProperty, value);
    }

    /// <summary>
    /// SET or GET the Font Size of the ExpandableLabel
    /// </summary>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// SET or GET the Font Family of the ExpandableLabel
    /// </summary>
    public string FontFamily
    {
        get => (string)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// SET or GET the Font Weight of the ExpandableLabel
    /// </summary>
    public TextFontWeight FontWeight
    {
        get => (TextFontWeight)GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>
    /// SET or GET the Font Attributes of the ExpandableLabel
    /// </summary>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributeProperty);
        set => SetValue(FontAttributeProperty, value);
    }

    /// <summary>
    /// SET or GET the Line Break Mode of the ExpandableLabel
    /// </summary>
    public LineBreakMode LineBreakMode
    {
        get => (LineBreakMode)GetValue(LineBreakModeProperty);
        set => SetValue(LineBreakModeProperty, value);
    }

    /// <summary>
    /// SET or GET the Text Color of the ExpandableLabel
    /// </summary>
    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    /// <summary>
    ///     SET or GET the Vertical Text Alignment of the ExpandableLabel
    /// </summary>
    public TextAlignment VerticalTextAlignment
    {
        get => (TextAlignment)GetValue(VerticalTextAlignmentProperty);
        set => SetValue(VerticalTextAlignmentProperty, value);
    }

    /// <summary>
    ///    SET or GET the Horizontal Text Alignment of the ExpandableLabel
    /// </summary>
    public TextAlignment HorizontalTextAlignment
    {
        get => (TextAlignment)GetValue(HorizontalTextAlignmentProperty);
        set => SetValue(HorizontalTextAlignmentProperty, value);
    }

    /// <summary>
    ///   SET or GET the Text Decorations of the ExpandableLabel
    /// </summary>
    public TextDecorations TextDecorations
    {
        get => (TextDecorations)GetValue(TextDecorationsProperty);
        set => SetValue(TextDecorationsProperty, value);
    }

    /// <summary>
    ///  SET or GET the Expand/Collapse Button Color of the ExpandableLabel
    /// </summary>
    public Color ExpandCollapseButtonColor
    {
        get => (Color)GetValue(ExpandCollapseButtonColorProperty);
        set => SetValue(ExpandCollapseButtonColorProperty, value);
    }

    #endregion

    #region Bindable Properties

    private static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(ExpandableLabel),
        string.Empty,
        propertyChanged: (bindable, oldValue, newValue) =>
        {

        });

    private static readonly BindableProperty ExpandButtonTextProperty =
        BindableProperty.Create(nameof(ExpandButtonText), typeof(string), typeof(ExpandableLabel), defaultValue: "More");

    private static readonly BindableProperty CollapseButtonTextProperty = BindableProperty.Create(nameof(CollapseButtonText), typeof(string), typeof(ExpandableLabel));

    private static readonly BindableProperty MaxLinesProperty = BindableProperty.Create(
        nameof(MaxLines),
        typeof(int),
        typeof(ExpandableLabel),
        2,
        propertyChanged: (bindable, oldValue, newValue) =>
        {
        });

    public static readonly BindableProperty FontSizeProperty =
        BindableProperty.Create(nameof(FontSize), typeof(double), typeof(ExpandableLabel), 12d, propertyChanged: OnFontChanged);

    public static readonly BindableProperty FontFamilyProperty =
        BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(ExpandableLabel), default(string), propertyChanged: OnFontChanged);

    public static readonly BindableProperty FontWeightProperty =
        BindableProperty.Create(nameof(FontWeight), typeof(TextFontWeight), typeof(ExpandableLabel), TextFontWeight.FontWeight100, propertyChanged: OnFontChanged);

    public static readonly BindableProperty FontAttributeProperty =
        BindableProperty.Create(nameof(FontWeight), typeof(FontAttributes), typeof(ExpandableLabel), Microsoft.Maui.Controls.FontAttributes.None, propertyChanged: OnFontChanged);

    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(ExpandableLabel), Colors.Black);

    public static readonly BindableProperty VerticalTextAlignmentProperty = BindableProperty.Create(nameof(VerticalTextAlignment), typeof(TextAlignment), typeof(ExpandableLabel), TextAlignment.Center);
    public static readonly BindableProperty HorizontalTextAlignmentProperty = BindableProperty.Create(nameof(HorizontalTextAlignment), typeof(TextAlignment), typeof(ExpandableLabel), TextAlignment.Center);
    public static readonly BindableProperty TextDecorationsProperty = BindableProperty.Create(nameof(TextDecorations), typeof(TextDecorations), typeof(ExpandableLabel), TextDecorations.None);
    public static readonly BindableProperty ExpandCollapseButtonColorProperty = BindableProperty.Create(nameof(ExpandCollapseButtonColor), typeof(Color), typeof(ExpandableLabel), Colors.Blue);
    public static readonly BindableProperty LineBreakModeProperty = BindableProperty.Create(nameof(LineBreakMode), typeof(LineBreakMode), typeof(ExpandableLabel), Microsoft.Maui.LineBreakMode.NoWrap);
    #endregion

    private static void OnFontChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is ExpandableLabel expandable)
        {
            expandable.FontSizeChanged((double)oldValue, (double)newValue);
        }
    }


    private void FontSizeChanged(double oldValue, double newValue)
    {
        Handler?.UpdateValue(nameof(FontSize));
    }


}
