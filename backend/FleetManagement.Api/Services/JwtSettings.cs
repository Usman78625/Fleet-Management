namespace FleetManagement.Api.Services;

/// <summary>Strongly-typed binding for the "Jwt" configuration section.</summary>
public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "FleetManagement.Api";
    public string Audience { get; set; } = "FleetManagement.Client";
    public int ExpiryMinutes { get; set; } = 480;
}
