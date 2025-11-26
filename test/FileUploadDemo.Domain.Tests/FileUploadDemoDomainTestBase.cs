using Volo.Abp.Modularity;

namespace FileUploadDemo;

/* Inherit from this class for your domain layer tests. */
public abstract class FileUploadDemoDomainTestBase<TStartupModule> : FileUploadDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
