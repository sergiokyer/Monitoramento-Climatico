using System;

namespace DashboardClima.Api.Models
{
    public class RegistroClimatico
    {
        public int Id { get; set; }
        public string Cidade { get; set; } = string.Empty;
        public double Temperatura { get; set; }
        public double TempMaxima { get; set; }
        public double TempMinima { get; set; }
        public DateTime DataRegistro { get; set; }
    }
}