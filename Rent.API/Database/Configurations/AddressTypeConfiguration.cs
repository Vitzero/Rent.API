using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rent.API.Models;

namespace Rent.API.Database.Configurations
{
    public class AddressTypeConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("addresses");

            builder.HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnType("bigint")
                .HasColumnName("id")
                .IsRequired();

            builder
                .Property(x => x.AddressLine1)
                .HasColumnType("varchar(255)")
                .HasColumnName("address_line_1")
                .IsRequired();

            builder
                .Property(x => x.AddressLine2)
                .HasColumnType("varchar(255)")
                .HasColumnName("address_line_2")
                .IsRequired(false);

            builder
                .Property(x => x.City)
                .HasColumnType("varchar(255)")
                .HasColumnName("city")
                .IsRequired(false);

            builder
                .Property(x => x.State)
                .HasColumnType("varchar(255)")
                .HasColumnName("state")
                .IsRequired();

            builder
                .Property(x => x.Country)
                .HasColumnType("varchar(255)")
                .HasColumnName("country")
                .IsRequired();

            builder
                .Property(x => x.PostalCode)
                .HasColumnType("varchar(255)")
                .HasColumnName("postal_code")
                .IsRequired();
        }
    }
}
