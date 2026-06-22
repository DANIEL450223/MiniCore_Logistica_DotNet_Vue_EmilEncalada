using MiniCoreLogistica.Server.Dtos;
using MiniCoreLogistica.Server.Models;

namespace MiniCoreLogistica.Server.Services;

public class LogisticaService
{
    private readonly List<Repartidor> _repartidores = new()
    {
        new Repartidor { IdRepartidor = 1, Nombre = "Andrés Molina", Email = "andres.molina@logistica.com" },
        new Repartidor { IdRepartidor = 2, Nombre = "Camila Torres", Email = "camila.torres@logistica.com" },
        new Repartidor { IdRepartidor = 3, Nombre = "Luis Zambrano", Email = "luis.zambrano@logistica.com" },
        new Repartidor { IdRepartidor = 4, Nombre = "Sofía Herrera", Email = "sofia.herrera@logistica.com" }
    };

    private readonly List<Zona> _zonas = new()
    {
        new Zona { IdZona = 1, NombreZona = "Norte", TarifaPorKg = 1.50m },
        new Zona { IdZona = 2, NombreZona = "Sur", TarifaPorKg = 2.00m },
        new Zona { IdZona = 3, NombreZona = "Centro", TarifaPorKg = 1.25m },
        new Zona { IdZona = 4, NombreZona = "Valle", TarifaPorKg = 1.80m }
    };

    private readonly List<Envio> _envios = new()
    {
        new Envio { IdEnvio = 1, IdRepartidor = 1, IdZona = 1, PesoKg = 8.5m, FechaEnvio = new DateTime(2025, 5, 2) },
        new Envio { IdEnvio = 2, IdRepartidor = 1, IdZona = 1, PesoKg = 6.0m, FechaEnvio = new DateTime(2025, 5, 6) },
        new Envio { IdEnvio = 3, IdRepartidor = 1, IdZona = 3, PesoKg = 4.5m, FechaEnvio = new DateTime(2025, 5, 11) },
        new Envio { IdEnvio = 4, IdRepartidor = 1, IdZona = 1, PesoKg = 7.0m, FechaEnvio = new DateTime(2025, 5, 21) },
        new Envio { IdEnvio = 5, IdRepartidor = 1, IdZona = 4, PesoKg = 6.0m, FechaEnvio = new DateTime(2025, 5, 28) },

        new Envio { IdEnvio = 6, IdRepartidor = 2, IdZona = 2, PesoKg = 5.0m, FechaEnvio = new DateTime(2025, 5, 5) },
        new Envio { IdEnvio = 7, IdRepartidor = 2, IdZona = 2, PesoKg = 6.0m, FechaEnvio = new DateTime(2025, 5, 14) },
        new Envio { IdEnvio = 8, IdRepartidor = 2, IdZona = 2, PesoKg = 7.0m, FechaEnvio = new DateTime(2025, 5, 23) },

        new Envio { IdEnvio = 9, IdRepartidor = 4, IdZona = 3, PesoKg = 9.0m, FechaEnvio = new DateTime(2025, 5, 9) },
        new Envio { IdEnvio = 10, IdRepartidor = 4, IdZona = 4, PesoKg = 3.5m, FechaEnvio = new DateTime(2025, 5, 30) },

        new Envio { IdEnvio = 11, IdRepartidor = 3, IdZona = 1, PesoKg = 12.0m, FechaEnvio = new DateTime(2025, 4, 15) },
        new Envio { IdEnvio = 12, IdRepartidor = 2, IdZona = 4, PesoKg = 10.0m, FechaEnvio = new DateTime(2025, 6, 4) }
    };

    public List<ResultadoRepartidorDto> CalcularCostos(DateTime fechaInicio, DateTime fechaFin)
    {
        var resultados = new List<ResultadoRepartidorDto>();

        foreach (var repartidor in _repartidores.OrderBy(r => r.Nombre))
        {
            var enviosDelPeriodo = _envios
                .Where(e =>
                    e.IdRepartidor == repartidor.IdRepartidor &&
                    e.FechaEnvio.Date >= fechaInicio.Date &&
                    e.FechaEnvio.Date <= fechaFin.Date)
                .ToList();

            decimal totalKg = 0;
            decimal costoTotal = 0;
            var zonasUsadas = new List<string>();
            var tarifasUsadas = new List<string>();

            foreach (var envio in enviosDelPeriodo)
            {
                var zona = _zonas.First(z => z.IdZona == envio.IdZona);
                decimal costoEnvio = envio.PesoKg * zona.TarifaPorKg;

                totalKg += envio.PesoKg;
                costoTotal += costoEnvio;

                if (!zonasUsadas.Contains(zona.NombreZona))
                    zonasUsadas.Add(zona.NombreZona);

                string tarifaTexto = $"{zona.NombreZona}: ${zona.TarifaPorKg:F2}";
                if (!tarifasUsadas.Contains(tarifaTexto))
                    tarifasUsadas.Add(tarifaTexto);
            }

            resultados.Add(new ResultadoRepartidorDto
            {
                Repartidor = repartidor.Nombre,
                CantidadEnvios = enviosDelPeriodo.Count,
                TotalKg = totalKg,
                Zonas = zonasUsadas.Any() ? string.Join(", ", zonasUsadas) : "—",
                TarifasAplicadas = tarifasUsadas.Any() ? string.Join(" | ", tarifasUsadas) : "No aplica",
                CostoTotal = costoTotal
            });
        }

        return resultados;
    }
}
