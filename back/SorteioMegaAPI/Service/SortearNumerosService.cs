namespace SorteioMegaAPI.Service;

/// <summary>
/// Formas de montar os jogos. Na query string chegam como texto:
/// aleatorio, maisSorteadas, atrasadas, pares ou menosPopulares.
/// </summary>
public enum ModoSorteio
{
    /// <summary>Dezenas sorteadas ao acaso entre todas de 01 a 60.</summary>
    Aleatorio,

    /// <summary>Dezenas sorteadas só entre as 20 que mais saíram no histórico.</summary>
    MaisSorteadas,

    /// <summary>Dezenas sorteadas só entre as 20 que estão há mais concursos sem sair.</summary>
    Atrasadas,

    /// <summary>Dezenas escolhidas pelas que mais saíram juntas no mesmo sorteio.</summary>
    Pares,

    /// <summary>Dezenas ao acaso, aceitando só jogos que fogem dos padrões que muita gente joga.</summary>
    MenosPopulares,
}

/// <summary>Um grupo de jogos pedido: quantos jogos, com quantas dezenas e em qual modo.</summary>
public record PedidoGrupo(int Quantidade, int Dezenas, ModoSorteio Modo);

/// <summary>
/// Os jogos gerados para um grupo. <paramref name="DezenasDoModo"/> traz as 20 dezenas usadas
/// nos modos MaisSorteadas e Atrasadas e é nulo nos outros.
/// </summary>
public record ResultadoGrupo(int Quantidade, int Dezenas, ModoSorteio Modo, List<int[]> Jogos, int[]? DezenasDoModo);

public class SortearNumerosService
{
    /// <summary>Máximo de jogos por geração, somando todos os grupos.</summary>
    public const int QuantidadeMaxima = 50;
    public const int DezenasMinimas = 6;
    public const int DezenasMaximas = 20;

    /// <summary>Tamanho do grupo de dezenas usado pelos modos MaisSorteadas e Atrasadas.</summary>
    public const int TamanhoGrupo = 20;

    private const int CandidatosPorPasso = 3;

    /// <summary>
    /// Gera os jogos de cada grupo, na ordem pedida, com os <paramref name="fixos"/> (números da sorte) em todos.
    /// Nenhum jogo se repete, nem dentro de um grupo nem entre grupos diferentes.
    /// </summary>
    public static List<ResultadoGrupo> SortearGrupos(List<string> historico, IReadOnlyList<PedidoGrupo> grupos, int[] fixos)
    {
        HashSet<ulong> gerados = [];
        List<ResultadoGrupo> resultados = [];

        for (int i = 0; i < grupos.Count; i++)
        {
            (int quantidade, int dezenas, ModoSorteio modo) = grupos[i];

            int[]? dezenasDoModo = modo switch
            {
                ModoSorteio.MaisSorteadas => DezenasMaisSorteadas(historico, TamanhoGrupo),
                ModoSorteio.Atrasadas => DezenasMaisAtrasadas(historico, TamanhoGrupo),
                _ => null,
            };

            try
            {
                List<int[]> jogos = modo switch
                {
                    ModoSorteio.Pares => SortearPorPares(historico, quantidade, dezenas, fixos, gerados),
                    ModoSorteio.MenosPopulares => Sortear(historico, quantidade, dezenas, fixos, gerados, aceitar: FogeDosPadroesPopulares),
                    _ => Sortear(historico, quantidade, dezenas, fixos, gerados, dezenasDoModo),
                };

                resultados.Add(new ResultadoGrupo(quantidade, dezenas, modo, jogos, dezenasDoModo));
            }
            catch (Exception ex) when (grupos.Count > 1)
            {
                // Com vários grupos, diz qual deles não pôde ser montado.
                throw new Exception($"Grupo {i + 1}: {ex.Message}");
            }
        }

        return resultados;
    }

    // Gera jogos com os fixos (números da sorte) e completa o resto ao acaso.
    // dezenasPermitidas: quando informado, completa os jogos só com essas dezenas (modos MaisSorteadas e Atrasadas).
    // aceitar: filtro opcional; jogos recusados por ele são descartados (modo MenosPopulares).
    private static List<int[]> Sortear(
        List<string> historico, int quantidade, int dezenas, int[] fixos, HashSet<ulong> gerados,
        int[]? dezenasPermitidas = null, Func<int[], bool>? aceitar = null)
    {
        int[] universo = [.. (dezenasPermitidas ?? Enumerable.Range(1, 60)).Except(fixos)];
        int faltam = dezenas - fixos.Length;

        return GerarJogosIneditos(historico, quantidade, gerados, () =>
        {
            int[] embaralhado = [.. universo];
            Random.Shared.Shuffle(embaralhado);
            return [.. fixos, .. embaralhado.Take(faltam)];
        }, aceitar);
    }

