using FileUploadDemo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileUploadDemo.EntityConfigurations
{
    public class FileDetailStatusConfiguration : IEntityTypeConfiguration<FileDetailStatus>
    {
        public void Configure(EntityTypeBuilder<FileDetailStatus> builder)
        {
            builder.ToTable("FileDetailStatus");
            builder.HasKey(x => x.Id);
            builder.HasOne(f => f.Status)
                .WithMany()
                .HasForeignKey(f => f.StatusId);


        }
    }
}
