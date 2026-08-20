using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API_Producto.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductoController : ControllerBase
{
    private static readonly List<Producto> productos = new ()
    {
        new Producto{id = 1, nombre = "notebook", precio = 1900, stock = 3, categoria = "electronicos"},
        new Producto{id = 2, nombre = "PC", precio = 2000, stock = 5, categoria = "electronicos"}
    };
    
    private readonly ILogger<ProductoController> _logger;

    public ProductoController(ILogger<ProductoController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public IActionResult Create([FromBody] Producto nuevoProducto)
    {
     productos.Add(nuevoProducto);
     return Ok ("Producto  creado Exitosamente");
     
        
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(productos);
    }
   
   [HttpGet ("{Id}")]
    public IActionResult GetByid(int Id)
    {
        foreach (var P in productos)
        {
            if (P.id == Id)
            { 
                return Ok(P);
            }
        }
        return NotFound("Producto no encontrado");
    }

    [HttpPut ("{Id}")]
    public IActionResult Update (int Id, [FromBody] Producto ProductoActualizado)
    {
        foreach (var P in productos)
        {
            if (P.id == Id)
            {
                P.nombre = ProductoActualizado.nombre;
                P.precio = ProductoActualizado.precio;
                P.stock = ProductoActualizado.stock;
                P.categoria = ProductoActualizado.categoria;
                return Ok("Producto actualizado exitosamente");
            }
        }
        return NotFound("Producto no encontrado");
    }
    
    
    [HttpDelete ("{Id}")]
    public IActionResult Delete (int Id)
    {
        foreach (var P in productos)
        {
            if (P.id == Id)
            {
                productos.Remove(P);
                return Ok("Producto borrado exitosamente");
            }
        }
        return NotFound("Producto no encontrado");
    }
    

    

}
    
