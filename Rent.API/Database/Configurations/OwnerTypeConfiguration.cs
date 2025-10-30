using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rent.API.Models;

namespace Rent.API.Database.Configurations
{
    public class OwnerTypeConfiguration : IEntityTypeConfiguration<Owner>
    {
        public void Configure(EntityTypeBuilder<Owner> builder)
        {
            builder.ToTable("owners");

            builder.HasKey(x => x.Id);

            builder
               .Property(x => x.Id)
               .HasColumnType("bigint")
               .HasColumnName("id")
               .IsRequired();

            builder
                .Property(x => x.CompanyName)
                .HasColumnType("varchar(255)")
                .HasColumnName("company_name")
                .IsRequired();

            builder
                .Property(x => x.PhoneNumber)
                .HasColumnType("varchar(255)")
                .HasColumnName("phone_number")
                .IsRequired();

            builder
                .Property(x => x.Document)
                .HasColumnType("varchar(255)")
                .HasColumnName("document")
                .IsRequired();


            builder
                .Property(x => x.UserId)
                .HasColumnType("bigint")
                .HasColumnName("user_id")
                .IsRequired();

            builder
                .Property(x => x.AddressId)
                .HasColumnType("bigint")
                .HasColumnName("address_id")
                .IsRequired();

            builder
                .HasOne(x => x.User)
                .WithOne()
                .HasForeignKey<Owner>(x => x.UserId)
                .IsRequired();

            builder
                .HasOne(x => x.Address)
                .WithOne()
                .HasForeignKey<Owner>(x => x.AddressId)
                .IsRequired();
        }
    }
}
