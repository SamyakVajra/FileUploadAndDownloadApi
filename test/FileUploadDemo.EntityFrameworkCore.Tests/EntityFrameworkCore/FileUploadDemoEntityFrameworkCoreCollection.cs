using Xunit;

namespace FileUploadDemo.EntityFrameworkCore;

[CollectionDefinition(FileUploadDemoTestConsts.CollectionDefinitionName)]
public class FileUploadDemoEntityFrameworkCoreCollection : ICollectionFixture<FileUploadDemoEntityFrameworkCoreFixture>
{

}
