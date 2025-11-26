using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace FileUploadDemo.Entities
{
    public class FileDetail : FullAuditedEntity<Guid>
    {
        public Guid FileGroupId { get; private set; }
        public string FileName { get; private set; }
        public string FilePath { get; private set; }
        public string Extension { get; private set; }


        //nav property

        public ICollection<FileDetailStatus> FileDetailStatus { get; private set; }

        private FileDetail() { }

        public FileDetail(Guid fileId, Guid fileGroupId, string fileName, string filePath, string extension)
        {
            Id = fileId;
            FileGroupId = fileGroupId;
            FileName = fileName;
            FilePath = filePath;
            Extension = extension;
            FileDetailStatus = new List<FileDetailStatus>();
        }

        public void UpdateFilePath(string filePath)
        {
            FilePath = filePath;

        }

        public void AddFileDetailStatus(FileDetailStatus fileDetailStatuses)
        {    
            FileDetailStatus.Add(fileDetailStatuses);
        }
        
    }
}
