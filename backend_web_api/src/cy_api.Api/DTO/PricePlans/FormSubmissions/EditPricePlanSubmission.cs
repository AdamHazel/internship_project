namespace cy_api.Api.DTO.PricePlans.FormSubmissions;

public record EditPricePlanSubmission(
    string Id,
    string Name,
    int PriceKr,
    int PriceOre,
    string Description);