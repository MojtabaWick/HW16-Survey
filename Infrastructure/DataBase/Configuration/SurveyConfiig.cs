using HW16.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16.Infrastructure.DataBase.Configuration
{
    public class SurveyConfiig : IEntityTypeConfiguration<Survey>
    {
        public void Configure(EntityTypeBuilder<Survey> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasOne(s => s.CreatorUser)
                   .WithMany(u => u.CreatedSurveys)
                   .HasForeignKey(s => s.CreatorUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Questions)
                   .WithOne(q => q.Survey)
                   .HasForeignKey(q => q.SurveyId);

            builder.HasMany(s => s.Votes)
                   .WithOne(v => v.Survey)
                   .HasForeignKey(v => v.SurveyId);

            builder.HasData(
                new Survey { Id = 1, Title = "The Godfather (1972)", CreatorUserId = 1 },
                new Survey { Id = 2, Title = "Al Pacino’s Performance in The Godfather", CreatorUserId = 1 }
            );
        }
    }
}
