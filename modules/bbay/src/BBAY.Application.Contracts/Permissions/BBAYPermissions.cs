using Volo.Abp.Reflection;

namespace BBAY.Permissions;

public class BBAYPermissions
{
    public const string GroupName = "BBAY";

    public static class Sales
    {
        public const string Default = GroupName + ".Sales";
        public const string Create = Default + ".Create";
    }

    public static class Campaigns
    {
        public const string Default = GroupName + ".Campaigns";
        public const string Create = Default + ".Create";
        public const string Manage = Default + ".Manage";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(BBAYPermissions));
    }
}
