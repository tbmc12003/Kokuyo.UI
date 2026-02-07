namespace Kokuyo.UI.V2.Models;

public readonly struct Candle
{
    public readonly long TimeTicks;
    public readonly double Open;
    public readonly double High;
    public readonly double Low;
    public readonly double Close;

    public Candle(long time, double o, double h, double l, double c)
    {
        TimeTicks = time; Open = o; High = h; Low = l; Close = c;
    }
}
