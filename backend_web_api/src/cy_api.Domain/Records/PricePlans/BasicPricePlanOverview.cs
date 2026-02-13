namespace cy_api.Domain.Records.PricePlans;

public record BasicPricePlanOverview(Guid Id, int PriceoOre, string Name, string Description, bool Editable);