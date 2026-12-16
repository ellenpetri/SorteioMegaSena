namespace SorteioMegaAPI.Service;

public enum ModoSorteio
{
    Aleatorio,
    MaisSorteadas,
    Pares,
}

public class SortearNumerosService
{
    public const int QuantidadeMaxima = 50;
    public const int TamanhoGrupoMaisSorteadas = 20;
    private const int CandidatosPorPasso = 3;

    /// <summary>
    /// Gera jogos sorteando 6 dezenas ao acaso. Quando <paramref name="dezenasPermitidas"/>
    /// é informado, sorteia apenas entre essas dezenas.
    /// </summary>
    public static List<int[]> Sortear(List<string> historico, int quantidade, int[]? dezenasPermitidas = null)
    {
        int[] universo = dezenasPermitidas ?? [.. Enumerable.Range(1, 60)];

        return GerarJogosIneditos(historico, quantidade, () =>
        {
            int[] embaralhado = [.. universo];
            Random.Shared.Shuffle(embaralhado);
            return [.. embaralhado.Take(6)];
        });
    }

    /// <summary>
    /// Gera jogos começando por uma das dezenas mais sorteadas e acrescentando, uma a uma,
    /// uma das <see cref="CandidatosPorPasso"/> dezenas que mais saíram junto com as já escolhidas.
    /// </summary>
    public static List<int[]> SortearPorPares(List<string> historico, int quantidade)
    {
        int[,] vezesJuntas = ContarPares(historico);
        int[] dezenasIniciais = DezenasMaisSorteadas(historico, TamanhoGrupoMaisSorteadas);

        return GerarJogosIneditos(historico, quantidade, () =>
        {
            List<int> jogo = [dezenasIniciais[Random.Shared.Next(dezenasIniciais.Length)]];

            while (jogo.Count < 6)
            {
                int[] candidatos = [.. Enumerable.Range(1, 60).Except(jogo)];
                // Embaralha antes de ordenar para que empates sejam resolvidos ao acaso.
                Random.Shared.Shuffle(candidatos);

                int[] melhores = [.. candidatos
                    .OrderByDescending(c => jogo.Sum(d => vezesJuntas[d, c]))
                    .Take(CandidatosPorPasso)];

                jogo.Add(melhores[Random.Shared.Next(melhores.Length)]);
            }

            return [.. jogo];
        });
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

    // vezesJuntas[a, b] = quantos sorteios tiveram as dezenas a e b ao mesmo tempo.
    private static int[,] ContarPares(List<string> historico)
    {
        int[,] vezesJuntas = new int[61, 61];

        foreach (string sorteio in historico)
        {
            int[] dezenas = [.. sorteio.Split('-').Select(int.Parse)];

            foreach (int a in dezenas)
                foreach (int b in dezenas)
                    if (a != b)
                        vezesJuntas[a, b]++;
        }

        return vezesJuntas;
    }

    // Chama gerarJogo até completar a quantidade, descartando jogos já sorteados e repetidos no lote.
    private static List<int[]> GerarJogosIneditos(List<string> historico, int quantidade, Func<int[]> gerarJogo)
    {
        HashSet<string> jaUsados = [.. historico];
        List<int[]> jogos = [];
        int tentativasRestantes = quantidade * 1000;

        while (jogos.Count < quantidade)
        {
            if (tentativasRestantes-- == 0)
                throw new Exception("Não foi possível gerar jogos inéditos suficientes.");

            int[] jogo = [.. gerarJogo().Order()];
            string chave = string.Join("-", jogo.Select(n => n.ToString("00")));

            if (jaUsados.Add(chave))
                jogos.Add(jogo);
        }

        return jogos;
    }
}
