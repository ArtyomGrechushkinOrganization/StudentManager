using Database.Enums;

namespace Contracts.LessonControllers.Responses;

public class GetByIdResponse
{
    public Guid Id { get; set; }
    public int StudentId { get; set; }
    public int? Price { get; set; }
    public ELessonStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime StartedAt   { get; set; }
    public DateTime EndAt { get; set; }
    public string? HtmlLink { get; set; }
}