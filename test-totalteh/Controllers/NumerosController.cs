using Microsoft.AspNetCore.Mvc;
using System.Text;
using test_totalteh.helpers;
using test_totalteh.Models;

namespace test_totalteh.Controllers
{
    [ApiController]
    [Route("numeros")]
    public class NumerosController : ControllerBase
    {
        [HttpPost("Obtennumeros")]
        public IActionResult Obtennumeros([FromBody] NumerosRequest request)
        {
            if (request?.Numeros == null || request.Numeros.Count == 0)
            {
                return BadRequest("Debe proporcionar una lista de números.");
            }

            var resultado = new StringBuilder();
            resultado.AppendLine("Resultado de números primos:\n");

            foreach (var numero in request.Numeros)
            {
                if (NumeroPrimoHelper.EsPrimo(numero))
                {
                    resultado.AppendLine($" {numero} es PRIMO.");
                }
                else
                {
                    resultado.AppendLine($" {numero} NO es primo.");
                }
            }

            return Ok(new { Mensaje = resultado.ToString() });
        }
    }
}
