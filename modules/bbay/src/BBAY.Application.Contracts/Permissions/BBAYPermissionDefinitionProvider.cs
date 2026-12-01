using BBAY.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace BBAY.Permissions;

public class BBAYPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var bbayGroup = context.AddGroup(BBAYPermissions.GroupName, L("Permission:BBAY"));

        var salesPermission = bbayGroup.AddPermission(BBAYPermissions.Sales.Default, L("Permission:Sales"));
        salesPermission.AddChild(BBAYPermissions.Sales.Create, L("Permission:Sales.Create"));

        var campaignsPermission = bbayGroup.AddPermission(BBAYPermissions.Campaigns.Default, L("Permission:Campaigns"));
        campaignsPermission.AddChild(BBAYPermissions.Campaigns.Create, L("Permission:Campaigns.Create"));
        campaignsPermission.AddChild(BBAYPermissions.Campaigns.Manage, L("Permission:Campaigns.Manage"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BBAYResource>(name);
    }
}
