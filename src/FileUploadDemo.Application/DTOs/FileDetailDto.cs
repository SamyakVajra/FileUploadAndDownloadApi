using FileUploadDemo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileUploadDemo.DTOs
{
    public class FileDetailDto
    {

        public Guid Id { get; set; }
        public string FileName { get;  set; }  
        public string FilePath { get;  set; }
        public string Extension { get; set; }
        public DateTime Date { get; set; }

    }

    public class FileUploadingResponse
    {
        public string FileName { get; set; }
        public string Status { get; set; }
    }
}
