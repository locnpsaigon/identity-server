using IdentityServer.Localization;
using Volo.Abp.Application.Services;

namespace IdentityServer;

/* Inherit your application services from this class.
 */
public abstract class IdentityServerAppService : ApplicationService
{
    protected IdentityServerAppService()
    {
        LocalizationResource = typeof(IdentityServerResource);
    }
}
