using System;
using System.Collections.Generic;
using System.Text;
using SalesSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace SalesSystem.Data.ModelConfiguration
{
    internal class CustomerEntityTypeConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.CustomerId).IsClustered(true);
            builder.Property(c => c.CustomerName)
                .IsRequired(true)
                .HasMaxLength(100)
                .IsUnicode(true);

            builder.Property(c => c.Email).IsUnicode(false).HasMaxLength(80);
            builder.Property(c => c.CreditCardNumber)
                .HasColumnType("varchar")
                .HasMaxLength(16)
                .IsUnicode(false);


        }

    }
}