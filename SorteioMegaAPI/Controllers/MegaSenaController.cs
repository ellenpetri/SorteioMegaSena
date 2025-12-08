using Microsoft.AspNetCore.Mvc;
using SorteioMegaAPI.Service;

namespace SorteioMegaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet(Name = "Sortear")]
        public IActionResult Get()
        {
            try
            {
                byte[] bytes = ExcelMegaSenaService.Baixar();

                var historico = ExcelMegaSenaService.CaptarInformacoes(bytes);

                int[] jogo = SortearNumerosService.Sortear(historico);

                return Ok(jogo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }
    }
}
