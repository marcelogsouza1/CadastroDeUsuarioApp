using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UsuariosApp.CONSOLE.Services;
using UsuariosApp.DOMAIN.Dtos;
using UsuariosApp.DOMAIN.Entities;
using UsuariosApp.DOMAIN.Interfaces.Services;

namespace UsuariosApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase

    {


        private readonly IUsuarioService _usuarioService;




        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }



        [HttpGet("bucar")]
        public IActionResult BuscarUsuarios()
        {

            return Ok(200);

        }

        [HttpPost("criar")]
        public IActionResult CriarUsuario([FromBody] CriarUsuarioRequest request)
        {
            var response = _usuarioService.CriarUsuario(request);

            return StatusCode(201, response);
        }




    }
}
