namespace DrawStringCenteringRepro;

/// <summary>
/// A single screen so a screenshot on each platform is directly comparable: no navigation, no data,
/// just <see cref="TextCenteringDrawable"/>.
/// </summary>
public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        Title = "DrawString vertical centering";
        BackgroundColor = Color.FromArgb("#FFFDF8");

        var header = new VerticalStackLayout
        {
            Padding = new Thickness(20, 16, 20, 0),
            Spacing = 2,
            Children =
            {
                new Label
                {
                    Text = "ICanvas.DrawString · VerticalAlignment.Center",
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#1B1B1B")
                },
                new Label
                {
                    Text = "The red line is the exact vertical centre of each text row.",
                    FontSize = 12,
                    TextColor = Color.FromArgb("#5A5A5A")
                }
            }
        };

        var drawable = new TextCenteringDrawable();
        var canvas = new GraphicsView { Drawable = drawable };
        canvas.SizeChanged += (_, _) =>
        {
            drawable.ViewWidth = (float)canvas.Width;
            canvas.Invalidate();
        };

        var footer = new Label
        {
            Text = "Open this same screen on Android and iOS and compare the digits against the red line.",
            FontSize = 11,
            TextColor = Color.FromArgb("#5A5A5A"),
            Padding = new Thickness(20, 0, 20, 14)
        };

        Content = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            },
            Children = { header, canvas, footer }
        };

        Grid.SetRow(header, 0);
        Grid.SetRow(canvas, 1);
        Grid.SetRow(footer, 2);
    }
}
