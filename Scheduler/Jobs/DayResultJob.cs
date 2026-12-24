using Database.Data;
using Database.Enums;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Contracts.DayResults;
using Scheduler.Interfaces;
using Scheduler.JobsOptions;

namespace Scheduler.Jobs
{
    public class DayResultJob : IJob
    {
        private readonly IHubContext<LessonHub> hubContext;
        private readonly IOptions<DayResultJobOptions> options;
        private readonly DbContextOptions<DataContext> dbOptions;
        private readonly IHttpClientFactory httpClientFactory;

        public DayResultJob(IHubContext<LessonHub> hubContext, IOptions<DayResultJobOptions> options, DbContextOptions<DataContext> dbOptions, IHttpClientFactory httpClientFactory)
        {
            this.hubContext = hubContext;
            this.options = options;
            this.dbOptions = dbOptions;
            this.httpClientFactory = httpClientFactory;
        }

        public async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var Db = new DataContext(dbOptions);

            var lessons = new List<LessonResultModel>();

            var minStartTime = DateTime.UtcNow - options.Value.StartOffset;
            
            lessons = await Db.Lessons.Where(l => minStartTime < l.StartedAt && l.Status == ELessonStatus.Planned && l.EndAt < DateTime.UtcNow).Select(l => new LessonResultModel { StartAt = l.StartedAt, StudentId = l.StudentId, Id = l.Id }).AsNoTracking().ToListAsync();

            var studentsInfo = await Db.Students.Where(s => lessons.Select(l => l.StudentId).Contains(s.Id)).Select(s => new {s.Name, s.IsTemporary, s.Id}).ToDictionaryAsync(k => k.Id, v => v);
           
            foreach (var lesson in lessons)
            {
                lesson.Name = studentsInfo[lesson.StudentId].Name;
                lesson.IsTemporary = studentsInfo[lesson.StudentId].IsTemporary;
            }           

            var lessonsByDay = lessons.GroupBy(l => l.StartAt.Date).Select(l => new DayResultItem { Day = l.Key, Lessons = l.ToList() }).OrderByDescending(l => l.Day).ToList();

            var message = new DayResultMessage() { DayResults = lessonsByDay };

            await hubContext.Clients.All.SendAsync("DayResultJob", message);

            return;
        }
    }
}