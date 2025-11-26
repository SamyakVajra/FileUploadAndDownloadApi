using FileUploadDemo.EntityFrameworkCore;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Modularity;

namespace FileUploadDemo.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(FileUploadDemoEntityFrameworkCoreModule),
    typeof(FileUploadDemoApplicationContractsModule)
    )]
public class FileUploadDemoDbMigratorModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        // Configure Hangfire storage
        context.Services.AddHangfire(config =>
        {
            config.UsePostgreSqlStorage(options =>
                options.UseNpgsqlConnection(configuration.GetConnectionString("Default")));
        });

        //Disable background job execution
        Configure<AbpBackgroundJobOptions>(options =>
        {
            options.IsJobExecutionEnabled = false;
        });
    }
}
