using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Data;
using TechStoreMVC.Models;

namespace TechStoreMVC.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly AppDbContext _context;
        public ProveedoresController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            int tam = 8;
            var q = _context.Proveedores.AsQueryable();
            if (!string.IsNullOrWhiteSpace(buscar))
                q = q.Where(p => p.Nombre.Contains(buscar) ||
                    (p.Email != null && p.Email.Contains(buscar)) ||
                    (p.Telefono != null && p.Telefono.Contains(buscar)));

            int total = await q.CountAsync();
            var lista = await q.OrderBy(p => p.Nombre)
                .Skip((pagina - 1) * tam).Take(tam).ToListAsync();

            ViewBag.Buscar = buscar; ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / tam);
            ViewBag.TotalRegistros = total;
            return View(lista);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Proveedores.FirstOrDefaultAsync(m => m.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Telefono,Email,Activo,FechaCreacion")] Proveedor proveedor)
        {
            if (ModelState.IsValid) { _context.Add(proveedor); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            return View(proveedor);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Proveedores.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono,Email,Activo,FechaCreacion")] Proveedor proveedor)
        {
            if (id != proveedor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(proveedor); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.Proveedores.Any(e => e.Id == proveedor.Id)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Proveedores.FirstOrDefaultAsync(m => m.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _context.Proveedores.FindAsync(id);
            if (p != null) _context.Proveedores.Remove(p);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
