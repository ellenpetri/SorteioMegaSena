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
    public const int DezenasMinimas = 6;
    public const int DezenasMaximas = 20;
    public const int TamanhoGrupoMaisSorteadas = 20;
    private const int CandidatosPorPasso = 3;

    /// <summary>
    /// Gera jogos sorteando <paramref name="dezenas"/> dezenas ao acaso. Quando
    /// <paramref name="dezenasPermitidas"/> é informado, sorteia apenas entre essas dezenas.
    /// </summary>
    public static List<int[]> Sortear(List<string> historico, int quantidade, int dezenas, int[]? dezenasPermitidas = null)
    {
        int[] universo = dezenasPermitidas ?? [.. Enumerable.Range(1, 60)];

        return GerarJogosIneditos(historico, quantidade, () =>
        {
            int[] embaralhado = [.. universo];
            Random.Shared.Shuffle(embaralhado);
            return [.. embaralhado.Take(dezenas)];
        });
    }

    /// <summary>
    /// Gera jogos começando por uma das dezenas mais sorteadas e acrescentando, uma a uma,
    /// uma das <see cref="CandidatosPorPasso"/> dezenas que mais saíram junto com as já escolhidas.
    /// </summary>
    public static List<int[]> SortearPorPares(List<string> historico, int quantidade, int dezenas)
    {
        int[,] vezesJuntas = ContarPares(historico);
        int[] dezenasIniciais = DezenasMaisSorteadas(historico, TamanhoGrupoMaisSorteadas);

        return GerarJogosIneditos(historico, quantidade, () =>
        {
            List<int> jogo = [];
            // pontos[c] = quantas vezes a dezena c saiu junto com as dezenas já escolhidas.
            int[] pontos = new int[61];

            void Adicionar(int dezena)
            {
                jogo.Add(dezena);
                for (int c = 1; c <= 60; c++)
                    pontos[c] += vezesJuntas[dezena, c];
            }

            Adicionar(dezenasIniciais[Random.Shared.Next(dezenasIniciais.Length)]);

            while (jogo.Count < dezenas)
            {
                int[] candidatos = [.. Enumerable.Range(1, 60).Except(jogo)];
                // Embaralha antes de ordenar para que empates sejam resolvidos ao acaso.
                Random.Shared.Shuffle(candidatos);

                int[] melhores = [.. candidatos.OrderByDescending(c => pontos[c]).Take(CandidatosPorPasso)];

                Adicionar(melhores[Random.Shared.Next(melhores.Length)]);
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

    // Chama gerarJogo até completar a quantidade. Descarta jogos repetidos no lote e jogos que contêm
    // um resultado já sorteado: com 6 dezenas é o próprio resultado; com mais, alguma das combinações de 6 do jogo.
    private static List<int[]> GerarJogosIneditos(List<string> historico, int quantidade, Func<int[]> gerarJogo)
    {
        ulong[] sorteados = [.. historico.Select(s => Mascara(s.Split('-').Select(int.Parse)))];
        HashSet<ulong> gerados = [];
        List<int[]> jogos = [];
        int tentativasRestantes = quantidade * 1000;

        while (jogos.Count < quantidade)
        {
            if (tentativasRestantes-- == 0)
                throw new Exception($"Não foi possível montar {quantidade} jogo(s) inédito(s) com essas opções. " +
                    "Tente menos jogos, menos dezenas por jogo ou outro modo.");

            int[] jogo = [.. gerarJogo().Order()];
            ulong mascara = Mascara(jogo);

            bool contemSorteado = sorteados.Any(s => (s & ~mascara) == 0);

            if (!contemSorteado && gerados.Add(mascara))
                jogos.Add(jogo);
        }

        return jogos;
    }

    // Guarda um conjunto de dezenas nos bits de um número: a dezena n liga o bit n.
    // Assim, "o sorteio s está contido no jogo j" vira (s & ~j) == 0.
    private static ulong Mascara(IEnumerable<int> dezenas) =>
        dezenas.Aggregate(0UL, (mascara, d) => mascara | (1UL << d));
}
