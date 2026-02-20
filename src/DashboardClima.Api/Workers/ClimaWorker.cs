//  Serviço de background responsável por consultar a API da OpenWeather
 //a cada 15 minutos e guardar os dados climáticos na base de dados em memória.
     
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DashboardClima.Api.Data;
using DashboardClima.Api.Models;

namespace DashboardClima.Api.Workers
{
    public class ClimaWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ClimaWorker> _logger;
        private readonly string _cidade = "Curitiba,BR";
        
    
        private readonly string _apiKey = "3d610c736d3c818224b9b62c5a88458a"; 
        private readonly string _apiUrl;

        public ClimaWorker(IServiceProvider serviceProvider, ILogger<ClimaWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _apiUrl = $"https://api.openweathermap.org/data/2.5/weather?q={_cidade}&appid={_apiKey}&units=metric";
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Buscando dados do clima para {Cidade}...", _cidade);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ClimaContext>();
                    var httpClient = scope.ServiceProvider.GetRequiredService<HttpClient>();

                    try
                    {
                        var response = await httpClient.GetFromJsonAsync<OpenWeatherResponse>(_apiUrl, stoppingToken);

                        if (response != null)
                        {
                            var novoRegistro = new RegistroClimatico
                            {
                                Cidade = response.Name,
                                Temperatura = response.Main.Temp,
                                TempMaxima = response.Main.Temp_max,
                                TempMinima = response.Main.Temp_min,
                                DataRegistro = DateTime.Now
                            };

                            dbContext.Registros.Add(novoRegistro);
                            await dbContext.SaveChangesAsync(stoppingToken);
                            
                            _logger.LogInformation("Clima salvo! Temp atual: {Temp}°C", response.Main.Temp);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erro ao buscar dados na API.");
                    }
                }

                
                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }
    }

 
    public class OpenWeatherResponse
    {
        public string Name { get; set; } = string.Empty;
        public MainData Main { get; set; } = new MainData();
    }

    public class MainData
    {
        public double Temp { get; set; }
        public double Temp_min { get; set; }
        public double Temp_max { get; set; }
    }
}