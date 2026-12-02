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

}