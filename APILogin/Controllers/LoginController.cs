using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APILogin.Models;

namespace APILogin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        DbLoginContext ctx = new DbLoginContext();

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(ctx.Logins.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Login login)
        {
            var b = ctx.Logins.FirstOrDefault(i => i.Usuario == login.Usuario);

            if (b != null)
            {
                return BadRequest("Houve tentativa de duplicata");
            }

            await ctx.Logins.AddAsync(login);
            await ctx.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("usuario/{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var b = ctx.Logins.FirstOrDefault(i => i.Id == id);

            if (b == null)
            {
                return BadRequest("usuario não encontrado");
            }

            return Ok(b);
        }
    }
}
