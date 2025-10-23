using HW16.Entities;
using HW16.Infrastructure.DataBase;

namespace HW16.Infrastructure.DataAccess.Repositories
{
    public class VoteRepository
    {
        private readonly AppDbContext _db = new();

        public void Add(Vote v)
        {
            _db.Votes.Add(v);
            _db.SaveChanges();
        }

        public List<Vote> GetVotesBySurvey(int surveyId)
        {
            return _db.Votes.Where(v => v.SurveyId == surveyId).ToList();
        }

        public bool HasUserVoted(int userId, int surveyId)
        {
            return _db.Votes.Any(v => v.UserId == userId && v.SurveyId == surveyId);
        }
    }
}
