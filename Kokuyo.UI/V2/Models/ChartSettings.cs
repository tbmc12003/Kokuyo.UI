using SkiaSharp;

namespace Kokuyo.UI.V2.Models;

public class ChartSettings
{
    public SKColor BullColor { get; set; } = SKColors.Green;
    public SKColor BearColor { get; set; } = SKColors.Red;
    public SKColor GridColor { get; set; } = SKColors.Gray.WithAlpha(50);
    public bool ShowGrid { get; set; } = true;
    public ChartType Type { get; set; } = ChartType.CandleStick;

    // --- NEW: Session Breaks ---
    public bool ShowSessionBreaks { get; set; } = true;
    public SKColor SessionBreakColor { get; set; } = SKColors.CornflowerBlue;

    // --- NEW: Interaction Flags ---
    // If true, zooming X also zooms Y to keep candles square (not requested yet, but prepared)
    public bool LockPriceToBarRatio { get; set; } = false;
}
