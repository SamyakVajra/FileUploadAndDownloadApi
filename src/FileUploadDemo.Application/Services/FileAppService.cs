using FileUploadDemo.DTOs;
using FileUploadDemo.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Volo.Abp;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

//using static System.Net.WebRequestMethods;
using Volo.Abp.Content;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks.Dataflow;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Hangfire;
using Volo.Abp.Uow;

namespace FileUploadDemo.Services
{
    [RemoteService(false)]
    public class FileAppService : ApplicationService, IFileAppService
    {
        // compile constant 
        private readonly IHostEnvironment env;
        private readonly IRepository<FileDetailStatus, Guid> fileDetailStatusRepo;
        private readonly IGuidGenerator guidGenerator;
        private readonly IUnitOfWorkManager unitOfWorkManager;
        private readonly IRepository<FileGroup, Guid> groupRepo;


        public FileAppService(IRepository<FileGroup, Guid> groupRepo,
            IHostEnvironment env,
            IRepository<FileDetailStatus, Guid> fileDetailStatusRepo,
            IGuidGenerator guidGenerator,
            IUnitOfWorkManager unitOfWorkManager
            )
        {
            this.env = env;
            this.fileDetailStatusRepo = fileDetailStatusRepo;
            this.guidGenerator = guidGenerator;
            this.unitOfWorkManager = unitOfWorkManager;
            this.groupRepo = groupRepo;
        }

        public async Task<IEnumerable<FileTypePreviewDto>> GetFilesByType(string type)
        {
            /*IQueryable<FileGroup> query = await groupRepo.GetQueryableAsync();

            List<FileGroup> groups =  query.Include(x => x.Files).ToList();

            if(groups is null || groups.Count == 0)
            {
                throw new UserFriendlyException("There are no files in database");
            }

            List < FileTypePreviewDto > fileTypePreviews = new();

            foreach (var group in groups)
            {
                foreach (var file in group.Files)
                {
                    if (file.Extension.Contains(type.ToLower()))
                    {
                        FileTypePreviewDto fileTypePreview = new()
                        {
                            Id = file.Id,
                            FileName = file.FileName,
                            Year = group.Year,
                            Extension = file.Extension,
                            CreationTime = file.CreationTime
                        };
                        fileTypePreviews.Add(fileTypePreview);
                        
                    }

                }

            }

            if(fileTypePreviews.Count == 0)
            {
                throw new UserFriendlyException($"There are no files of extension: {type}");
            }

            return fileTypePreviews;*/

            if (string.IsNullOrWhiteSpace(type))
                return new List<FileTypePreviewDto>();

            string lowerType = type.ToLower();

            IQueryable<FileGroup> query = await groupRepo.GetQueryableAsync();

            List<FileTypePreviewDto> filesPreview =
                   await query.SelectMany(g => g.Files.Where(f => f.Extension.Contains(lowerType))
                  .Select(f => new FileTypePreviewDto
                  {
                      Id = f.Id,
                      FileName = f.FileName,
                      Year = g.Year,
                      Extension = f.Extension,
                      CreationTime = f.CreationTime

                  })).ToListAsync();

            return filesPreview;


        }

        public async Task<List<int>> GetAvailableYears()
        {


            IQueryable<FileGroup> query = await groupRepo.GetQueryableAsync();


            List<int> years = await query.Select(x => x.Year).OrderBy(n => n).ToListAsync();

            return years;


        }

