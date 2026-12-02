using SmartCRM.Models;

namespace SmartCRM.ViewModels;

public class ClientesIndexViewModel
{
    public List<Cliente> Clientes { get; set; } = new();
    public string? Busca { get; set; }
    public StatusCliente? Status { get; set; }
    public int Total { get; set; }
    public int Negociacoes { get; set; }
    public int Convertidos { get; set; }
    public int Perdidos { get; set; }

    public double? TaxaConversao =>
        Convertidos + Perdidos == 0
            ? null
            : 100.0 * Convertidos / (Convertidos + Perdidos);
}
