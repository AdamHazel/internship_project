using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Models.Price_Plans;

namespace cy_api.Domain.Services.PricePlans;

public class PricePlanGenerationService : IPricePlanGenerationService
{
    public BasicPricePlan CreateBasicPricePlan(string name, int priceore, string description = "", bool editable = true)
    {
        return new BasicPricePlan
        {
            PricePlanName = name,
            PriceOre = priceore,
            PricePlanDescription = description,
            Editable = editable
        };
    }
}