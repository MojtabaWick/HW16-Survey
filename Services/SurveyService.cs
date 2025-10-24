using HW16.DTOs;
using HW16.Entities;
using HW16.Infrastructure.DataAccess.Repositories;

namespace HW16.Services
{
    public class SurveyService
    {
        private readonly SurveyRepository _repo = new();

        public void CreateSurvey(string title, int creatorUserId)
        {
            var s = new Survey
            {
                Title = title,
                CreatorUserId = creatorUserId
            };
            _repo.Add(s);
        }

        public void AddQuestion(int surveyId, string questionText, List<string> options)
        {
            var survey = _repo.GetById(surveyId);
            if (survey == null)
            {
                throw new Exception("survey not found.");
            }

            var question = new Question { Text = questionText, SurveyId = surveyId };
            foreach (var opt in options)
                question.Options.Add(new Option { Text = opt });

            survey.Questions.Add(question);
            _repo.Save();
        }

        public List<SurveyDto>  GetAllSurveys()
        {
            var surveys = _repo.GetAll();
            var dtos = new List<SurveyDto>();

            foreach (var s in surveys)
            {
                int userVotesCount = 0;
                for (var i = 0; i < s.Votes.Count-1; i++)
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
                    var qDto = new QuestionDto { Id = q.Id, Text = q.Text , QVotesCount = q.Votes.Count };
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

            return dtos;
        }

        public void DeleteSurvey(int id)
        {
            _repo.Delete(id);
        }

        public Survey GetSurveyById(int id)
        {
            var survey = _repo.GetById(id);
            if (survey == null)
            {
                throw new Exception("survey id not found.");
            }
            return survey;
        }
    }
}
