using Microsoft.Extensions.Options;
using Scheduler.JobsOptions;

namespace Scheduler;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly LessonPlannerJobOptions _settings;

    public Worker(ILogger<Worker> logger, IOptions<LessonPlannerJobOptions> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            await Task.Delay(_settings.Interval, stoppingToken);
        }
    }
}