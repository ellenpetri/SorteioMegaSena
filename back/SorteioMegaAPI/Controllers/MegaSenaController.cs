using Microsoft.AspNetCore.Mvc;
using SorteioMegaAPI.Service;

namespace SorteioMegaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MegaSenaController : ControllerBase
    {
        [HttpGet("sortear")]
        public IActionResult Get(
            [FromQuery] int quantidade = 1,
            [FromQuery] int dezenas = SortearNumerosService.DezenasMinimas,
            [FromQuery] ModoSorteio modo = ModoSorteio.Aleatorio)
        {
            if (quantidade < 1 || quantidade > SortearNumerosService.QuantidadeMaxima)
                return BadRequest($"A quantidade deve estar entre 1 e {SortearNumerosService.QuantidadeMaxima}.");

            if (dezenas < SortearNumerosService.DezenasMinimas || dezenas > SortearNumerosService.DezenasMaximas)
                return BadRequest($"As dezenas por jogo devem estar entre {SortearNumerosService.DezenasMinimas} e {SortearNumerosService.DezenasMaximas}.");

            try
            {
                byte[] bytes = ExcelMegaSenaService.Baixar();

                var historico = ExcelMegaSenaService.CaptarInformacoes(bytes);

                int[]? dezenasMaisSorteadas = modo == ModoSorteio.MaisSorteadas
                    ? SortearNumerosService.DezenasMaisSorteadas(historico, SortearNumerosService.TamanhoGrupoMaisSorteadas)
                    : null;

                List<int[]> jogos = modo == ModoSorteio.Pares
                    ? SortearNumerosService.SortearPorPares(historico, quantidade, dezenas)
                    : SortearNumerosService.Sortear(historico, quantidade, dezenas, dezenasMaisSorteadas);

                return Ok(new { jogos, dezenasMaisSorteadas });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }
    }
}
