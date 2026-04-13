namespace LegacyRenewalApp;

public class SegmentDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Apply(DiscountContext context)
    {
        if (context.Customer.Segment == "Education" && context.Plan.IsEducationEligible)
            return new DiscountResult { Amount = context.BaseAmount * 0.20m, Note = "education discount" };

        if (context.Customer.Segment == "Silver")
            return new DiscountResult { Amount = context.BaseAmount * 0.05m, Note = "silver discount" };

        if (context.Customer.Segment == "Gold")
            return new DiscountResult { Amount = context.BaseAmount * 0.10m, Note = "gold discount" };

        if (context.Customer.Segment == "Platinum")
            return new DiscountResult { Amount = context.BaseAmount * 0.15m, Note = "platinum discount" };

        return new DiscountResult();
    }
}