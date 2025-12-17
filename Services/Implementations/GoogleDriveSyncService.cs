using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ChatBoti8aAPI.Services.Interfaces;
using ChatBoti8aAPI.Data.Entities;

namespace ChatBoti8aAPI.BackgroundServices
{
    public class GoogleDriveSyncService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GoogleDriveSyncService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromHours(12);

        public GoogleDriveSyncService(
            IServiceScopeFactory scopeFactory,
            ILogger<GoogleDriveSyncService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("GoogleDriveSyncService iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    IEnterpriseService enterpriseService = scope.ServiceProvider.GetRequiredService<IEnterpriseService>();
                    IGoogleDriveService googleDriveService = scope.ServiceProvider.GetRequiredService<IGoogleDriveService>();

                    List<Enterprise> enterprises = await enterpriseService.GetAllEnterprises();

                    foreach (Enterprise enterprise in enterprises)
                    {
                        try
                        {
                            bool isAuthenticated = await googleDriveService.IsAuthenticatedAsync(enterprise.Id);
                            if (!isAuthenticated)
                            {
                                continue;
                            }
                            _logger.LogInformation("Sincronizando archivos para empresa {EnterpriseId}", enterprise.Id);
                            await googleDriveService.SyncDriveFilesAsync(enterprise.Id);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error sincronizando Drive para empresa {EnterpriseId}", enterprise.Id);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error general en GoogleDriveSyncService");
                }

                _logger.LogInformation("Esperando {Interval} para la próxima ejecución...", _interval);
                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("GoogleDriveSyncService detenido.");
        }
    }
}
