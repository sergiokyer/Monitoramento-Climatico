using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Xunit;
using DashboardClima.Api.Data;
using DashboardClima.Api.Models;

namespace DashboardClima.Tests
{
    public class ClimaApiTests
    {
        [Fact]
        public void Deve_Salvar_E_Recuperar_Registro_Climatico()
        {
           
            var options = new DbContextOptionsBuilder<ClimaContext>()
                .UseInMemoryDatabase(databaseName: "BancoTeste_" + Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ClimaContext(options);
            
            var novoRegistro = new RegistroClimatico
            {
                Cidade = "Curitiba",
                Temperatura = 25.5,
                TempMaxima = 28.0,
                TempMinima = 20.0,
                DataRegistro = DateTime.Now
            };

          
            dbContext.Registros.Add(novoRegistro);
            dbContext.SaveChanges();

          
            var registroSalvo = dbContext.Registros.FirstOrDefault(r => r.Cidade == "Curitiba");
            
            Assert.NotNull(registroSalvo);
            Assert.Equal(25.5, registroSalvo.Temperatura);
            Assert.Equal(28.0, registroSalvo.TempMaxima);
        }
    }
}