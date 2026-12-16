using Microsoft.AspNetCore.Mvc;
using SorteioMegaAPI.Service;

namespace SorteioMegaAPI.Controllers
{
    /// <summary>
    /// Rotas da Mega-Sena consumidas pela tela (front/megasena-react).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MegaSenaController : ControllerBase
    {
        /// <summary>
        /// Gera jogos da Mega-Sena que não contêm nenhum resultado já sorteado e não se repetem entre si.
        /// Exemplo: GET /api/MegaSena/sortear?quantidade=5&amp;dezenas=7&amp;modo=pares&amp;fixos=7&amp;fixos=13
        /// </summary>
        /// <param name="quantidade">Quantos jogos gerar, de 1 a <see cref="SortearNumerosService.QuantidadeMaxima"/>.</param>
        /// <param name="dezenas">
        /// Quantas dezenas em cada jogo, de <see cref="SortearNumerosService.DezenasMinimas"/>
        /// a <see cref="SortearNumerosService.DezenasMaximas"/>.
        /// </param>
        /// <param name="modo">Como montar os jogos (veja <see cref="ModoSorteio"/>).</param>
        /// <param name="fixos">
        /// Números da sorte: entram em todos os jogos e o modo completa o resto. De 1 a 60, no máximo
        /// uma dezena a menos que <paramref name="dezenas"/>. Repita o parâmetro para cada número.
        /// </param>
        /// <returns>
        /// 200 com <c>{ jogos, grupoDezenas }</c>; <c>grupoDezenas</c> traz as 20 dezenas usadas nos modos
        /// MaisSorteadas e Atrasadas e vem nulo nos outros.
        /// 400 se algum parâmetro for inválido.
        /// 500 se o histórico não puder ser baixado ou se não for possível montar jogos inéditos suficientes.
        /// </returns>
        [HttpGet("sortear")]
        public IActionResult Get(
            [FromQuery] int quantidade = 1,
            [FromQuery] int dezenas = SortearNumerosService.DezenasMinimas,
            [FromQuery] ModoSorteio modo = ModoSorteio.Aleatorio,
            [FromQuery] int[]? fixos = null)
        {
            if (quantidade < 1 || quantidade > SortearNumerosService.QuantidadeMaxima)
                return BadRequest($"A quantidade deve estar entre 1 e {SortearNumerosService.QuantidadeMaxima}.");

            if (dezenas < SortearNumerosService.DezenasMinimas || dezenas > SortearNumerosService.DezenasMaximas)
                return BadRequest($"As dezenas por jogo devem estar entre {SortearNumerosService.DezenasMinimas} e {SortearNumerosService.DezenasMaximas}.");

            int[] numerosDaSorte = [.. (fixos ?? []).Distinct().Order()];

            if (numerosDaSorte.Any(n => n < 1 || n > 60))
                return BadRequest("Os números da sorte devem estar entre 1 e 60.");

            if (numerosDaSorte.Length >= dezenas)
                return BadRequest($"Para jogos de {dezenas} dezenas, escolha no máximo {dezenas - 1} números da sorte.");

            try
            {
                // O histórico é baixado a cada chamada para sempre considerar o concurso mais recente.
                byte[] bytes = ExcelMegaSenaService.Baixar();

                var historico = ExcelMegaSenaService.CaptarInformacoes(bytes);

                int[]? grupoDezenas = modo switch
                {
                    ModoSorteio.MaisSorteadas => SortearNumerosService.DezenasMaisSorteadas(historico, SortearNumerosService.TamanhoGrupo),
                    ModoSorteio.Atrasadas => SortearNumerosService.DezenasMaisAtrasadas(historico, SortearNumerosService.TamanhoGrupo),
                    _ => null,
                };

                List<int[]> jogos = modo switch
                {
                    ModoSorteio.Pares => SortearNumerosService.SortearPorPares(historico, quantidade, dezenas, numerosDaSorte),
                    ModoSorteio.MenosPopulares => SortearNumerosService.Sortear(
                        historico, quantidade, dezenas, numerosDaSorte, aceitar: SortearNumerosService.FogeDosPadroesPopulares),
                    _ => SortearNumerosService.Sortear(historico, quantidade, dezenas, numerosDaSorte, grupoDezenas),
                };

                return Ok(new { jogos, grupoDezenas });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }
    }
}
