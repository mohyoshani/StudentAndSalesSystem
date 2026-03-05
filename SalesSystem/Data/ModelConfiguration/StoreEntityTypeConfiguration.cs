using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Models;


namespace SalesSystem.Data.ModelConfiguration
{
    internal class StoreEntityTypeConfiguration : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.HasKey(s => s.StoreId).IsClustered(true);
            builder.Property(s => s.StoreName)
                .IsRequired()
                .HasMaxLength(80)
                .IsUnicode(true);
        }
    }
}
