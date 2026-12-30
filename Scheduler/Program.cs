using Database.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Scheduler.Extensions;
using Scheduler.Jobs;
using Scheduler.JobsOptions;
using System.Text.Json;
using Telegram.Bot;
using Telegram.Bot.Exceptions;

namespace Scheduler;

public class Program
{
    public static void Main(string[] args)
    {
        // Замените на токен от @BotFather
        const string BotToken = "9085141146:AAHeayJfOPWKD4P4Ey7wLHP4EY009z4ZVm4";
        const string ChatIdsFile = "chat_ids.json";
        
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddHostedService<JobScheduler>();
        builder.Services.AddHttpClient();
        builder.Services.AddSignalR();
        builder.Services.AddJob<DefaultTimerJob, DefaultTimerOptions>(builder.Configuration);
        builder.Services.AddJob<LessonPlannerJob, LessonPlannerJobOptions>(builder.Configuration);
        builder.Services.AddJob<DayResultJob, DayResultJobOptions>(builder.Configuration);
        builder.Services.AddJob<NotifierJob, NotifierJobOptions>(builder.Configuration);

        builder.Services.AddDbContext<DataContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

        var app = builder.Build();
        app.MapHub<LessonHub>("/LessonHub");
        app.Run();
        
    }
}