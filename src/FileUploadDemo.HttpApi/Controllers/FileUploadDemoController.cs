using FileUploadDemo.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace FileUploadDemo.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class FileUploadDemoController : AbpControllerBase
{
    protected FileUploadDemoController()
    {
        LocalizationResource = typeof(FileUploadDemoResource);
    }
}
