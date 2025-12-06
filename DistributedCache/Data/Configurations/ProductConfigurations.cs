using DistributedCache.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributedCache.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(p => p.Price)
                    .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.HasData(
                new Product { Id = 1, Name = "Laptop", Price = 999.99m },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99m },
                new Product { Id = 3, Name = "Tablet", Price = 299.99m },
                new Product { Id = 4, Name = "Headphones", Price = 89.99m },
                new Product { Id = 5, Name = "Smartwatch", Price = 199.99m },
                new Product { Id = 6, Name = "Camera", Price = 599.99m },
                new Product { Id = 7, Name = "Printer", Price = 149.99m },
                new Product { Id = 8, Name = "Monitor", Price = 249.99m },
                new Product { Id = 9, Name = "Keyboard", Price = 49.99m },
                new Product { Id = 10, Name = "Mouse", Price = 29.99m }
            );
        }
    }
}
