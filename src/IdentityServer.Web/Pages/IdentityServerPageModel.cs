using IdentityServer.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace IdentityServer.Web.Pages;

public abstract class IdentityServerPageModel : AbpPageModel
{
    protected IdentityServerPageModel()
    {
        LocalizationResourceType = typeof(IdentityServerResource);
    }
}
