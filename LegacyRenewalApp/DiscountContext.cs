namespace LegacyRenewalApp
{
    public class DiscountContext
    {
        public Customer Customer { get; set; }
        public SubscriptionPlan Plan { get; set; }
        public int SeatCount { get; set; }
        public decimal BaseAmount { get; set; }
        public bool UseLoyaltyPoints { get; set; }
    }
}