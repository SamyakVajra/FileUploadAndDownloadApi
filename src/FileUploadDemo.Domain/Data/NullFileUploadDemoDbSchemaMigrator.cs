using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace FileUploadDemo.Data;

/* This is used if database provider does't define
 * IFileUploadDemoDbSchemaMigrator implementation.
 */
public class NullFileUploadDemoDbSchemaMigrator : IFileUploadDemoDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
