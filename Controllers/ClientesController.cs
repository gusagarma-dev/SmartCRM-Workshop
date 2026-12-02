using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCRM.Data;
using SmartCRM.Models;

namespace SmartCRM.Controllers;

public class ClientesController : Controller
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();

        return View(clientes);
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