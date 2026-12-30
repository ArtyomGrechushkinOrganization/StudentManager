using Contracts.Notifier;
using Database.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scheduler.Interfaces;
using Scheduler.JobsOptions;


namespace Scheduler.Jobs;

public class NotifierJob : IJob
{
    private readonly ILogger<NotifierJob> _logger;
    private readonly IOptions<NotifierJobOptions> _options;
    private readonly DbContextOptions<DataContext> _dbOptions;

    public NotifierJob(ILogger<NotifierJob> logger, IOptions<NotifierJobOptions> options, DbContextOptions<DataContext> dbOptions)
    {
        _logger = logger;
        _options = options;
        _dbOptions = dbOptions;
    }
    

    public async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = _options.Value;

        _logger.LogInformation(
            "Уведомления перед сном: {Sleep}",
            options.IsSleepNotificationsEnabled);

        _logger.LogInformation(
            "Уведомления за час до урока: {ShortTime}",
            options.IsShortTimeNotificationsEnabled);

        _logger.LogInformation(
            "Время уведомления перед сном: {SleepTime}",
            options.SleepTime);

        _logger.LogInformation(
            "Время до урока: {ShortTimeBeforeLesson}",
            options.ShortTimeBeforeLesson);
        
        await using var Db = new DataContext(_dbOptions);
        var Date = DateTime.UtcNow.AddDays(1).Date;
        var lessons = await Db.Lessons.Where(l => l.StartedAt >= Date && l.StartedAt <= Date.AddDays(1)).
            Select(l => 
                new NotifierMessage 
                    {Lesson = new NotifierLessonModel
                        {
                            Id = l.Id,
                            LessonTime = l.StartedAt
                        },
                        TimeLeft = l.StartedAt - DateTime.UtcNow, 
                        Student = new NotifierStudentModel
                        {
                            Id = l.StudentId,
                            Name = l.Student.Name
                        }
                    }).ToListAsync();
        
        var DateOneHoursBeforeLesson = DateTime.UtcNow.AddHours(-1);
        var lessonsOneHoursBeforeLesson = await Db.Lessons.Where(l => l.StartedAt >= DateOneHoursBeforeLesson && l.StartedAt <= DateOneHoursBeforeLesson.AddHours(1)).
            Select(l => 
                new NotifierMessage 
                {Lesson = new NotifierLessonModel
                    {
                        Id = l.Id,
                        LessonTime = l.StartedAt
                    },
                    TimeLeft = l.StartedAt - DateTime.UtcNow, 
                    Student = new NotifierStudentModel
                    {
                        Id = l.StudentId,
                        Name = l.Student.Name
                    }
                }).ToListAsync();

        await Task.CompletedTask;
    }
}