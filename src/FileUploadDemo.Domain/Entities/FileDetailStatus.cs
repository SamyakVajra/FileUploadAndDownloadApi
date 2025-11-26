using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace FileUploadDemo.Entities
{
    public class FileDetailStatus : Entity<Guid>
    {
        public Guid FileDetailId { get; private set; }

        public int StatusId { get;private set; }

        public Status Status { get; private set; }  

        public DateTime ModifiedTime { get; private set; }

        //nav property
        public FileDetail FileDetail  { get; private set; }

        private FileDetailStatus()
        {

        }

        public FileDetailStatus(Guid id, Guid fileDetailId, int statusId, DateTime modifiedTime)
        {
            Id = id;
            FileDetailId = fileDetailId;
            StatusId = statusId;
            ModifiedTime = modifiedTime;
        }

        public void UpdateStatus(int statusId, DateTime modifiedTime)
        {
            StatusId = statusId;
            ModifiedTime = modifiedTime;
        }
        
    }
}
