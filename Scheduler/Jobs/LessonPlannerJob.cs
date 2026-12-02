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
using System.Diagnostics;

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

                await Db.Lessons.ExecuteDeleteAsync();
                await Db.Students.ExecuteDeleteAsync();
                await Db.FindWords.ExecuteDeleteAsync();
                await Db.SaveChangesAsync();

                var stopWatch = Stopwatch.StartNew();

                var testLessonsCount = await Db.Lessons.CountAsync();

                var lessons = await Db.Lessons.Where(l => l.EndAt> startAt && l.StartedAt < endAt).Select(l => new {l.Id, l.StartedAt, l.StudentId}).ToListAsync();

                var findWords = await Db.FindWords.Where(f => googleLessons.Items.Select(l => l.Summary).Contains(f.Id)).Select(f => new {f.StudentId, f.Student.CurrentPrice, f.Id}).AsNoTracking().ToListAsync();

                var newStudents = new List<Student>();

                var newFindWords = new List<FindWord>();

                var newLessons = new List<Lesson>();

                foreach ( var lesson in googleLessons.Items )
                {

                    string googleTimeZoneId = lesson.Start.timeZone;
                    TimeZoneInfo googleTimeZone = TimeZoneInfo.FindSystemTimeZoneById(googleTimeZoneId);

                    DateTime localStart = DateTime.SpecifyKind(lesson.Start.dateTime, DateTimeKind.Unspecified);
                    DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart, googleTimeZone);
                    DateTime localEnd = DateTime.SpecifyKind(lesson.End.dateTime, DateTimeKind.Unspecified);
                    DateTime utcEnd = TimeZoneInfo.ConvertTimeToUtc(localEnd, googleTimeZone);

                    

                    if (!lessons.Any(l => l.StartedAt == utcStart))
                    {
                        var findWord = findWords.FirstOrDefault(w => w.Id == lesson.Summary) ?? newFindWords.Select(f => new { f.StudentId, f.Student.CurrentPrice, f.Id }).FirstOrDefault(w => w.Id == lesson.Summary);

                        if (findWord == null)
                        {
                            var newStudent = new Student() { Name = lesson.Summary, IsTemporary = true, CurrentPrice = options.Value.HourCost};
                            newStudents.Add(newStudent);

                            var newFindWord = new FindWord() { Id = lesson.Summary, Student = newStudent};
                            newFindWords.Add(newFindWord);

                            var newLesson = new Lesson() {Status = Enums.ELessonStatus.Planned, StartedAt = utcStart, EndAt = utcEnd, Price = newStudent.CurrentPrice, HtmlLink = lesson.HtmlLink, Student = newStudent};
                            newLessons.Add(newLesson);

                        }
                        else
                        {
                            var newLesson = new Lesson() { StudentId = findWord.StudentId, Status = Enums.ELessonStatus.Planned, StartedAt = utcStart, EndAt = utcEnd, Price = findWord.CurrentPrice, HtmlLink = lesson.HtmlLink };
                            newLessons.Add(newLesson);  
                        }
                    }
                    else
                    {
                        var findWord = findWords.First(w => w.Id == lesson.Summary);

                        var sameLesson = lessons.First(l => l.StudentId == findWord.StudentId);

                        lessons.Remove(sameLesson);
                    }
                }

                await Db.Students.AddRangeAsync(newStudents);
                await Db.SaveChangesAsync();

                foreach (var word in newFindWords)
                {
                    word.StudentId = word.Student.Id;
                }

                foreach (var lesson in newLessons)
                {
                    lesson.StudentId = lesson.Student.Id;
                }

                await Db.FindWords.AddRangeAsync(newFindWords);
                await Db.Lessons.AddRangeAsync(newLessons);

                await Db.SaveChangesAsync();


                await Db.Lessons.Where(l => lessons.Select(e => e.Id).Contains(l.Id)).ExecuteDeleteAsync();

                testLessonsCount = await Db.Lessons.CountAsync();

                stopWatch.Stop();
                Console.WriteLine("Операция заняла: " + stopWatch.ElapsedMilliseconds);

            }
            else
            {
                logger.Log(LogLevel.Information, "Timeout");
            }

            
            return;
        }
    }
}
