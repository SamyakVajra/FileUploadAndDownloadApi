using System;
using System.Collections.Generic;
using System.Text;
using FileUploadDemo.Localization;
using Volo.Abp.Application.Services;

namespace FileUploadDemo;

/* Inherit your application services from this class.
 */
public abstract class FileUploadDemoAppService : ApplicationService
{
    protected FileUploadDemoAppService()
    {
        LocalizationResource = typeof(FileUploadDemoResource);
    }
}
