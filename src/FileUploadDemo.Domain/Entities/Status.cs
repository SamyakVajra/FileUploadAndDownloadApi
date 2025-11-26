using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace FileUploadDemo.Entities
{
    public class Status : Entity<int>
    {
        public string Name { get; private set; }

        private Status() { }

        public Status(int id, string name)
        {
            Id = id;
            Name = name;

        }

    }
}
