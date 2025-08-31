using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Configurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.Id).UseIdentityColumn(10, 10);
            builder.Property(e => e.Name).HasColumnName("EmpName").HasColumnType("varchar").HasMaxLength(100);
            builder.Property(e => e.Salary).HasColumnType("money");
            builder.Property(e => e.Address).HasColumnType("varchar").HasMaxLength(50);

            builder.HasOne(e => e.Department).WithMany(d => d.Employees).HasForeignKey(e => e.DepartmentId);
        }
    }
}
