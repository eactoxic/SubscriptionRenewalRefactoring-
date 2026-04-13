namespace LegacyRenewalApp;

public class SeatCountDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Apply(DiscountContext context)
    {
        if (context.SeatCount >= 50)
            return new DiscountResult { Amount = context.BaseAmount * 0.12m, Note = "large team discount" };

        if (context.SeatCount >= 20)
            return new DiscountResult { Amount = context.BaseAmount * 0.08m, Note = "medium team discount" };

        if (context.SeatCount >= 10)
            return new DiscountResult { Amount = context.BaseAmount * 0.04m, Note = "small team discount" };

        return new DiscountResult();
    }
}