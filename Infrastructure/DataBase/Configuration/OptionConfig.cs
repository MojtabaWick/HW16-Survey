using HW16.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16.Infrastructure.DataBase.Configuration
{
    public class OptionConfig : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Text)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasOne(o => o.Question)
                   .WithMany(q => q.Options)
                   .HasForeignKey(o => o.QuestionId);

            builder.HasMany(o => o.Votes)
                   .WithOne(v => v.SelectedOption)
                   .HasForeignKey(v => v.SelectedOptionId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(

              new Option { Id = 1, QuestionId = 1, Text = "Excellent – full of drama and family depth" },
              new Option { Id = 2, QuestionId = 1, Text = "Good – a bit slow but meaningful" },
              new Option { Id = 3, QuestionId = 1, Text = "Average – somewhat predictable" },
              new Option { Id = 4, QuestionId = 1, Text = "Poor – I couldn’t connect with it" },

              new Option { Id = 5, QuestionId = 2, Text = "10 – Absolute masterpiece" },
              new Option { Id = 6, QuestionId = 2, Text = "8–9 – Excellent" },
              new Option { Id = 7, QuestionId = 2, Text = "6–7 – Good" },
              new Option { Id = 8, QuestionId = 2, Text = "4–5 – Average" },
              new Option { Id = 9, QuestionId = 2, Text = "Below 4 – Weak" },


              new Option { Id = 10, QuestionId = 3, Text = "Brilliant – completely convincing and powerful" },
              new Option { Id = 11, QuestionId = 3, Text = "Very good – believable and engaging" },
              new Option { Id = 12, QuestionId = 3, Text = "Average – good, but not outstanding" },
              new Option { Id = 13, QuestionId = 3, Text = "Weak – didn’t fit the role well" }
   );
        }
    }
}
