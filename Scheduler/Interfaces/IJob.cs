namespace Scheduler.Interfaces;

public interface IJob
{
    Task ExecuteAsync(CancellationToken stoppingToken);
}