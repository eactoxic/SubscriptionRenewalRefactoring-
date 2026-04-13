namespace LegacyRenewalApp;

public class LoyaltyYearsDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Apply(DiscountContext context)
    {
        if (context.Customer.YearsWithCompany >= 5)
            return new DiscountResult { Amount = context.BaseAmount * 0.07m, Note = "long-term loyalty discount" };

        if (context.Customer.YearsWithCompany >= 2)
            return new DiscountResult { Amount = context.BaseAmount * 0.03m, Note = "basic loyalty discount" };

        return new DiscountResult();
    }
}