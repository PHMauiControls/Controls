PHMauiControls delivers a simple, focused `ExpandableLabel` for Android and iOS in .NET MAUI, enabling clean handling of lengthy text with an intuitive “More / Less” toggle. Drop it into your layouts to immediately improve text presentation.

How to use ? 
1. Install the PHMauiControls NuGet package in your .NET MAUI project.
2. Initialize in your MauiProgram.cs file:
    ConfigurePhControls()

3. Add the `ExpandableLabel` to your XAML or C# code.

 <controls:ExpandableLabel ExpandButtonText="Read More"
                                  Grid.Row="1"
                                  CollapseButtonText="Read less"
                                  Margin="8"
                                  FontSize="14"
                                  HorizontalOptions="Start"
                                  HorizontalTextAlignment="Start"
                                  FontWeight="FontWeight300"
                                  FontAttributes="None"
                                  FontFamily="OpenSansRegular"
                                  TextDecorations="None"
                                  TextColor="Green"
                                  ExpandCollapseButtonColor="Red"
                                  MaxLines="2"
                                  Text="This is a very long text that needs to be truncated and expanded. It contains multiple lines of information that are not visible initially. Clicking 'More' will reveal the full content, and 'Less' will hide it again."/>

4. Customize properties like `ExpandButtonText`, `CollapseButtonText`, `MaxLines`, and colors to fit your design.