    // Gera jogos começando pelos fixos (ou, sem eles, por uma das dezenas mais sorteadas) e acrescentando,
    // uma a uma, uma das CandidatosPorPasso dezenas que mais saíram junto com as já escolhidas.
    private static List<int[]> SortearPorPares(
        List<string> historico, int quantidade, int dezenas, int[] fixos, HashSet<ulong> gerados)
    {
        int[,] vezesJuntas = ContarPares(historico);
        int[] dezenasIniciais = DezenasMaisSorteadas(historico, TamanhoGrupo);

        return GerarJogosIneditos(historico, quantidade, gerados, () =>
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

            if (fixos.Length == 0)
                Adicionar(dezenasIniciais[Random.Shared.Next(dezenasIniciais.Length)]);

            foreach (int fixo in fixos)
                Adicionar(fixo);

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
            .SelectMany(Dezenas)
            .CountBy(n => n)
            .ToDictionary();

        return [.. Enumerable.Range(1, 60)
            .OrderByDescending(n => frequencia.GetValueOrDefault(n))
            .ThenBy(n => n)
            .Take(tamanho)
            .Order()];
    }

    /// <summary>
    /// Retorna as <paramref name="tamanho"/> dezenas que estão há mais concursos sem sair, em ordem crescente.
    /// O histórico precisa estar do concurso mais antigo para o mais recente.
    /// </summary>
    public static int[] DezenasMaisAtrasadas(List<string> historico, int tamanho)
    {
        // ultimaVez[n] = posição no histórico do último concurso em que n saiu (-1 se nunca saiu).
        int[] ultimaVez = new int[61];
        Array.Fill(ultimaVez, -1);

        for (int i = 0; i < historico.Count; i++)
            foreach (int dezena in Dezenas(historico[i]))
                ultimaVez[dezena] = i;

        // Quanto mais antiga a última aparição, mais atrasada a dezena.
        return [.. Enumerable.Range(1, 60)
            .OrderBy(n => ultimaVez[n])
            .ThenBy(n => n)
            .Take(tamanho)
            .Order()];
    }

    /// <summary>
    /// Diz se o jogo foge dos padrões que muita gente joga (modo MenosPopulares). O jogo precisa:
    /// ter pelo menos metade das dezenas acima de 31 (fora das datas de aniversário); não ter 3 números seguidos;
    /// e não ter mais da metade das dezenas na mesma linha do volante, na mesma coluna do volante ou múltiplas de 5.
    /// </summary>
    public static bool FogeDosPadroesPopulares(int[] jogo)
    {
        int[] ordenado = [.. jogo.Order()];
        int metade = ordenado.Length / 2;

        bool foraDasDatas = ordenado.Count(n => n > 31) * 2 >= ordenado.Length;
        bool semTresSeguidos = !Enumerable.Range(0, ordenado.Length - 2).Any(i => ordenado[i + 2] == ordenado[i] + 2);

        // O volante tem 6 linhas de 10 números (01–10, 11–20, ...); cada coluna junta os números com o mesmo final.
        bool linhasOk = ordenado.CountBy(n => (n - 1) / 10).All(g => g.Value <= metade);
        bool colunasOk = ordenado.CountBy(n => n % 10).All(g => g.Value <= metade);
        bool multiplosDe5Ok = ordenado.Count(n => n % 5 == 0) <= metade;

        return foraDasDatas && semTresSeguidos && linhasOk && colunasOk && multiplosDe5Ok;
    }

    private static IEnumerable<int> Dezenas(string sorteio) => sorteio.Split('-').Select(int.Parse);

    // vezesJuntas[a, b] = quantos sorteios tiveram as dezenas a e b ao mesmo tempo.
    private static int[,] ContarPares(List<string> historico)
    {
        int[,] vezesJuntas = new int[61, 61];

        foreach (string sorteio in historico)
        {
            int[] dezenas = [.. Dezenas(sorteio)];

            foreach (int a in dezenas)
                foreach (int b in dezenas)
                    if (a != b)
                        vezesJuntas[a, b]++;
        }

        return vezesJuntas;
    }

    // Chama gerarJogo até completar a quantidade. Descarta jogos recusados pelo filtro aceitar, jogos que já estão
    // em gerados (compartilhado entre os grupos de uma mesma geração) e jogos que contêm um resultado já sorteado:
    // com 6 dezenas é o próprio resultado; com mais, alguma das combinações de 6 do jogo.
    private static List<int[]> GerarJogosIneditos(
        List<string> historico, int quantidade, HashSet<ulong> gerados, Func<int[]> gerarJogo,
        Func<int[], bool>? aceitar = null)
    {
        ulong[] sorteados = [.. historico.Select(s => Mascara(Dezenas(s)))];
        List<int[]> jogos = [];
        int tentativasRestantes = quantidade * 1000;

        while (jogos.Count < quantidade)
        {
            if (tentativasRestantes-- == 0)
                throw new Exception($"Não foi possível montar {quantidade} jogo(s) inédito(s) com essas opções. " +
                    "Tente menos jogos, menos dezenas por jogo, menos números da sorte ou outro modo.");

            int[] jogo = [.. gerarJogo().Order()];

            if (aceitar is not null && !aceitar(jogo))
                continue;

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
