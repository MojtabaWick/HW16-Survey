using HW16.Entities;
using HW16.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16.Infrastructure.DataBase.Configuration
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Username)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Password)
                   .IsRequired();

            builder.HasMany(u => u.CreatedSurveys)
                   .WithOne(s => s.CreatorUser)
                   .HasForeignKey(s => s.CreatorUserId);

            builder.HasMany(u => u.Votes)
                   .WithOne(v => v.User)
                   .HasForeignKey(v => v.UserId);

            builder.HasData(
                new User { Id = 1, Username = "admin", Password = "1234", Role = RoleEnum.Admin },
                new User { Id = 2, Username = "user1", Password = "1234", Role = RoleEnum.NormalUser },
                new User { Id = 3, Username = "user2", Password = "1234", Role = RoleEnum.NormalUser },
                new User { Id = 4, Username = "user3", Password = "1234", Role = RoleEnum.NormalUser }
            );
        }
    }
}
