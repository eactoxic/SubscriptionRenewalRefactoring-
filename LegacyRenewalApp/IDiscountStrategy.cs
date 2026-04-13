namespace LegacyRenewalApp;

public interface IDiscountStrategy{
    DiscountResult Apply(DiscountContext context);
}