namespace SorteioMegaAPI.Service;

using System.Text.Json;

// Mantido o nome da classe por compatibilidade, mas o histórico agora vem de uma API JSON:
// o endpoint de download do Excel da Caixa passou a responder 404.
public class ExcelMegaSenaService
{
    private const string UrlHistorico = "https://loteriascaixa-api.herokuapp.com/api/megasena";

    public static byte[] Baixar()
    {
        try
        {
            using HttpClient http = new() { Timeout = TimeSpan.FromSeconds(60) };
            return http.GetByteArrayAsync(UrlHistorico).Result;
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao baixar o histórico de sorteios: " + ex.Message);
        }
    }

    public static List<string> CaptarInformacoes(byte[] bytes)
    {
        List<string> historico = [];

        try
        {
            using JsonDocument doc = JsonDocument.Parse(bytes);

            foreach (JsonElement concurso in doc.RootElement.EnumerateArray())
            {
                if (!concurso.TryGetProperty("dezenas", out JsonElement dezenas))
                    continue;

                int[] nums = [.. dezenas.EnumerateArray()
                    .Select(d => int.TryParse(d.GetString(), out int n) ? n : -1)];

                if (nums.Length != 6 || nums.Any(n => n < 1 || n > 60))
                    continue;

                Array.Sort(nums);
                historico.Add(string.Join("-", nums.Select(n => n.ToString("00"))));
            }
        }
        catch (Exception)
        {
            throw new Exception("Erro ao processar o histórico de sorteios.");
        }

        if (historico.Count == 0)
            throw new Exception("Não foi possível obter o histórico de jogos.");

        return historico;
    }
}
