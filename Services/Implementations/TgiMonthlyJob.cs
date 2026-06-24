using ChatBoti8aAPI.Services.Interfaces;
using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.TgiDto;
using ChatBoti8aAPI.Data.Models.Property;

namespace ChatBoti8aAPI.BackgroundServices
{
    public class TgiMonthlyService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TgiMonthlyService> _logger;

        public TgiMonthlyService(
            IServiceScopeFactory scopeFactory,
            ILogger<TgiMonthlyService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TgiMonthlyService iniciado.");

            var argentinaTZ = TimeZoneInfo.FindSystemTimeZoneById("America/Argentina/Buenos_Aires");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    DateTime nowAR = TimeZoneInfo.ConvertTime(DateTime.UtcNow, argentinaTZ);

                    if (nowAR.Day == 3 && nowAR.Hour == 18)
                    {
                        await ProcessTgiAsync();

                        await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
                        continue;
                    }

                    await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error general en TgiMonthlyService");
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }

            _logger.LogInformation("TgiMonthlyService detenido.");
        }

        private async Task ProcessTgiAsync()
        {
            using var scope = _scopeFactory.CreateScope();

            var enterpriseService = scope.ServiceProvider.GetRequiredService<IEnterpriseService>();
            var propertyService = scope.ServiceProvider.GetRequiredService<IPropertyService>();
            var wspService = scope.ServiceProvider.GetRequiredService<IWhatsAppService>();
            var tgiApiService = scope.ServiceProvider.GetRequiredService<ITgiApiService>();

            List<Enterprise> enterprises = await enterpriseService.GetAllEnterprises();

            foreach (Enterprise enterprise in enterprises)
            {
                try
                {
                    List<PropertyPublicDto> properties = (await propertyService
                        .GetAllPropertiesByEnterpriseIdAsync(enterprise.Id)).ToList();
                    int processedCount = 0;

                    foreach (PropertyPublicDto prop in properties)
                    {
                        if (processedCount % 10 == 0)
                            await Task.Delay(TimeSpan.FromSeconds(10)); 
                        if (prop.WspUserId == null || prop.TgiAccountNumber == null || prop.TgiManagementCode == null)
                            continue;

                        TgiPdfResult pdfResult = await tgiApiService.DownloadTgiPdfAsync(prop.TgiAccountNumber, prop.TgiManagementCode);
                        processedCount++;

                        if (!pdfResult.Success)
                        {
                            if (pdfResult.ErrorCode == "INVALID_DATA")
                            {
                                await wspService.SendTextAsync(
                                    prop.WspUserPhoneNumber,
                                    $"Los datos de su TGI para la direccion {prop.Address} están cargados de manera incorrecta. " +
                                    "Por favor comuníquese con la inmobiliaria para poder seguir recibiendo la factura correctamente."
                                );
                                continue;
                            }

                            if (pdfResult.ErrorCode == "TIMEOUT")
                            {
                                await wspService.SendTextAsync(
                                    prop.WspUserPhoneNumber,
                                    "El sistema del TGI está tardando en responder. Intentaremos reenviar su factura más tarde."
                                );
                                continue;
                            }

                            await wspService.SendTextAsync(
                                prop.WspUserPhoneNumber,
                                "Hubo un problema para obtener su factura del TGI. Intentaremos nuevamente más tarde."
                            );

                            continue;
                        }
                        await wspService.SendPdfAsync(prop.WspUserPhoneNumber, pdfResult.PdfBytes);
                        await wspService.SendTextAsync(
                            prop.WspUserPhoneNumber,
                            "Te enviamos tu factura mensual del TGI. Por favor, abonala antes de la fecha de vencimiento. Si ya realizaste el pago, podés ignorar este mensaje.\n" +
                            "Para facturas vencidas o adeudadas ingresá al SIAT y consultalas personalmente:\n" +
                            "https://siat.rosario.gob.ar/siat/seg/Login.do?method=anonimo&url=/gde/AdministrarLiqDeuda.do%3Fmethod%3DinicializarContr&id=14\n" +
                            "Sus datos de gestión son:\n" + "Cuenta: "+ prop.TgiAccountNumber + "\nCod. gestión personal: " + prop.TgiManagementCode
                        );
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando TGI para la empresa {EnterpriseId}", enterprise.Id);
                }
            }
        }
    }
}
