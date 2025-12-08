namespace SorteioMegaAPI.Service;

public class SortearNumerosService
{
    public static int[] Sortear(List<string> historico)
    {
        Random rnd = new();
        int[] jogoFinal;

        while (true)
        {
            List<int> numeros = [];

            while (numeros.Count < 6)
            {
                int n = rnd.Next(1, 61);

                if (!numeros.Contains(n))
                    numeros.Add(n);
            }

            numeros.Sort();
            string chave = string.Join("-", numeros.Select(n => n.ToString("00")));

            if (!historico.Contains(chave))
            {
                jogoFinal = [.. numeros];
                break;
            }
        }

        return jogoFinal;
    }
}
