namespace Contracts.DayResults
{
    public class DayResultItem
    {
        public DateTime Day    { get; set; }
        public List<LessonResultModel> Lessons { get; set; }
        public int Count => Lessons.Count;
    }
}
