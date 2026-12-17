using Database.Enums;

namespace Contracts.LessonControllers.Requests;

public class UpdateLessonRequest
{
    public Guid Id { get; set; }
    public ELessonStatus Status { get; set; }
}