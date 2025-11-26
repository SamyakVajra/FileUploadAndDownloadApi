using System.Threading.Tasks;

namespace FileUploadDemo.Data;

public interface IFileUploadDemoDbSchemaMigrator
{
    Task MigrateAsync();
}
