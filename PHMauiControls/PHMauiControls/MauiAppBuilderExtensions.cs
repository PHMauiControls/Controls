using PHMauiControls.Controls;

namespace PHMauiControls;

public static class MauiAppBuilderExtensions
{
#nullable disable
    public static MauiAppBuilder ConfigurePhControls(this MauiAppBuilder builder)
    {
        builder.ConfigureMauiHandlers((Action<IMauiHandlersCollection>)(handlers => MauiAppBuilderExtensions.ConfigureHandlers(handlers)));
        return builder;
    }

    private static void ConfigureHandlers(IMauiHandlersCollection handlers)
    {
#if ANDROID
        handlers.AddHandler<ExpandableLabel, PHMauiControls.Platforms.Android.Handlers.ExpandableLabelHandlerAndroid>();
#endif

#if IOS
handlers.AddHandler<ExpandableLabel, PHMauiControls.Platforms.iOS.Handlers.ExpandableLabelHandleriOS>();
#endif

    }
}
