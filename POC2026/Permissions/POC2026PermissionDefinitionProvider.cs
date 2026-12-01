using POC2026.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace POC2026.Permissions;

public class POC2026PermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(POC2026Permissions.GroupName);


        
        //Define your own permissions here. Example:
        //myGroup.AddPermission(POC2026Permissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<POC2026Resource>(name);
    }
}
