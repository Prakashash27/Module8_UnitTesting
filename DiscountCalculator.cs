namespace ShoppingApp;

public class DiscountCalculator
{
    public decimal CalculateFinalPrice(decimal originalPrice, decimal discountPercentage)
    {
        if (originalPrice < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(originalPrice));

        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount must be between 0 and 100.", nameof(discountPercentage));

        decimal discountAmount = (originalPrice * discountPercentage) / 100;
        return originalPrice - discountAmount;
    }
}
