using Volo.Abp.Modularity;

namespace FileUploadDemo;

public abstract class FileUploadDemoApplicationTestBase<TStartupModule> : FileUploadDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
