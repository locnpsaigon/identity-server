using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using IdentityServer.Localization;

namespace IdentityServer.Web;

[Dependency(ReplaceServices = true)]
public class IdentityServerBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<IdentityServerResource> _localizer;

    public IdentityServerBrandingProvider(IStringLocalizer<IdentityServerResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
