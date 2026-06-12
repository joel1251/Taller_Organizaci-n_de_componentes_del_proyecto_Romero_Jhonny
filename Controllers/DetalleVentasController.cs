using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Data;
using TechStoreMVC.Models;

namespace TechStoreMVC.Controllers
{
    public class DetalleVentasController : Controller
    {
        private readonly AppDbContext _context;
        public DetalleVentasController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            int tam = 8;
            var q = _context.DetalleVentas
                .Include(d => d.Venta).ThenInclude(v => v!.Cliente)
                .Include(d => d.Producto)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
                q = q.Where(d => d.Producto != null && d.Producto.Nombre.Contains(buscar));

            int total = await q.CountAsync();
            var lista = await q.OrderByDescending(d => d.Id)
                .Skip((pagina - 1) * tam).Take(tam).ToListAsync();

            ViewBag.Buscar = buscar; ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / tam);
            ViewBag.TotalRegistros = total;
            return View(lista);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DetalleVentas
                .Include(x => x.Venta).Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (d == null) return NotFound();
            return View(d);
        }

        public IActionResult Create()
        {
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Id");
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Cantidad,PrecioUnitario,Subtotal,VentaId,ProductoId")] DetalleVenta detalle)
        {
            if (ModelState.IsValid) { _context.Add(detalle); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Id", detalle.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", detalle.ProductoId);
            return View(detalle);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DetalleVentas.FindAsync(id);
            if (d == null) return NotFound();
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Id", d.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", d.ProductoId);
            return View(d);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Cantidad,PrecioUnitario,Subtotal,VentaId,ProductoId")] DetalleVenta detalle)
        {
            if (id != detalle.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(detalle); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.DetalleVentas.Any(e => e.Id == detalle.Id)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Id", detalle.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", detalle.ProductoId);
            return View(detalle);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DetalleVentas
                .Include(x => x.Venta).Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var d = await _context.DetalleVentas.FindAsync(id);
            if (d != null) _context.DetalleVentas.Remove(d);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
