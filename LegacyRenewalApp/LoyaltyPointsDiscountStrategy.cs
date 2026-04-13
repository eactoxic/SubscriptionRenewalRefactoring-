namespace LegacyRenewalApp;

public class LoyaltyPointsDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Apply(DiscountContext context)
    {
        if (!context.UseLoyaltyPoints || context.Customer.LoyaltyPoints <= 0)
            return new DiscountResult();

        int pointsToUse = context.Customer.LoyaltyPoints > 200 ? 200 : context.Customer.LoyaltyPoints;

        return new DiscountResult { Amount = pointsToUse, Note = $"loyalty points used: {pointsToUse}" };
    }
}