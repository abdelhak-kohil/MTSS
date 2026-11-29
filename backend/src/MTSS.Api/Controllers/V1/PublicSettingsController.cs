using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MTSS.Application.Common.Options;

namespace MTSS.Api.Controllers.V1;

[ApiController]
[Route("api/v1/settings")]
public sealed class PublicSettingsController(IOptions<SecurityOptions> securityOptions) : ControllerBase
{
    [HttpGet("public")]
    public ActionResult<PublicSettingsResponse> GetPublicSettings()
    {
        var opts = securityOptions.Value;
        return Ok(new PublicSettingsResponse(
            ClassificationBanner: opts.ClassificationBanner,
            ClassificationColorHex: opts.ClassificationColorHex,
            AppVersion: typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0"));
    }
}

public sealed record PublicSettingsResponse(
    string ClassificationBanner,
    string ClassificationColorHex,
    string AppVersion);
