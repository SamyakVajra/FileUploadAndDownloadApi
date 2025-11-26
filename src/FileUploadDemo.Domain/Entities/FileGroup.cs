using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace FileUploadDemo.Entities
{
    public class FileGroup : FullAuditedAggregateRoot<Guid>
    {
        public int Year { get; private set; }
        public string Description { get; private set; }

        public virtual ICollection<FileDetail> Files { get; private set; }


        private FileGroup() { }


        public FileGroup(int year, string description)
        {
            Year = year;
            Description = description;
            Files = new List<FileDetail>();
        }

        public void AddFile(List<FileDetail> files)
        {
            Files = files;
        }


    }
}
