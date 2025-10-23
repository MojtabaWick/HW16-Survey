using HW16.Entities;
using HW16.Infrastructure.DataAccess.Repositories;

namespace HW16.Services
{
    public class VoteService
    {
        private readonly VoteRepository _repo = new();

        public bool HasUserVoted(int userId, int surveyId)
        {
            return _repo.HasUserVoted(userId, surveyId);
        }

        public void AddVote(int userId, int surveyId, int questionId, int optionId)
        {
            var v = new Vote
            {
                UserId = userId,
                SurveyId = surveyId,
                QuestionId = questionId,
                SelectedOptionId = optionId
            };
            _repo.Add(v);
        }
    }
}
