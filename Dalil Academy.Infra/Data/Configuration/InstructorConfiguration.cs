using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalil_Academy.Infra.Data.Configuration
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(s => s.FullName)
           .IsRequired()
           .HasMaxLength(150);

            builder.Property(s => s.Email)
           .IsRequired()
           .HasMaxLength(200);

            builder.HasIndex(s => s.Email).IsUnique();

        }
    }
}
