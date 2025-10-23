using HW16.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW16.Infrastructure.DataBase.Configuration
{
    public class QuestionConfig : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Text)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.HasOne(q => q.Survey)
                   .WithMany(s => s.Questions)
                   .HasForeignKey(q => q.SurveyId);

            builder.HasMany(q => q.Options)
                   .WithOne(o => o.Question)
                   .HasForeignKey(o => o.QuestionId);

            builder.HasMany(q => q.Votes)
                   .WithOne(v => v.Question)
                   .HasForeignKey(v => v.QuestionId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(

                new Question { Id = 1, SurveyId = 1, Text = "How engaging was the story of the movie?" },
                new Question { Id = 2, SurveyId = 1, Text = "What overall rating would you give the film (1–10)?" },
                new Question { Id = 3, SurveyId = 2, Text = "How would you describe Al Pacino’s overall performance as Michael Corleone?" }
            );
        }
    }
}
