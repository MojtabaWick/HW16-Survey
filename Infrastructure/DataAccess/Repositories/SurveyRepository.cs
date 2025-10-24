using HW16.DTOs;
using HW16.Entities;
using HW16.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace HW16.Infrastructure.DataAccess.Repositories
{
    public class SurveyRepository
    {
        private readonly AppDbContext _db = new();

        public void Add(Survey s)
        {
            _db.Surveys.Add(s);
            Save();
        }

        public List<SurveyDto> GetAll()
        {
            var surveys = _db.Surveys
                      .Include(s => s.CreatorUser)
                      .Include(s => s.Questions)
                      .ThenInclude(q => q.Options)
                      .ThenInclude(o => o.Votes);
            var dtos = new List<SurveyDto>();

            foreach (var s in surveys)
            {
                int userVotesCount = 0;
                for (var i = 0; i < s.Votes.Count - 1; i++)
                {
                    var v = s.Votes[i];
                    if (v.UserId == s.Votes[i + 1].UserId)
                    {
                        continue;
                    }
                    else
                    {
                        userVotesCount++;
                    }
                }
                var dto = new SurveyDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    CreatorUsername = s.CreatorUser.Username,
                    VotesCount = userVotesCount,
                };

                foreach (var q in s.Questions)
                {
                    var qDto = new QuestionDto { Id = q.Id, Text = q.Text, QVotesCount = q.Votes.Count };
                    foreach (var o in q.Options)
                    {

                        qDto.Options.Add(new OptionDto
                        {
                            Id = o.Id,
                            Text = o.Text,
                            VoteCount = o.Votes.Count,
                        });
                    }
                    dto.Questions.Add(qDto);
                }

                dtos.Add(dto);
            }
            return dtos.ToList();
        }

        public Survey? GetById(int id)
        {
            return _db.Surveys
                      .Include(s => s.CreatorUser)
                      .Include(s => s.Questions)
                      .ThenInclude(q => q.Options)
                      .ThenInclude(o => o.Votes)
                      .FirstOrDefault(s => s.Id == id);
        }

        public void Delete(int id)
        {
            var s = GetById(id);
            ;
            if (s != null && s.Votes.Count != 0)
            {
                _db.Surveys.Remove(s);
                Save();
            }
            else if (s != null && s.Votes.Count == 0)
            {
                throw new Exception("can't delete the survey , cause there is not any votes.");
            }
            else
            {
                throw new Exception("vote id not found.");
            }
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
