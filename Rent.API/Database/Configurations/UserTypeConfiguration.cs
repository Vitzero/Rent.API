using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rent.API.Models;

namespace Rent.API.Database.Configurations
{
    public class UserTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnType("bigint")
                .HasColumnName("id")
                .IsRequired();

            builder
                .Property(x => x.FullName)
                .HasColumnType("varchar(255)")
                .HasColumnName("full_name")
                .IsRequired();

            builder
                .Property(x => x.Email)
                .HasColumnType("varchar(255)")
                .HasColumnName("email")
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
        }
    }
}
