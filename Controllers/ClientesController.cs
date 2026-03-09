using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using WEB_MVC_EmailAutomation.Data;
using WEB_MVC_EmailAutomation.Models;
using WEB_MVC_EmailAutomation.ViewModels;

namespace WEB_MVC_EmailAutomation.Controllers;

public class ClientesController : Controller
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Clientes/
    public async Task<IActionResult> Index()
    {
        var clientes = await _db.Clientes.ToListAsync();
        return View(clientes);
    }

    // GET: /Clientes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Clientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteCadastroViewModel model)
    {
        if (ModelState.IsValid)
        {
            var novoCliente = new Cliente
            {
                Nome = model.Nome,
                Email = model.Email,
                DataAniversario = model.DataAniversario,
                AnoUltimoCupom = 0
            };
                        
            _db.Clientes.Add(novoCliente);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        return View(model);
    }

    //GET: 
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound("Id não recebido pelo sistema");
        }
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null) return NotFound("Usuário não encontrado no banco de dados");

        return View(cliente);
    }

    //POST:
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if(id != cliente.Id) return NotFound();
        
        if (ModelState.IsValid)
        {
            _db.Clientes.Update(cliente);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(cliente);
    }

    //GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound("Id não recebido pelo sistema");
        }
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null) return NotFound("Usuário não encontrado no banco de dados");

        return View(cliente);
    }

    //POST:
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null) return NotFound("Usuário não encontrado no banco de dados");
        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

}