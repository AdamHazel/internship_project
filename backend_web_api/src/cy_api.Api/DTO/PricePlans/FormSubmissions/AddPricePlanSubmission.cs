namespace cy_api.Api.DTO.PricePlans.FormSubmissions;

public record AddPricePlanSubmission(
    string Name,
    int PriceKr,
    int PriceOre,
    string Description
    );