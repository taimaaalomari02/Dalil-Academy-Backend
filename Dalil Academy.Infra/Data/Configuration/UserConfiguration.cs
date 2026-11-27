using Dalil_Academy.core.Entities;
using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.Infra.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>

    {
        public void Configure(
     EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.Property(u => u.Role)
                .HasMaxLength(200);
       
        }
    }
}
