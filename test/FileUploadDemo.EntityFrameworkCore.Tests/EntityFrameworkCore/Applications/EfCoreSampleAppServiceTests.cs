using FileUploadDemo.Samples;
using Xunit;

namespace FileUploadDemo.EntityFrameworkCore.Applications;

[Collection(FileUploadDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<FileUploadDemoEntityFrameworkCoreTestModule>
{

}
