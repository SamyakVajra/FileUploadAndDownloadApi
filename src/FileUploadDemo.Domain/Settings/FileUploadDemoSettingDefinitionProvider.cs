using Volo.Abp.Settings;

namespace FileUploadDemo.Settings;

public class FileUploadDemoSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(FileUploadDemoSettings.MySetting1));
    }
}
