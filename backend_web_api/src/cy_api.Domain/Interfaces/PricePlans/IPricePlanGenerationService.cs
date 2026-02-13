using cy_api.Domain.Models.Price_Plans;

namespace cy_api.Domain.Interfaces.PricePlans;

public interface IPricePlanGenerationService
{
    BasicPricePlan CreateBasicPricePlan(string name, int priceore, string description = "", bool editable = true);
}