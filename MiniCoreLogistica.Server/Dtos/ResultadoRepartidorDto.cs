namespace MiniCoreLogistica.Server.Dtos;

public class ResultadoRepartidorDto
{
    public string Repartidor { get; set; } = string.Empty;
    public int CantidadEnvios { get; set; }
    public decimal TotalKg { get; set; }
    public string Zonas { get; set; } = string.Empty;
    public string TarifasAplicadas { get; set; } = string.Empty;
    public decimal CostoTotal { get; set; }
}
