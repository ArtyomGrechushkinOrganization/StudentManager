using Database.Data;
using Database.Enums;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scheduler.DTOs;
using Scheduler.JobsOptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Jobs
{
    public class DayResultJob: IJob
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
            /*await using var Db = new DataContext(dbOptions);

            var lessons = new List<LessonResultModel>();

            lessons = await Db.Lessons.Where(l => (DateTime.Now - l.StartedAt) >= options.Value.StartOffset && l.Status == ELessonStatus.Planned).Select(l => new LessonResultModel {StartAt = l.StartedAt.Date, Name = l.Student.Name, Status = l.Status}).AsNoTracking().ToListAsync();
            var lessonsByDay = lessons.GroupBy(l => l.StartAt.Date).Select(l => new { Date = l.Key, Lessons = l.ToList()}).ToList();*/

            await NotifyAsync();
            
            return;
        }

        public Task NotifyAsync() =>
                hubContext.Clients.All.SendAsync("ReceiveMessage", "Урок запланирован");
    }
}
