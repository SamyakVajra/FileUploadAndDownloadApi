using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace FileUploadDemo.DTOs
{
    
    public class FileGroupDto
    {
      
        public Guid Id { get; set; }
        public int Year { get; set; } 
        public string Description { get; set; } 
        public List<FileUploadingResponse> Files { get; set; } 
        public DateTime CreationTime { get; set; }
        

    }

    public class FileUploadDto
    {
        [Required]
        public int Year { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        public IFormFileCollection Files { get; set; }

    }
}
