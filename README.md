# DrawString vertical-centring repro (.NET 11)

Upstream issue: [dotnet/maui#41800](https://github.com/dotnet/maui/issues/41800)

A minimal .NET 11 MAUI app for this call in `Microsoft.Maui.Graphics`:

```csharp
canvas.Font = font;
canvas.FontSize = fontSize;
canvas.DrawString("14", x, y, width, height,
    HorizontalAlignment.Center, VerticalAlignment.Center);
```

The screen draws `14` four times. A red line marks the exact vertical centre of each text rectangle,
and a dashed outline marks the rectangle itself. The text is white on a filled circle, the same shape
the month view in `Owlery.Maui.Scheduler` puts behind today's number.

| Case | Font | Size | Text row |
|---|---|---|---|
| 1 | platform default | 12 pt | 24 DIP |
| 2 | platform default | 96 pt | 192 DIP |
| 3 | bundled OpenSans | 12 pt | 24 DIP |
| 4 | bundled OpenSans | 96 pt | 192 DIP |

Cases 3 and 4 are the control: the same `OpenSans-Regular.ttf` is registered on both platforms, so any
remaining difference is the backend's own text layout rather than a Roboto/SF Pro metric difference.

## Result

Ink offset from the red line, measured from the committed screenshots. Negative means the digits are
above the line.

| Case | Android | iOS | Windows |
|---|---|---|---|
| Default · 12 pt | -0.4 DIP | -1.5 DIP | +0.8 DIP |
| Default · 96 pt | -1.5 DIP | **-11.5 DIP** | +5.8 DIP |
| OpenSans · 12 pt | -0.6 DIP | -0.8 DIP | +0.8 DIP |
| OpenSans · 96 pt | -1.5 DIP | **-10.7 DIP** | +5.8 DIP |

The default font is Roboto on Android, the system font on iOS, and Segoe UI on Windows. On iOS both
fonts sit far above the centre at the large size, so the offset is not SF-Pro-specific. Windows is
below the centre for both fonts, a separate, font-independent offset.

The OpenSans case only became a real control after using CoreText's PostScript name
(`OpenSans-Regular`) on iOS. The MAUI alias `OpenSansRegular` is not a CoreText name, and
`new CTFont("OpenSansRegular", ...)` silently falls back to Helvetica, whose metrics made the first
version of this repro look centred on iOS.

The iOS `Microsoft.Maui.Graphics` backend adds a descent correction when centring:

```csharp
// Microsoft.Maui.Graphics 11.0.0, iOS PlatformCanvas
if (verticalAlignment == VerticalAlignment.Center)
    iy += -(float)(ctFont.DescentMetric / 2);
```

Android's backend only centres the text layout's height and applies no equivalent shift, so the two
backends interpret the same `VerticalAlignment.Center` differently. The amount that matters depends on
the font's ascent/descent metrics, which is why it is dramatic with SF Pro and small with OpenSans.

## Screenshots

The screenshots were captured from this repo, not from another app.

| | |
|---|---|
| Full screen | [`comparison-full.png`](screenshots/comparison-full.png) |
| Default font, 96 pt | [`comparison-default.png`](screenshots/comparison-default.png) |
| Bundled OpenSans, 96 pt | [`comparison-opensans.png`](screenshots/comparison-opensans.png) |
| Windows full screen | [`windows.png`](screenshots/windows.png) |

Raw captures: [`android.png`](screenshots/android.png), [`ios.png`](screenshots/ios.png), [`windows.png`](screenshots/windows.png).

Captured with:

- **Android**: `sdk_gphone64_arm64` emulator, API 37, 420 dpi (2.625x)
- **iOS**: iPhone 18 Pro simulator, iOS 27.0 (3x)
- **Windows**: Windows 11 ARM 25H2 VM, 200% scale, captured at physical resolution
- .NET SDK 11.0.100, `Microsoft.Maui.Controls` 11.0.0

## Requirements

- .NET 11 SDK (`global.json` pins 11.0.100)
- MAUI workloads: `dotnet workload install maui-android maui-ios`

## Run

```sh
dotnet build -f net11.0-android -t:Run
dotnet build -f net11.0-ios -t:Run
```

There is no navigation and no data. Open the page, capture the screen, and compare the digits against
the red line on each platform.
