using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileUploadDemo.DTOs
{
    public class FileTypePreviewDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = null!;

        public int Year { get; set; }

        public string Extension { get; set; } = null!;

        public DateTime CreationTime { get; set; }


    }
}
