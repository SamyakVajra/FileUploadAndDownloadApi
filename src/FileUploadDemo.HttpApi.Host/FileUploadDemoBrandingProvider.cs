using Microsoft.Extensions.Localization;
using FileUploadDemo.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace FileUploadDemo;

[Dependency(ReplaceServices = true)]
public class FileUploadDemoBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<FileUploadDemoResource> _localizer;

    public FileUploadDemoBrandingProvider(IStringLocalizer<FileUploadDemoResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
