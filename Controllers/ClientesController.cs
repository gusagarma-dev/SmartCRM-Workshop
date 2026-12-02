using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCRM.Data;
using SmartCRM.Models;
using SmartCRM.ViewModels;

namespace SmartCRM.Controllers;

public class ClientesController : Controller
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, StatusCliente? status)
    {
        var query = _context.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(c =>
                c.Nome.Contains(busca) ||
                c.Email.Contains(busca) ||
                (c.Empresa != null && c.Empresa.Contains(busca)));
        }

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        var clientes = await query.OrderBy(c => c.Nome).ToListAsync();

        var resumo = await _context.Clientes
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync();

        return View(new ClientesIndexViewModel
        {
            Clientes = clientes,
            Busca = busca,
            Status = status,
            Total = resumo.Sum(r => r.Total),
            Negociacoes = resumo.FirstOrDefault(r =>
                r.Status == StatusCliente.Negociacao)?.Total ?? 0,
            Convertidos = resumo.FirstOrDefault(r =>
                r.Status == StatusCliente.Convertido)?.Total ?? 0,
            Perdidos = resumo.FirstOrDefault(r =>
                r.Status == StatusCliente.Perdido)?.Total ?? 0
        });
    }
    [HttpGet]
public IActionResult Create()
{
    return View("Formulario", new Cliente());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    [Bind("Nome,Email,Telefone,Empresa,Status")]
    Cliente cliente)
{
    if (!ModelState.IsValid)
    {
        return View("Formulario", cliente);
    }

    cliente.CriadoEm = DateTime.UtcNow;

    _context.Clientes.Add(cliente);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
[HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var cliente = await _context.Clientes.FindAsync(id);

    if (cliente == null)
    {
        return NotFound();
    }

    return View("Formulario", cliente);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    int id,
    [Bind("Nome,Email,Telefone,Empresa,Status")]
    Cliente dados)
{
    var cliente = await _context.Clientes.FindAsync(id);

    if (cliente == null)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        dados.Id = id;
        return View("Formulario", dados);
    }

    cliente.Nome = dados.Nome;
    cliente.Email = dados.Email;
    cliente.Telefone = dados.Telefone;
    cliente.Empresa = dados.Empresa;
    cliente.Status = dados.Status;

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    var cliente = await _context.Clientes.FindAsync(id);

    if (cliente == null)
    {
        return NotFound();
    }

    _context.Clientes.Remove(cliente);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

}