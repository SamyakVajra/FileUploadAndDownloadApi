using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FileUploadDemo.Data;
using Volo.Abp.DependencyInjection;

namespace FileUploadDemo.EntityFrameworkCore;

public class EntityFrameworkCoreFileUploadDemoDbSchemaMigrator
    : IFileUploadDemoDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreFileUploadDemoDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the FileUploadDemoDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<FileUploadDemoDbContext>()
            .Database
            .MigrateAsync();
    }
}
