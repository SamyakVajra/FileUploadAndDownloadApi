using Volo.Abp.Modularity;

namespace FileUploadDemo;

[DependsOn(
    typeof(FileUploadDemoDomainModule),
    typeof(FileUploadDemoTestBaseModule)
)]
public class FileUploadDemoDomainTestModule : AbpModule
{

}
