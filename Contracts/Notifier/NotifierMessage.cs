namespace Contracts.Notifier;

public class NotifierMessage
{
    public NotifierLessonModel Lesson { get; set; }
    public TimeSpan? TimeLeft { get; set; }
    public NotifierStudentModel Student { get; set; }
}