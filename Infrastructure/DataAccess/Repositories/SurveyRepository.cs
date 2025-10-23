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

        public List<Survey> GetAll()
        {
            return _db.Surveys
                      .Include(s => s.CreatorUser)
                      .Include(s => s.Questions)
                      .ThenInclude(q => q.Options)
                      .ThenInclude(o => o.Votes)
                      .ToList();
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
