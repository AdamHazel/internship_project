using cy_api.Domain.Models.Price_Plans;
using cy_api.Domain.Records.PricePlans;

namespace cy_api.Domain.Interfaces.PricePlans;

public interface IPricePlanPersistanceService
{
    Task<ICollection<BasicPricePlanOverview>> FetchAllBasicPricePlansAsync(CancellationToken ct = default);
    Task<BasicPricePlanOverview> FetchBasicPricePlanByIdAsync(Guid? id, CancellationToken ct = default);
    Task<bool> PricePlanNameIsUniqueDifferentIdAsync(Guid id, string pricePlanName, CancellationToken ct = default);
    Task<bool> PricePlanNameIsUniqueAsync(string pricePlanName, CancellationToken ct = default);
    
    Task<bool> PricePlanAlreadyExistsAsync(Guid id, string name, string description, int price, CancellationToken ct = default);
    Task<bool> UpdatePricePlanAsync(Guid id, string name, string description, int price, CancellationToken ct = default);
    Task<bool> AddPricePlanAsync(BasicPricePlan b, CancellationToken ct = default);
    Task<bool> PricePlanExistsByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> RemovePricePlanByIdAsync(Guid id, CancellationToken ct = default);
}