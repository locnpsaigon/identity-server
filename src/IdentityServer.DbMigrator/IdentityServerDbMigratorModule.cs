using IdentityServer.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace IdentityServer.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(IdentityServerEntityFrameworkCoreModule),
    typeof(IdentityServerApplicationContractsModule)
)]
public class IdentityServerDbMigratorModule : AbpModule
{
}
