using ChatBoti8aAPI.Services.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class NotificationMonthlyService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationMonthlyService> _logger;

        private static readonly TimeSpan RunAt = new TimeSpan(10, 0, 0); // 10:00 AM

        public NotificationMonthlyService(IServiceScopeFactory scopeFactory, ILogger<NotificationMonthlyService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("NotificationMonthlyService iniciado.");

            var argentinaTZ = TimeZoneInfo.FindSystemTimeZoneById("America/Argentina/Buenos_Aires");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    DateTime nowAR = TimeZoneInfo.ConvertTime(DateTime.UtcNow, argentinaTZ);
                    DateTime nextRunAr = nowAR.Date.Add(RunAt);
                    if (nowAR >= nextRunAr)
                        nextRunAr = nextRunAr.AddDays(1);

                    TimeSpan delay = nextRunAr - nowAR;

                    _logger.LogInformation("Próxima ejecución programada para {NextRun}", nextRunAr);

                    await Task.Delay(delay, stoppingToken);
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<INotificationService>();

                    await service.ProcessPendingNotificationsAsync(DateTime.UtcNow);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error general en NotificationMonthlyService");
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
            _logger.LogInformation("NotificationMonthlyService detenido.");
        }
    }
}
