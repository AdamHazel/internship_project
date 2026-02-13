namespace cy_api.Api.DTO.PricePlans;

public record BasicPricePlanOverviewDto(Guid Id, int PriceOre, string PricePlanName, string PricePlanDescription, bool Editable);