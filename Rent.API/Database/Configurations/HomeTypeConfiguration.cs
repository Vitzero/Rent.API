using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rent.API.Models;

namespace Rent.API.Database.Configurations
{
    public class HomeTypeConfiguration : IEntityTypeConfiguration<Home>
    {
        public void Configure(EntityTypeBuilder<Home> builder)
        {
            builder.ToTable("homes");

            builder.HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnType("bigint")
                .HasColumnName("id")
                .IsRequired();

            builder
                .Property(x => x.MonthlyRentPrice)
                .HasColumnType("decimal")
                .HasColumnName("monthly_rent_price")
                .IsRequired();

            builder
                .Property(x => x.SellPrice)
                .HasColumnType("decimal")
                .HasColumnName("sell_price")
                .IsRequired();

            builder
                .Property(x => x.TotalArea)
                .HasColumnType("decimal")
                .HasColumnName("total_area")
                .IsRequired();

            builder
                .Property(x => x.OwnerId)
                .HasColumnType("bigint")
                .HasColumnName("owner_id")
                .IsRequired();

            builder
                .Property(x => x.AddressId)
                .HasColumnType("bigint")
                .HasColumnName("address_id")
                .IsRequired();

            builder
                .HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .IsRequired();

            builder
                .HasOne(x => x.Address)
                .WithOne()
                .HasForeignKey<Home>(x => x.AddressId)
                .IsRequired();
        }
    }
}
