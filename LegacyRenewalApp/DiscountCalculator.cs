using System.Collections.Generic;
using System.Linq;

namespace LegacyRenewalApp;

public class DiscountCalculator
{
    private readonly IEnumerable<IDiscountStrategy> _strategies;

    public DiscountCalculator(IEnumerable<IDiscountStrategy> strategies)
    {
        _strategies = strategies;
    }

    public (decimal TotalDiscount, string Notes) Calculate(DiscountContext context)
    {
        decimal total = 0m;
        var notes = new List<string>();

        foreach (var strategy in _strategies)
        {
            var result = strategy.Apply(context);
            if (result.Amount > 0)
            {
                total += result.Amount;
                if (!string.IsNullOrEmpty(result.Note))
                    notes.Add(result.Note);
            }
        }

        string joinedNotes = notes.Any() ? string.Join("; ", notes) : string.Empty;
        return (total, joinedNotes);
    }
}