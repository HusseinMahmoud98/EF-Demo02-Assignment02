using EF_Demo02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo02.Configurations
{
    internal class EmployeeConfiguraton : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .UseIdentityColumn(10, 10);

            builder.Property(e => e.Name)
                .HasColumnType("varchar")
                .HasColumnName("EmpName")
                .HasMaxLength(50)
                .IsRequired();
        }
    }
}
