using FileUploadDemo.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace FileUploadDemo.Services
{
    public interface IFileUploadBackgroundService: IScopedDependency
    {
        Task ProcessUpload(Guid groupId, int year, List<HangfireUploadDto> uploadDto);
    }
}
