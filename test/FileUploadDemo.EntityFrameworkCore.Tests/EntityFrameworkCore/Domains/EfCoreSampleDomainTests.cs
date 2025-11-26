using FileUploadDemo.Samples;
using Xunit;

namespace FileUploadDemo.EntityFrameworkCore.Domains;

[Collection(FileUploadDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<FileUploadDemoEntityFrameworkCoreTestModule>
{

}
