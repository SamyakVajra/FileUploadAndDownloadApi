using FileUploadDemo.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Content;
using Volo.Abp.DependencyInjection;

namespace FileUploadDemo.Services
{
    public interface IFileAppService : ITransientDependency
    {
        Task<IEnumerable<FileTypePreviewDto>> GetFilesByType (string type);
        Task<List<int>> GetAvailableYears();
        Task<FileGroupDto> UploadAsync(FileUploadDto dto);
        Task<IRemoteStreamContent> DownloadByYearAsync(int year);

        Task<List<FileDetailDto>> GetFilesPreviewAsync(int year);
    }
}
