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
            return _repo.GetAll();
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
