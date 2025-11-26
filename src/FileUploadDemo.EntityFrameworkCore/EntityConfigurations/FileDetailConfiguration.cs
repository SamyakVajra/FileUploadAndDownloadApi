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
    public class FileDetailConfiguration : IEntityTypeConfiguration<FileDetail>
    {
        public void Configure(EntityTypeBuilder<FileDetail> builder)
        {
            builder.ToTable("AppFileDetails");
            builder.HasKey(x => x.Id);
            builder.HasMany(f => f.FileDetailStatus)
                .WithOne(s => s.FileDetail)
                .HasForeignKey(s => s.FileDetailId);
            builder.Property<string>("FileName").IsRequired();
            builder.Property<string>("FilePath").IsRequired();
            builder.Property<string>("Extension").HasMaxLength(20);
            

        }
    }
}
