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

    /// <summary>
    /// Lê o histórico e devolve um item por concurso, no formato "04-05-30-33-41-52",
    /// do concurso mais antigo para o mais recente (o modo Atrasadas depende dessa ordem).
    /// </summary>
    public static List<string> CaptarInformacoes(byte[] bytes)
    {
        List<(int Numero, string Dezenas)> concursos = [];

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

                int numero = concurso.TryGetProperty("concurso", out JsonElement c) && c.TryGetInt32(out int valor) ? valor : 0;

                Array.Sort(nums);
                concursos.Add((numero, string.Join("-", nums.Select(n => n.ToString("00")))));
            }
        }
        catch (Exception)
        {
            throw new Exception("Erro ao processar o histórico de sorteios.");
        }

        if (concursos.Count == 0)
            throw new Exception("Não foi possível obter o histórico de jogos.");

        return [.. concursos.OrderBy(c => c.Numero).Select(c => c.Dezenas)];
    }
}
