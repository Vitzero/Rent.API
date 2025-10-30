using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rent.API.Models;

namespace Rent.API.Database.Configurations
{
    public class ClientTypeConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("clients");

            builder.HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnType("bigint")
                .HasColumnName("id")
                .IsRequired();

            builder
                .Property(x => x.UserId)
                .HasColumnType("bigint")
                .HasColumnName("user_id")
                .IsRequired();

            builder
                .HasOne(x => x.User)
                .WithOne()
                .HasForeignKey<Client>(x => x.UserId)
                .IsRequired();
        }
    }
}
