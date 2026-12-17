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
        /// Corpo do POST: os grupos de jogos e os números da sorte, que valem para todos os grupos.
        /// </summary>
        public record PedidoSorteio(List<PedidoGrupo>? Grupos, int[]? Fixos);

        /// <summary>
        /// Gera um único grupo de jogos da Mega-Sena que não contêm nenhum resultado já sorteado e não se repetem entre si.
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
        /// 200 com <c>{ jogos, dezenasDoModo }</c>; <c>dezenasDoModo</c> traz as 20 dezenas usadas nos modos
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
            return Gerar([new PedidoGrupo(quantidade, dezenas, modo)], fixos, grupos =>
                new { grupos[0].Jogos, grupos[0].DezenasDoModo });
        }

        /// <summary>
        /// Gera vários grupos de jogos de uma vez, cada um com sua quantidade, dezenas e modo, e devolve tudo
        /// num resultado só. Nenhum jogo contém um resultado já sorteado nem se repete, mesmo entre grupos.
        /// Exemplo de corpo:
        /// <c>{ "grupos": [{ "quantidade": 3, "dezenas": 6, "modo": "maisSorteadas" }, { "quantidade": 2, "dezenas": 8, "modo": "pares" }], "fixos": [7] }</c>
        /// </summary>
        /// <returns>
        /// 200 com <c>{ grupos }</c>: um item por grupo pedido, na mesma ordem, com <c>quantidade</c>, <c>dezenas</c>,
        /// <c>modo</c>, <c>jogos</c> e <c>dezenasDoModo</c>.
        /// 400 se algum valor for inválido ou se a soma dos grupos passar de <see cref="SortearNumerosService.QuantidadeMaxima"/> jogos.
        /// 500 se o histórico não puder ser baixado ou se não for possível montar jogos inéditos suficientes.
        /// </returns>
        [HttpPost("sortear")]
        public IActionResult Post([FromBody] PedidoSorteio pedido)
        {
            return Gerar(pedido.Grupos ?? [], pedido.Fixos, grupos => new { grupos });
        }

        // Valida o pedido, baixa o histórico, gera os grupos e monta a resposta com formatarResposta.
        private IActionResult Gerar(
            IReadOnlyList<PedidoGrupo> grupos, int[]? fixos, Func<List<ResultadoGrupo>, object> formatarResposta)
        {
            int[] numerosDaSorte = [.. (fixos ?? []).Distinct().Order()];

            string? erro = Validar(grupos, numerosDaSorte);
            if (erro is not null)
                return BadRequest(erro);

            try
            {
                // O histórico é baixado a cada chamada para sempre considerar o concurso mais recente.
                byte[] bytes = ExcelMegaSenaService.Baixar();

                var historico = ExcelMegaSenaService.CaptarInformacoes(bytes);

                List<ResultadoGrupo> resultados = SortearNumerosService.SortearGrupos(historico, grupos, numerosDaSorte);

                return Ok(formatarResposta(resultados));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }

        // Devolve a mensagem do primeiro problema encontrado, ou null se o pedido estiver certo.
        private static string? Validar(IReadOnlyList<PedidoGrupo> grupos, int[] fixos)
        {
            if (grupos.Count == 0)
                return "Informe pelo menos um grupo de jogos.";

            for (int i = 0; i < grupos.Count; i++)
            {
                // Com um grupo só (como no GET), a mensagem não precisa dizer qual é.
                string prefixo = grupos.Count > 1 ? $"Grupo {i + 1}: " : "";
                (int quantidade, int dezenas, ModoSorteio modo) = grupos[i];

                if (quantidade < 1 || quantidade > SortearNumerosService.QuantidadeMaxima)
                    return $"{prefixo}A quantidade deve estar entre 1 e {SortearNumerosService.QuantidadeMaxima}.";

                if (dezenas < SortearNumerosService.DezenasMinimas || dezenas > SortearNumerosService.DezenasMaximas)
                    return $"{prefixo}As dezenas por jogo devem estar entre {SortearNumerosService.DezenasMinimas} e {SortearNumerosService.DezenasMaximas}.";

                if (!Enum.IsDefined(modo))
                    return $"{prefixo}Modo inválido.";
            }

            int total = grupos.Sum(g => g.Quantidade);
            if (total > SortearNumerosService.QuantidadeMaxima)
                return $"Dá para gerar no máximo {SortearNumerosService.QuantidadeMaxima} jogos de uma vez; os grupos somam {total}.";

            if (fixos.Any(n => n < 1 || n > 60))
                return "Os números da sorte devem estar entre 1 e 60.";

            int menorDezenas = grupos.Min(g => g.Dezenas);
            if (fixos.Length >= menorDezenas)
                return $"Para jogos de {menorDezenas} dezenas, escolha no máximo {menorDezenas - 1} números da sorte.";

            return null;
        }
    }
}
