namespace MiniCoreLogistica.Server.Models;

public class Zona
{
    public int IdZona { get; set; }
    public string NombreZona { get; set; } = string.Empty;
    public decimal TarifaPorKg { get; set; }
}
