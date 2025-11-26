using Volo.Abp.Modularity;

namespace FileUploadDemo;

[DependsOn(
    typeof(FileUploadDemoApplicationModule),
    typeof(FileUploadDemoDomainTestModule)
)]
public class FileUploadDemoApplicationTestModule : AbpModule
{

}
