using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Data;
using TechStoreMVC.Models;

namespace TechStoreMVC.Controllers
{
    public class VentasController : Controller
    {
        private readonly AppDbContext _context;
        public VentasController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            int tam = 8;
            var q = _context.Ventas.Include(v => v.Cliente).AsQueryable();
            if (!string.IsNullOrWhiteSpace(buscar))
                q = q.Where(v => v.Cliente != null && v.Cliente.Nombre.Contains(buscar));

            int total = await q.CountAsync();
            var lista = await q.OrderByDescending(v => v.FechaVenta)
                .Skip((pagina - 1) * tam).Take(tam).ToListAsync();

            ViewBag.Buscar = buscar; ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / tam);
            ViewBag.TotalRegistros = total;
            return View(lista);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Ventas.Include(x => x.Cliente).FirstOrDefaultAsync(m => m.Id == id);
            if (v == null) return NotFound();
            return View(v);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaVenta,Total,Activo,FechaCreacion,ClienteId")] Venta venta)
        {
            if (ModelState.IsValid) { _context.Add(venta); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", venta.ClienteId);
            return View(venta);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Ventas.FindAsync(id);
            if (v == null) return NotFound();
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", v.ClienteId);
            return View(v);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaVenta,Total,Activo,FechaCreacion,ClienteId")] Venta venta)
        {
            if (id != venta.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(venta); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.Ventas.Any(e => e.Id == venta.Id)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", venta.ClienteId);
            return View(venta);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Ventas.Include(x => x.Cliente).FirstOrDefaultAsync(m => m.Id == id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var v = await _context.Ventas.FindAsync(id);
            if (v != null) _context.Ventas.Remove(v);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
