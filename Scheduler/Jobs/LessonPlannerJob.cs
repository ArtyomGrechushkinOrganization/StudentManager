using Database.Data;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scheduler.JobsOptions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Scheduler.Jobs
{
    public class LessonPlannerJob : IJob
    {
        private readonly ILogger<LessonPlannerJob> logger;
        private readonly IOptions<LessonPlannerJobOptions> options;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly DbContextOptions<DataContext> dbOptions;

        public LessonPlannerJob(ILogger<LessonPlannerJob> logger, IOptions<LessonPlannerJobOptions> options, IHttpClientFactory httpClientFactory, DbContextOptions<DataContext> dbOptions)
        {
            this.logger = logger;
            this.options = options;
            this.httpClientFactory = httpClientFactory;
            this.dbOptions = dbOptions;
        }

        

        public async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if(DateTime.Now >= options.Value.SchedulerStartTime && DateTime.Now <= options.Value.SchedulerEndTime)
            {
                string baseUrl = options.Value.CallendarUrl;

                // Создаем билдер
                var uriBuilder = new UriBuilder(baseUrl);
                var query = System.Web.HttpUtility.ParseQueryString(uriBuilder.Query);

                var startAt = DateTime.UtcNow.AddDays(-options.Value.DaysAgo);
                var endAt = DateTime.UtcNow.AddDays(1);

                // Добавляем параметры
                query["timeMin"] = startAt.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
                query["timeMax"] = endAt.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
                query["singleEvents"] = "true"; // Пробелы закодируются автоматически
                query["orderBy"] = "startTime";

                uriBuilder.Query = query.ToString();

                string finalUrl = uriBuilder.ToString();

                logger.Log(LogLevel.Information, "Check");
                using HttpClient client = httpClientFactory.CreateClient();
                //client.BaseAddress = new Uri(finalUrl);
                var googleLessons = await client.GetFromJsonAsync<ScheduleDayList>(finalUrl);
                if (googleLessons == null) return;
                await using var Db = new DataContext(dbOptions);

                /*await Db.Lessons.ExecuteDeleteAsync();
                await Db.Students.ExecuteDeleteAsync();
                await Db.FindWords.ExecuteDeleteAsync();
                await Db.SaveChangesAsync();*/

                var testLessonsCount = await Db.Lessons.CountAsync();

                var lessons = await Db.Lessons.AsNoTracking().Where(l => l.EndAt> startAt && l.StartedAt < endAt).ToListAsync();
                
                foreach ( var lesson in googleLessons.Items )
                {

                    string googleTimeZoneId = lesson.Start.timeZone;
                    TimeZoneInfo googleTimeZone = TimeZoneInfo.FindSystemTimeZoneById(googleTimeZoneId);

                    // 2. Берем "сырое" время и явно указываем, что оно относится к этому поясу
                    DateTime localStart = DateTime.SpecifyKind(lesson.Start.dateTime, DateTimeKind.Unspecified);

                    // 3. Конвертируем в UTC (это то, что нужно сохранить в PostgreSQL)
                    DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart, googleTimeZone);

                    // 2. Берем "сырое" время и явно указываем, что оно относится к этому поясу
                    DateTime localEnd = DateTime.SpecifyKind(lesson.End.dateTime, DateTimeKind.Unspecified);

                    // 3. Конвертируем в UTC (это то, что нужно сохранить в PostgreSQL)
                    DateTime utcEnd = TimeZoneInfo.ConvertTimeToUtc(localEnd, googleTimeZone);

                    var finedWord = await Db.FindWords.FirstOrDefaultAsync(f => f.Id == lesson.Summary);

                    if (!lessons.Any(l => l.StartedAt == utcStart))
                    {
                        if (finedWord == null)
                        {
                            var newStudent = new Student() { Name = lesson.Summary, IsTemporary = true, CurrentPrice = options.Value.HourCost};

                            await Db.AddAsync(newStudent);
                            await Db.SaveChangesAsync();

                            var newFindWord = new FindWord() { Id = lesson.Summary, StudentId = newStudent.Id, Student = newStudent};
                            var newLesson = new Lesson() {StudentId = newStudent.Id, Status = Enums.ELessonStatus.Planned, StartedAt = utcStart, EndAt = utcEnd, Price = newStudent.CurrentPrice, HtmlLink = lesson.HtmlLink};

                            await Db.AddAsync(newFindWord);

                            await Db.AddAsync(newLesson);

                            await Db.SaveChangesAsync();

                        }
                        else
                        {
                            var studentPrice = await Db.Students.Where(s => s.Id == finedWord.StudentId).Select(s => s.CurrentPrice).FirstAsync();
                            var newLesson = new Lesson() { StudentId = finedWord.StudentId, Status = Enums.ELessonStatus.Planned, StartedAt = utcStart, EndAt = utcEnd, Price = studentPrice, HtmlLink = lesson.HtmlLink };
                            await Db.AddAsync(newLesson);
                            await Db.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        var sameLesson = lessons.FirstOrDefault(l => l.StudentId == finedWord.StudentId);

                        lessons.Remove(sameLesson);
                    }
                }

                Db.Lessons.RemoveRange(lessons);

                testLessonsCount = await Db.Lessons.CountAsync();

            }
            else
            {
                logger.Log(LogLevel.Information, "Timeout");
            }
            return;
        }
    }
}
