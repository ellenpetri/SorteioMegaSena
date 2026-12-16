namespace SorteioMegaAPI.Service;

public class SortearNumerosService
{
    public const int QuantidadeMaxima = 50;
    public const int TamanhoGrupoMaisSorteadas = 20;

    /// <summary>
    /// Gera jogos de 6 dezenas que nunca foram sorteados e que não se repetem entre si.
    /// Quando <paramref name="dezenasPermitidas"/> é informado, sorteia apenas entre essas dezenas.
    /// </summary>
    public static List<int[]> Sortear(List<string> historico, int quantidade, int[]? dezenasPermitidas = null)
    {
        int[] universo = dezenasPermitidas ?? [.. Enumerable.Range(1, 60)];
        HashSet<string> jaUsados = [.. historico];
        List<int[]> jogos = [];

        while (jogos.Count < quantidade)
        {
            int[] embaralhado = [.. universo];
            Random.Shared.Shuffle(embaralhado);

            int[] jogo = [.. embaralhado.Take(6).Order()];
            string chave = string.Join("-", jogo.Select(n => n.ToString("00")));

            // Add devolve false se a chave já existe: jogo já sorteado ou repetido neste lote.
            if (jaUsados.Add(chave))
                jogos.Add(jogo);
        }

        return jogos;
    }

    /// <summary>
    /// Retorna as <paramref name="tamanho"/> dezenas que mais saíram no histórico, em ordem crescente.
    /// </summary>
    public static int[] DezenasMaisSorteadas(List<string> historico, int tamanho)
    {
        Dictionary<int, int> frequencia = historico
            .SelectMany(jogo => jogo.Split('-'))
            .Select(int.Parse)
            .CountBy(n => n)
            .ToDictionary();

        return [.. Enumerable.Range(1, 60)
            .OrderByDescending(n => frequencia.GetValueOrDefault(n))
            .ThenBy(n => n)
            .Take(tamanho)
            .Order()];
    }
}
