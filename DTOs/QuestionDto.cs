namespace HW16.DTOs
{
    public class QuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int QVotesCount { get; set; }
        public List<OptionDto> Options { get; set; } = new();
    }
}
