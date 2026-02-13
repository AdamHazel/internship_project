namespace cy_api.Domain.Services.Helpers;

public static class PriceSplitUnsplitService 
{
    public static int UnsplitPrice(int kr, int ore)
    {
        return (kr * 100) + ore;
    }

    public static (int kr, int ore) SplitPrice(int price)
    {
        int k = price / 100;
        int o = price % 100;
        return (k, o);
    }
}