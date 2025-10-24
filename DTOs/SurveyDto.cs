namespace HW16.DTOs
{
    public class SurveyDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CreatorUsername { get; set; }
        public int VotesCount { get; set; }
        public List<QuestionDto> Questions { get; set; } = new();
    }
}
