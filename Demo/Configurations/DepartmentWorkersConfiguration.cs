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
    internal class DepartmentWorkersConfiguration : IEntityTypeConfiguration<DepartmentWorkers>
    {
        public void Configure(EntityTypeBuilder<DepartmentWorkers> builder)
        {
            builder.ToView(nameof(DepartmentWorkers));
            builder.HasNoKey();
        }
    }
}
