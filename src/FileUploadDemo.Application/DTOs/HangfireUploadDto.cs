using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileUploadDemo.DTOs
{
    public class HangfireUploadDto
    {
        public Guid FileDetailId { get; set; }

        //public int Year { get; set; }

        public byte[] Content { get; set; }

        public string FileName { get; set; }

    }
    /* public class HangfireUploadDto
     {
         public Guid FileGroupId { get; set; }
         //public int Year { get; set; }
         public List<byte[]> Contents { get; set; }

         public string FileName { get; set; }

     }*/
}
