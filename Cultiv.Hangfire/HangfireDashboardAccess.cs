using System.Security.Claims;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Services;
using Umbraco.Extensions;
using UmbracoConstants = Umbraco.Cms.Core.Constants;

namespace Cultiv.Hangfire;

// Decides whether a back-office user may use the Hangfire dashboard.
// Access to the Settings section always grants it; in standalone section mode,
// access to the Hangfire section grants it too.
internal sealed class HangfireDashboardAccess
{
    private readonly IUserService _userService;
    private readonly string[] _grantingSections;

    public HangfireDashboardAccess(IOptions<HangfireSettings> settings, IUserService userService)
    {
        _userService = userService;
        _grantingSections = settings.Value.UseStandaloneSection
            ? [UmbracoConstants.Applications.Settings, Constants.CultivHangfire.SectionAlias]
            : [UmbracoConstants.Applications.Settings];
    }

    public async Task<bool> IsAllowedAsync(ClaimsPrincipal principal)
    {
        // Section access is read from the user rather than from claims: allowed-section claims
        // are obsolete in Umbraco 17 and removed in Umbraco 18.
        var subject = principal.FindFirstValue(UmbracoConstants.Security.OpenIdDictSubClaimType);
        if (!Guid.TryParse(subject, out var userKey))
        {
            return false;
        }

        var user = await _userService.GetAsync(userKey);
        return user is not null && user.AllowedSections.ContainsAny(_grantingSections);
    }
}
