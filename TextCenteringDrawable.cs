namespace DrawStringCenteringRepro;

/// <summary>
/// Draws a two-digit string at two scales and with two fonts, using the same call the scheduler's
/// month view uses: <c>DrawString(value, x, y, width, height, Center, Center)</c>. A red line marks the
/// exact vertical centre of each text row, so the distance between the digits' ink and the centre is
/// visible.
/// </summary>
/// <remarks>
/// The default-font cases are the practical report: Android's Roboto and iOS' SF Pro have different
/// vertical metrics. The OpenSans cases are the control: the same TTF is registered on both platforms,
/// so anything left there is the backend's own text layout.
/// </remarks>
public sealed class TextCenteringDrawable : IDrawable
{
    private static readonly Color Muted = Color.FromArgb("#6A6A6A");
    private static readonly Color Accent = Color.FromArgb("#4458C8");
    private static readonly Color Guide = Color.FromArgb("#D8D2C6");
    private static readonly Color CentreLine = Color.FromArgb("#E0362E");

    private static readonly Microsoft.Maui.Graphics.Font DefaultFace = Microsoft.Maui.Graphics.Font.Default;

#if IOS || MACCATALYST
    // CoreText resolves PostScript names, not the MAUI font alias; "OpenSansRegular" falls back to
    // Helvetica here, while Android and Windows resolve the registered alias.
    private static readonly Microsoft.Maui.Graphics.Font OpenSansFace = new("OpenSans-Regular");
#else
    private static readonly Microsoft.Maui.Graphics.Font OpenSansFace = new("OpenSansRegular");
#endif

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var x = 20f;
        var width = dirtyRect.Width - 40f;
        var y = 12f;

        y = DrawCase(canvas, x, y, width, 12f, 24f, 20f, DefaultFace,
            "Default · 12 pt in a 24 DIP row (month view)");

        y += 12f;
        y = DrawCase(canvas, x, y, width, 96f, 192f, 160f, DefaultFace,
            "Default · 96 pt in a 192 DIP row (8×)");

        y += 12f;
        y = DrawCase(canvas, x, y, width, 12f, 24f, 20f, OpenSansFace,
            "OpenSans · 12 pt in a 24 DIP row");

        y += 12f;
        DrawCase(canvas, x, y, width, 96f, 192f, 160f, OpenSansFace,
            "OpenSans · 96 pt in a 192 DIP row (8×)");
    }

    private static float DrawCase(
        ICanvas canvas,
        float x,
        float y,
        float width,
        float fontSize,
        float rowHeight,
        float circleDiameter,
        Microsoft.Maui.Graphics.Font font,
        string label)
    {
        canvas.Font = font;

        const float labelHeight = 20f;
        canvas.FontColor = Muted;
        canvas.FontSize = 11;
        canvas.DrawString(
            label,
            x,
            y,
            width,
            labelHeight,
            HorizontalAlignment.Left,
            VerticalAlignment.Top,
            TextFlow.ClipBounds);

        var rowY = y + labelHeight;
        var circleX = x + (width - circleDiameter) / 2f;
        var circleY = rowY + (rowHeight - circleDiameter) / 2f;
        var circleRadius = circleDiameter / 2f;

        canvas.FillColor = Accent;
        canvas.FillCircle(circleX + circleRadius, circleY + circleRadius, circleRadius);

        canvas.FontColor = Colors.White;
        canvas.FontSize = fontSize;
        canvas.DrawString(
            "14",
            x,
            rowY,
            width,
            rowHeight,
            HorizontalAlignment.Center,
            VerticalAlignment.Center,
            TextFlow.ClipBounds);

        // A faint outline around the string rectangle, so the centring target is explicit.
        canvas.StrokeColor = Guide;
        canvas.StrokeSize = 1;
        canvas.StrokeDashPattern = [3, 3];
        canvas.DrawRectangle(x, rowY, width, rowHeight);
        canvas.StrokeDashPattern = null;

        // The exact centre of the rectangle the string was centred in.
        var centreY = rowY + rowHeight / 2f;
        canvas.StrokeColor = CentreLine;
        canvas.StrokeSize = 2;
        canvas.DrawLine(x, centreY, x + width, centreY);

        canvas.FillColor = CentreLine;
        canvas.FillCircle(x + width / 2f, centreY, 3f);

        return rowY + rowHeight;
    }
}
