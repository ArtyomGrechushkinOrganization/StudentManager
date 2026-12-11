namespace Contracts.DayResults
{
    public class DayResultMessage
    {
        public Guid MessageId { get; set; } = Guid.NewGuid();
        public List<DayResultItem> DayResults { get; set; }
    }
}
