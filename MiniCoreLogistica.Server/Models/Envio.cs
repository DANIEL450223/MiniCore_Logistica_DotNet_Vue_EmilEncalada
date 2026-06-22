namespace MiniCoreLogistica.Server.Models;

public class Envio
{
    public int IdEnvio { get; set; }
    public int IdRepartidor { get; set; }
    public int IdZona { get; set; }
    public decimal PesoKg { get; set; }
    public DateTime FechaEnvio { get; set; }
}
