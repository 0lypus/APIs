using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API_Usuario.Controllers;

[ApiController]
[Route("[controller]")]
public class UsuarioController : ControllerBase
{
    private static readonly List<Usuario> usuarios = new ()
    {
        new Usuario{id = 1, nombre = "Damian", apellido = "Palacios", edad = 19},
        new Usuario{id = 2, nombre = "Carlos", apellido = "Luque", edad = 19}
    };
    
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(ILogger<UsuarioController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public IActionResult Create([FromBody] Usuario nuevoUsuario)
    {
     usuarios.Add(nuevoUsuario);
     return Ok ("Usuario  creado Exitosamente");
     
        
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(usuarios);
    }
   
   [HttpGet ("{Id}")]
    public IActionResult GetByid(int Id)
    {
        foreach (var U in usuarios)
        {
            if (U.id == Id)
            { 
                return Ok(U);
            }
        }
        return NotFound("Usuario no encontrado");
    }

    [HttpPut ("{Id}")]
    public IActionResult Update (int Id, [FromBody] Usuario usuarioActualizado)
    {
        foreach (var U in usuarios)
        {
            if (U.id == Id)
            {
                U.nombre = usuarioActualizado.nombre;
                U.apellido = usuarioActualizado.apellido;
                U.edad = usuarioActualizado.edad;
                return Ok("Usuario actualizado exitosamente");
            }
        }
        return NotFound("Usuario no encontrado");
    }
    
    
    [HttpDelete ("{Id}")]
    public IActionResult Delete (int Id)
    {
        foreach (var U in usuarios)
        {
            if (U.id == Id)
            {
                usuarios.Remove(U);
                return Ok("Usuario borrado exitosamente");
            }
        }
        return NotFound("Usuario no encontrado");
    }
    

    

}
    
