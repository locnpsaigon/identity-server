using IdentityServer.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace IdentityServer.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class IdentityServerController : AbpControllerBase
{
    protected IdentityServerController()
    {
        LocalizationResource = typeof(IdentityServerResource);
    }
}
