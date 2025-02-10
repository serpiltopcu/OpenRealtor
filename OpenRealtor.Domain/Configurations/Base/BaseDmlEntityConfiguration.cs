using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Base
{
    public class BaseDmlEntityConfiguration<T>(string providerName) : IEntityTypeConfiguration<T> where T : BaseEntityOnlyDml
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DmlDate)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");
        }

    }
}
