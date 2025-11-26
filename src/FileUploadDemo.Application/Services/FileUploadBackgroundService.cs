using FileUploadDemo.DTOs;
using FileUploadDemo.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Volo.Abp.Validation.StringValues;

namespace FileUploadDemo.Services
{
    public class FileUploadBackgroundService : IFileUploadBackgroundService
    {
        private readonly IRepository<FileGroup, Guid> groupRepo;
        private readonly IRepository<FileDetailStatus, Guid> fileDetailStatusRepo;
        private readonly IHostEnvironment env;
        private readonly IGuidGenerator guidGenerator;
        private readonly IUnitOfWorkManager unitOfWorkManager;

        public FileUploadBackgroundService(IRepository<FileGroup, Guid> groupRepo, IRepository<FileDetailStatus, Guid> fileDetailStatusRepo, IHostEnvironment env, IGuidGenerator guidGenerator, IUnitOfWorkManager unitOfWorkManager)
        {
            this.groupRepo = groupRepo;
            this.fileDetailStatusRepo = fileDetailStatusRepo;
            this.env = env;
            this.guidGenerator = guidGenerator;
            this.unitOfWorkManager = unitOfWorkManager;
        }


        //[UnitOfWork(IsDisabled = true)]
        //[UnitOfWork]
        public async Task ProcessUpload(Guid groupId, int year, List<HangfireUploadDto> uploadDto)
        {

            using (var uow = unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
            {

                FileGroup? group = await groupRepo.FirstOrDefaultAsync(x => x.Id == groupId);
                List<FileDetail> fileDetails = new();


                if (group == null)
                {
                    throw new UserFriendlyException("There is no groupId in the database");
                }

                var uploadsRoot = Path.Combine(env.ContentRootPath, "uploads");
                var yearFolder = Path.Combine(uploadsRoot, year.ToString());
                Directory.CreateDirectory(yearFolder);

                foreach (var dto in uploadDto)
                {


                    //FileDetail? fileDetail = group.Files.FirstOrDefault(x => x.FileName == Path.GetFileName(dto.FileName));
                    var safeName = Path.GetFileName(dto.FileName);
                    var destPath = Path.Combine(yearFolder, safeName);
                    var relativePath = Path.Combine("uploads", year.ToString(), safeName)
                        .Replace("\\", "/");

                    FileDetail detail = new FileDetail(dto.FileDetailId, group.Id, dto.FileName, relativePath, Path.GetExtension(safeName));




                    FileDetailStatus status = new FileDetailStatus(guidGenerator.Create(), dto.FileDetailId, 1, DateTime.Now);


                    try
                    {

                        await File.WriteAllBytesAsync(destPath, dto.Content);

                        status.UpdateStatus(2, DateTime.Now);


                    }
                    catch (Exception)
                    {
                        status.UpdateStatus(3, DateTime.Now);

                    }

                    detail.AddFileDetailStatus(status);

                    fileDetails.Add(detail);

                }
                group.AddFile(fileDetails);

                await groupRepo.UpdateAsync(group, autoSave: true);

                //await fileDetailStatusRepo.InsertAsync(status);

                await uow.CompleteAsync();
            }



        }
    }
}
