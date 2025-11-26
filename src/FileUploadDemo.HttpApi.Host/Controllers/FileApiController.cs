using FileUploadDemo.DTOs;
using FileUploadDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Account.Web;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Content;

namespace FileUploadDemo.Controllers
{
    [Route("api/files")]
    [ApiController]
    public class FileApiController : AbpControllerBase
    {
        private readonly IFileAppService fileAppService;

        public FileApiController(IFileAppService fileAppService)
        {
            this.fileAppService = fileAppService;
        }


        [HttpGet]
        public async Task<IActionResult> GetFile([FromQuery] string type)
        {
            if (String.IsNullOrEmpty(type))
            {
                return BadRequest("Please provide a valid extention type.");
            }

            try
            {

                IEnumerable<FileTypePreviewDto> fileTypeDto = await fileAppService.GetFilesByType(type);

                if (!fileTypeDto.Any())
                {
                    return NotFound($"No files found with the extension: {type}");
                }

                return Ok(fileTypeDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }


        }

        [HttpGet("years")]
        public async Task<IActionResult> GetAvailableYears()
        {
            try
            {

                List<int> years = await fileAppService.GetAvailableYears();

                if (!years.Any())
                {
                    return NotFound("There are no data in the database");
                }
                return Ok(years);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occured", details = ex.Message });
            }


        }

        [HttpGet("years/{year}/preview")]

        public async Task<IActionResult> FilePreview([FromRoute] int year)
        {
            if(year <= 0)
            {
                return BadRequest();
            }

            try
            {
               List<FileDetailDto> files = await fileAppService.GetFilesPreviewAsync(year);

                if (!files.Any())
                {
                    return NotFound($"There are no files in the year: {year}");
                }

                return Ok(files);
            }
            catch(UserFriendlyException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }

        [HttpGet("years/{year}/download")]

        public async Task<IActionResult> DownloadFiles([FromRoute] int year)
        {
            if (year <= 0 )
            {
                return BadRequest("Please enter a valid year");
            }

            try
            {
               IRemoteStreamContent fileContent =  await fileAppService.DownloadByYearAsync(year);
                return File(fileContent.GetStream(), fileContent.ContentType, fileContent.FileName);
            }
            catch(UserFriendlyException ex)
            {
                return NotFound(ex.Message);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred", details = ex.Message });
            }
        }

        [HttpPost("upload")]

        public async Task<IActionResult> UploadFiles([FromForm] FileUploadDto uploadDto)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("error", "Please provide required data");
                return BadRequest(ModelState);
            }
            try
            {
                var result = await fileAppService.UploadAsync(uploadDto);
                return Ok(result);
            }
            catch (UserFriendlyException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }

        }
    }
}
