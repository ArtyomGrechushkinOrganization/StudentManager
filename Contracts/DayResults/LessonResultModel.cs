namespace Contracts.DayResults
{
    public class LessonResultModel
    {
        public string Name  { get; set; }
        public Guid Id { get; set; }
        public DateTime StartAt { get; set; }
        public int StudentId { get; set; }
        public bool IsTemporary { get; set; }
    }
}
