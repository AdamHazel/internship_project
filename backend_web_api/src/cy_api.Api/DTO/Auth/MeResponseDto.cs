namespace cy_api.Api.DTO.Auth;

public record MeResponseDto(string Id, string Email, IEnumerable<string> Roles);