using FileUploadDemo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace FileUploadDemo.Permissions;

public class FileUploadDemoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(FileUploadDemoPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(FileUploadDemoPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<FileUploadDemoResource>(name);
    }
}
