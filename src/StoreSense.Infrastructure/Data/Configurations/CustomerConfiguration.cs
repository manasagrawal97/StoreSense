using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreSense.Domain.Entities;

namespace StoreSense.Infrastructure.Data.Configurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(c => c.Email).IsRequired().HasMaxLength(256);
        builder.Property(c => c.FullName).IsRequired().HasMaxLength(200);

        builder.HasIndex(c => c.Email).IsUnique();
    }
}