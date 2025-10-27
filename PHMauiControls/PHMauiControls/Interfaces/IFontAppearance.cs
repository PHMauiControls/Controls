using Font = Microsoft.Maui.Font;

namespace PHMauiControls.Interfaces;

public interface IFontAppearance
{
    FontAttributes FontAttributes { get; }
    string FontFamily { get; }
    double FontSize { get; }
    bool FontAutoScalingEnabled { get; }
    //void OnFontFamilyChanged(string oldValue, string newValue);
    //void OnFontSizeChanged(double oldValue, double newValue);
    //void OnFontAutoScalingEnabledChanged(bool oldValue, bool newValue);
    //double FontSizeDefaultValueCreator();
    //void OnFontAttributesChanged(FontAttributes oldValue, FontAttributes newValue);
}
