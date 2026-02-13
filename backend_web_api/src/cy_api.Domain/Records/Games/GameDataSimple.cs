using cy_api.Domain.Models.Price_Plans;

namespace cy_api.Domain.Records.Games;

public record GameDataSimple(Guid Id, string ManifestKey, Guid? PricePlanId);