using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreSense.Domain.Entities;

namespace StoreSense.Infrastructure.Data.Configurations;

internal class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasOne(cart => cart.Customer).WithOne(customer => customer.Cart).HasForeignKey<Cart>(cart => cart.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}