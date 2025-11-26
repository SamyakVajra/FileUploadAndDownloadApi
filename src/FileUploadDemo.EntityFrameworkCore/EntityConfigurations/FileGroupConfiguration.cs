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
    public class FileGroupConfiguration : IEntityTypeConfiguration<FileGroup>
    {
        public void Configure(EntityTypeBuilder<FileGroup> builder)
        {
            builder.ToTable("FileGroups");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Year).IsRequired();
            builder.HasIndex(x => x.Year).IsUnique();
            builder.Property(x => x.Description).HasColumnType("text");


            builder.HasMany(x => x.Files)
            .WithOne()
            .HasForeignKey("FileGroupId")
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