        public async Task<IRemoteStreamContent> DownloadByYearAsync(int year)
        {
            /// hrr
            /// transac

            IQueryable<FileGroup> query = await groupRepo.WithDetailsAsync(x => x.Files);

            FileGroup? group = await query.FirstOrDefaultAsync(x => x.Year == year);

            if (group is null)
            {
                throw new UserFriendlyException($"No files found for year {year}.");
            }

            if (group.Files == null || group.Files.Count == 0)
            {
                throw new UserFriendlyException($"No files uploaded for {year}.");
            }

            List<string> filePaths = group.Files.Select(x => Path.Combine(env.ContentRootPath, x.FilePath).Replace("\\", "/")).ToList();

            foreach (var filePath in filePaths)
            {
                if (!File.Exists(filePath))
                {
                    throw new UserFriendlyException($"{filePath} does not exist");
                }
            }

            if (filePaths.Count == 1)
            {
                string filePath = filePaths[0];

                FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read);
                string fileName = Path.GetFileName(filePath);

                return new RemoteStreamContent(fileStream, fileName, "application/octet-stream");

            }

            MemoryStream memoryStream = new MemoryStream();


            using (ZipArchive archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var filePath in filePaths)
                {


                    var entry = archive.CreateEntry(Path.GetFileName(filePath), CompressionLevel.Fastest);
                    using var entryStream = entry.Open();
                    using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    await fileStream.CopyToAsync(entryStream);

                }
            }
            memoryStream.Position = 0;
            string zipFileName = $"Files_{year}.zip";
            //octet-stream
            //content-result
            return new RemoteStreamContent(memoryStream, zipFileName, "application/zip");
        }

        public async Task<List<FileDetailDto>> GetFilesPreviewAsync(int year)
        {
                if (!await groupRepo.AnyAsync(x => x.Year == year))
                {
                
                throw new UserFriendlyException($"The year: {year} is not uploaded in the database");
                }

                IQueryable<FileGroup> query = await groupRepo.GetQueryableAsync();

                FileGroup? group = await query.Include(x => x.Files).FirstOrDefaultAsync(x => x.Year == year);

                if (group == null)
                {
                    throw new UserFriendlyException("Cannot retrive the file");
                }

                List<FileDetailDto> files = group.Files.Select(file => new FileDetailDto
                {
                    Id = file.Id,
                    FileName = file.FileName,
                    FilePath = file.FilePath,
                    Extension = file.Extension,
                    Date = file.CreationTime

                }).ToList();

                return files;
            
        }


        //[UnitOfWork] //Using uow.current.Completed approach 
        /*        public async Task<FileGroupDto> UploadAsync([FromForm] FileUploadDto uploadDto)
                {

                    if (uploadDto.Files.Count == 0)
                    {
                        throw new UserFriendlyException("Files not selected");

                    }

                    if (await groupRepo.AnyAsync(x => x.Year == uploadDto.Year))
                    {
                        throw new UserFriendlyException($"This year {uploadDto.Year} already exists.");
                    }

                    ValidateExtension(uploadDto.Files);

                    try
                    {

                        FileGroup group = new FileGroup(uploadDto.Year, uploadDto.Description);

                        await groupRepo.InsertAsync(group, autoSave: true);

                        FileGroupDto tempDto = new()
                        {
                            Id = group.Id,
                            Year = group.Year,
                            CreationTime = DateTime.Now,
                            Description = group.Description,
                            Files = group.Files.Select(x => new FileDetailDto
                            {
                                Id = x.Id,
                                FileName = x.FileName,
                                Extension = x.Extension,
                                Date = x.CreationTime,
                                Status = "Uploading"
                            }).ToList()
                        };

                        //List<FileDetail> fileDetails = new();

                        //List<byte[]> byteArrays = new List<byte[]>();

                        List<HangfireUploadDto> backgroundDtos = new();

                        foreach (var file in uploadDto.Files)
                        {

                            //var safeName = Path.GetFileName(file.FileName);

                            using (var memoryStream = new MemoryStream())
                            {
                                await file.CopyToAsync(memoryStream);

                                backgroundDtos.Add(new HangfireUploadDto
                                {
                                    FileDetailId = guidGenerator.Create(),
                                    Content = memoryStream.ToArray(),
                                    FileName = Path.GetFileName(file.FileName)
                                });

                            }

                            //await File.WriteAllBytesAsync(destPath, byteArray);

                            //var destPath = Path.Combine(yearFolder, safeName);

                            //using (var stream = new FileStream(destPath, FileMode.Create))
                            //{
                            //    await file.CopyToAsync(stream);
                            //}

                            //var relativePath = Path.Combine("uploads", uploadDto.Year.ToString(), safeName).Replace("\\", "/");

                            //Guid fileId = guidGenerator.Create();

                            //FileDetail detail = new FileDetail(fileId, group.Id, safeName, "", Path.GetExtension(safeName));

                            //FileDetailStatus status = new FileDetailStatus(guidGenerator.Create(), fileId, 1, DateTime.Now);

                            //detail.AddFileDetailStatus(status);


                            //fileDetails.Add(detail);


                            //await fileDetailStatusRepo.InsertAsync(status);

                        }


                        unitOfWorkManager.Current.OnCompleted(() =>
                        {
                            BackgroundJob.Enqueue<IFileUploadBackgroundService>(services => services.ProcessUpload(group.Id,uploadDto.Year, backgroundDtos));

                          return Task.CompletedTask;

                        });



                        //FileGroupDto tempDto = new()
                        //{
                        //    Id = group.Id,
                        //    Year = group.Year,
                        //    CreationTime = DateTime.Now,
                        //    Description = group.Description,
                        //    Files = group.Files.Select(x => new FileDetailDto
                        //    {
                        //        Id = x.Id,
                        //        FileName = x.FileName,
                        //        Extension = x.Extension,
                        //        Date = x.CreationTime,
                        //        Status = "Uploading"
                        //    }).ToList()
                        //};


                        //Hangfire Implementation

                        //BackgroundJob.Enqueue<IFileUploadBackgroundService>(
                        //    service => service.ProcessUpload(group.Id, uploadDto)
                        //);


                        return tempDto;
                    }
                    catch
                    {
                        throw;
                    }
                }*/

        // using var(IUnitOfWork for this: another approach)
        [UnitOfWork(IsDisabled = true)]
        public async Task<FileGroupDto> UploadAsync([FromForm] FileUploadDto uploadDto)
        {

            if (uploadDto.Files.Count == 0)
            {
                throw new UserFriendlyException("Files not selected");

            }

            if (await groupRepo.AnyAsync(x => x.Year == uploadDto.Year))
            {
                throw new UserFriendlyException($"This year {uploadDto.Year} already exists.");
            }

            ValidateExtension(uploadDto.Files);

            Guid tempId;
            List<HangfireUploadDto> backgroundDtos = new();
            FileGroupDto tempDto;

            try
            {

                using (var uow = unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {

                    FileGroup group = new FileGroup(uploadDto.Year, uploadDto.Description);

                    await groupRepo.InsertAsync(group, autoSave: true);

                    tempId = group.Id;

                    tempDto = new()
                    {
                        Id = group.Id,
                        Year = group.Year,
                        CreationTime = DateTime.Now,
                        Description = group.Description,
                        Files = new List<FileUploadingResponse>()

                    };

                    foreach (var file in uploadDto.Files)
                    {
                        FileUploadingResponse fileUploadingResponse = new()
                        {
                            FileName = file.FileName,
                            Status = "Uploading"
                        };

                        tempDto.Files.Add(fileUploadingResponse);

                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);

                            backgroundDtos.Add(new HangfireUploadDto
                            {
                                FileDetailId = guidGenerator.Create(),
                                Content = memoryStream.ToArray(),
                                FileName = Path.GetFileName(file.FileName)
                            });

                        }

                    }

                    await uow.CompleteAsync();
                }

                BackgroundJob.Enqueue<IFileUploadBackgroundService>(services => services.ProcessUpload(tempId, uploadDto.Year, backgroundDtos));


                return tempDto;
            }
            catch
            {
                throw;
            }
        }




        //backup upload logic
        /*public async Task<FileGroupDto> UploadAsync([FromForm] FileUploadDto uploadDto)
         {

             if (uploadDto.Files.Count == 0)
             {
                 throw new UserFriendlyException("Files not selected");

             }

             if (await groupRepo.AnyAsync(x => x.Year == uploadDto.Year))
             {
                 throw new UserFriendlyException($"This year {uploadDto.Year} already exists.");
             }

             ValidateExtension(uploadDto.Files);

             try
             {

                 FileGroup group = new FileGroup(uploadDto.Year, uploadDto.Description);

                 //local upload logic
                 var uploadsRoot = Path.Combine(env.ContentRootPath, "uploads");
                 var yearFolder = Path.Combine(uploadsRoot, uploadDto.Year.ToString());
                 Directory.CreateDirectory(yearFolder);


                 List<FileDetail> fileDetails = new();


                 foreach (var file in uploadDto.Files)
                 {

                     var safeName = Path.GetFileName(file.FileName);
                     var destPath = Path.Combine(yearFolder, safeName);



                     using (var stream = new FileStream(destPath, FileMode.Create))
                     {
                         await file.CopyToAsync(stream);
                     }

                     var relativePath = Path.Combine("uploads", uploadDto.Year.ToString(), safeName).Replace("\\", "/");

                     Guid fileId = guidGenerator.Create();

                     FileDetail detail = new FileDetail(fileId, group.Id, safeName, relativePath, Path.GetExtension(safeName));

                     fileDetails.Add(detail);
                 }
                 group.AddFile(fileDetails);

                 await groupRepo.InsertAsync(group, autoSave: true);


                 FileGroupDto tempDto = new()
                 {
                     Id = group.Id,
                     Year = group.Year,
                     CreationTime = DateTime.Now,
                     Description = group.Description,
                     Files = group.Files.Select(x => new FileDetailDto
                     {
                         Id = x.Id,
                         FileName = x.FileName,
                         FilePath = x.FilePath,
                         Extension = x.Extension,
                         date = x.CreationTime,
                     }).ToList()
                 };

                 return tempDto;
             }
             catch
             {
                 throw;
             }
         }*/



        /*private string UploadInLocalDevice(FileUploadDto uploadDto)
        {
            var uploadsRoot = Path.Combine(env.ContentRootPath, "uploads");
            var yearFolder = Path.Combine(uploadsRoot, uploadDto.Year.ToString());
            Directory.CreateDirectory(yearFolder);

            FileGroup group = new FileGroup(uploadDto.Year, uploadDto.Description);

            List<FileDetail> fileDetails = new();


            foreach (var file in uploadDto.Files)
            {

                var safeName = Path.GetFileName(file.FileName);
                var destPath = Path.Combine(yearFolder, safeName);



                using (var stream = new FileStream(destPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = Path.Combine("uploads", uploadDto.Year.ToString(), safeName).Replace("\\", "/");

                Guid fileId = guidGenerator.Create();

                FileDetail detail = new FileDetail(fileId, group.Id, safeName, relativePath, Path.GetExtension(safeName));

                fileDetails.Add(detail);
            }
            group.AddFile(fileDetails);



        }

        dont use loop to check for each extension
            use linq methods

         private void ValidateExtension(IFormFileCollection files)
        {
            string[] allowed = { ".pdf", ".doc", ".docx" };

            foreach (var file in files)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext))
                {
                    throw new UserFriendlyException("Only PDF and Word Files are allowed");

                }
            }

        }*/
        private void ValidateExtension(IFormFileCollection files)
        {
            // or -> any
            // 

            string[] allowed = { ".pdf", ".doc", ".docx" };

            //file path.extension. lower , allowed (".pdf, .doc. docx ")

            if (files.Any(file => !allowed.Contains(Path.GetExtension(file.FileName).ToLowerInvariant())))
            {
                throw new UserFriendlyException("Only PDF and Word Files are allowed");
            }

        }
    }
}

