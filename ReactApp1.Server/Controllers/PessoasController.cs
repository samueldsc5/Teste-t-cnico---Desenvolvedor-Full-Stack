using Microsoft.AspNetCore.Mvc;
using ReactApp1.Server.Model;

namespace ReactApp1.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetPessoas()
        {
            var pessoas = new List<object>
            {
                new { Id = 1, Nome = "João", Idade = 25 },
                new { Id = 2, Nome = "Maria", Idade = 30 }
            };
            return Ok(pessoas);
        }

    }
}
