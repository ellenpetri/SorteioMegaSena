using Microsoft.AspNetCore.Mvc;
using SorteioMegaAPI.Service;

namespace SorteioMegaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MegaSenaController : ControllerBase
    {
        [HttpGet("sortear")]
        public IActionResult Get([FromQuery] int quantidade = 1, [FromQuery] bool maisSorteadas = false)
        {
            if (quantidade < 1 || quantidade > SortearNumerosService.QuantidadeMaxima)
                return BadRequest($"A quantidade deve estar entre 1 e {SortearNumerosService.QuantidadeMaxima}.");

            try
            {
                byte[] bytes = ExcelMegaSenaService.Baixar();

                var historico = ExcelMegaSenaService.CaptarInformacoes(bytes);

                int[]? dezenasMaisSorteadas = maisSorteadas
                    ? SortearNumerosService.DezenasMaisSorteadas(historico, SortearNumerosService.TamanhoGrupoMaisSorteadas)
                    : null;

                List<int[]> jogos = SortearNumerosService.Sortear(historico, quantidade, dezenasMaisSorteadas);

                return Ok(new { jogos, dezenasMaisSorteadas });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }
    }
}
