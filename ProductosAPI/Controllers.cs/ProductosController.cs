using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosAPI.Models;

[ApiController]
[Route("Api/[Controller]")]

    public class ProductosController: ControllerBase
    {
     private readonly AppDbContext _context;
    public ProductosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
     public async Task<IEnumerable<Producto>> GetProductos()
    {
        return await _context.Productos.ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> CrearProducto(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return Ok(producto);
    }


    }

