using System.ComponentModel.DataAnnotations;
using System.Data;
using SmartCRM.Models;

namespace SmartCRM.Models;

public class Cliente
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100)]
    public string Nome {get;set;} = "";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150)]
    public string Email {get; set;} = "";

    [StringLength(20)]
    public string? Telefone {get;set;}

    [StringLength(100)]
    public string? Empresa {get; set;}

    [EnumDataType(typeof(StatusCliente))]
    public StatusCliente Status {get; set;}
    = StatusCliente.Novo;

    public DateTime CriadoEm {get;set;}
    = DateTime.UtcNow;

}