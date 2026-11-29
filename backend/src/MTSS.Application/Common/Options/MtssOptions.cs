using System.ComponentModel.DataAnnotations;

namespace MTSS.Application.Common.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required, MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = "mtss.local";

    [Required]
    public string Audience { get; set; } = "mtss-clients";

    [Range(5, 120)]
    public int AccessTokenMinutes { get; set; } = 15;

    [Range(1, 30)]
    public int RefreshTokenDays { get; set; } = 7;
}

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    [Required]
    public string ClassificationBanner { get; set; } = "EXERCICE — DONNEES FICTIVES";

    public string ClassificationColorHex { get; set; } = "#1B365D";

    public string[] AllowedCorsOrigins { get; set; } = ["https://localhost", "http://localhost:5173"];

    [Range(3, 20)]
    public int MaxFailedLoginAttempts { get; set; } = 5;

    [Range(1, 120)]
    public int LockoutMinutes { get; set; } = 15;
}

public sealed class SimulationOptions
{
    public const string SectionName = "Simulation";

    [Range(100, 5000)]
    public int TickIntervalMs { get; set; } = 1000;

    [Range(10, 600)]
    public int SnapshotIntervalSeconds { get; set; } = 60;

    [Range(1, 20)]
    public int MaxConcurrentExercises { get; set; } = 5;
}
