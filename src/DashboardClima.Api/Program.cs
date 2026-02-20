// Endpoint responsável por devolver o histórico climático.
// Aceita filtros opcionais de data inicial e data final.
// Calcula automaticamente as estatísticas (média, máxima e mínima) do período.


using Microsoft.EntityFrameworkCore;
using DashboardClima.Api.Data;
using DashboardClima.Api.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClimaContext>(options =>
    options.UseInMemoryDatabase("ClimaDB"));

builder.Services.AddHttpClient();
builder.Services.AddHostedService<ClimaWorker>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();


app.UseDefaultFiles(); 
app.UseStaticFiles();

app.UseCors();

app.MapGet("/api/clima", async (ClimaContext db, DateTime? dataInicial, DateTime? dataFinal) =>
{
    var query = db.Registros.AsQueryable();

    if (dataInicial.HasValue)
        query = query.Where(r => r.DataRegistro >= dataInicial.Value);
    
    if (dataFinal.HasValue)
        query = query.Where(r => r.DataRegistro <= dataFinal.Value);

    var dados = await query.OrderBy(r => r.DataRegistro).ToListAsync();

    if (dados.Count == 0)
        return Results.Ok(new { Mensagem = "Ainda não há dados coletados. Aguarde o worker." });

    var estatisticas = new
    {
        Media = Math.Round(dados.Average(d => d.Temperatura), 2),
        Maxima = Math.Round(dados.Max(d => d.TempMaxima), 2),
        Minima = Math.Round(dados.Min(d => d.TempMinima), 2),
        Historico = dados
    };

    return Results.Ok(estatisticas);
});

app.Run();