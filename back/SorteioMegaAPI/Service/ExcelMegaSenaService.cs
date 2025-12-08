namespace SorteioMegaAPI.Service;

using OfficeOpenXml;

public class ExcelMegaSenaService
{
    public static byte[] Baixar()
    {
        string url = "https://servicebus2.caixa.gov.br/portaldeloterias/api/resultados/download?modalidade=Mega-Sena";
        byte[] bytes = [];

        try
        {
            using HttpClient http = new();
            bytes = http.GetByteArrayAsync(url).Result;
        }
        catch (Exception ex)
        {

            throw new Exception("Erro ao baixar o arquivo Excel: " + ex.Message);
        }

        return bytes;
    }

    public static List<string> CaptarInformacoes(byte[] bytes)
    {
        EPPlusLicense epplusLicence = new();
        epplusLicence.SetNonCommercialPersonal("Usuário");

        List<string> historico = [];

        try
        {
            using MemoryStream ms = new(bytes);
            using ExcelPackage pkg = new(ms);

            ExcelWorksheet ws = pkg.Workbook.Worksheets[0];
            int ultimaLinha = ws.Dimension.End.Row;

            for (int i = 2; i <= ultimaLinha; i++)
            {
                int[] nums = new int[6];

                try
                {
                    if (!int.TryParse(ws.Cells[$"C{i}"].Text, out nums[0]) ||
                    !int.TryParse(ws.Cells[$"D{i}"].Text, out nums[1]) ||
                    !int.TryParse(ws.Cells[$"E{i}"].Text, out nums[2]) ||
                    !int.TryParse(ws.Cells[$"F{i}"].Text, out nums[3]) ||
                    !int.TryParse(ws.Cells[$"G{i}"].Text, out nums[4]) ||
                    !int.TryParse(ws.Cells[$"H{i}"].Text, out nums[5]))
                        continue;

                    Array.Sort(nums);
                    historico.Add(string.Join("-", nums.Select(n => n.ToString("00"))));
                }
                catch
                {
                    continue;
                }
            }
        }
        catch (Exception)
        {
            throw new Exception("Erro ao processar o arquivo Excel.");
        }

        if (historico.Count == 0)
            throw new Exception("Não foi possível obter o histórico de jogos.");

        return historico;
    }
}
