using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Base
{
    public class BaseDmlEntityConfiguration<T>(IHelperService helperService) : IEntityTypeConfiguration<T> where T : BaseEntityOnlyDml
    {
        

        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DmlDate)
                    .IsRequired()
                    .HasDefaultValueSql(helperService.GetCurrentTimestampFunction());

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                    .HasMaxLength(10)
                    .HasDefaultValue("I");
        }

    }
}
