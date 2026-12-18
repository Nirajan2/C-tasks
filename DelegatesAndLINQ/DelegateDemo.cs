namespace DelegatesAndLINQ
{
    // ---- Task 6, part 1: custom delegate Calculate ----
    // 1. the delegate declaration — the contract
    public delegate int Calculate(int a, int b);

    public static class Calculator
    {
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;
    }

    // ---- Task 6, part 2: DiscountStrategy ----
    // the contract: price in, discounted price out
    public delegate double DiscountStrategy(double price);

    public static class Discount
    {
        public static double FestivalDiscount(double price) => price * 0.80;   // 20% off

        public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off

        public static double NoDiscount(double price) => price;                // as it is
    }

    public static class Pricing
    {
        // the strategy arrives AS A PARAMETER — the method itself never changes
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }
}
