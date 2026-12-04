using Database.Enums;

namespace Controllers.Models;

public class UpdateLessonRequest
{
    public Guid Id { get; set; }
    public ELessonStatus Status { get; set; }
}