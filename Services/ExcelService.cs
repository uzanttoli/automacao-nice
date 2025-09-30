using ClosedXML.Excel;
using PyxisNice.Interfaces;

public class ExcelService : IExcelService
{
    public void ConvertXlsxToCsv(string inputFilePath, string outputFilePath)
    {
        using (var workbook = new XLWorkbook(inputFilePath))
        {
            var worksheet = workbook.Worksheet(1); // Primeira aba da planilha
            using (var writer = new StreamWriter(outputFilePath))
            {
                for (int row = 1; row <= worksheet.LastRowUsed().RowNumber(); row++)
                {
                    var values = worksheet.Row(row)
                        .Cells(1, worksheet.LastColumnUsed().ColumnNumber())
                        .Select(c => c.GetString());

                    writer.WriteLine(string.Join(";", values));
                }
            }
        }
    }

    public void ConvertAndFormatExcelToCsv(string inputFilePath, string outputFilePath)
    {
        Console.WriteLine($"Iniciando processamento do arquivo: {inputFilePath}");

        // Primeiro, converter o arquivo Excel para CSV
        ConvertXlsxToCsv(inputFilePath, outputFilePath);

        // Agora, fazer as alterações necessárias no CSV
        var lines = File.ReadAllLines(outputFilePath).ToList();
        var header = lines[0];
        lines.RemoveAt(0);

        var data = lines.Select(line => line.Split(';').ToList()).ToList();

        string lastEquipe = "";
        string lastAgente = "";

        // Preenchendo valores vazios com o último valor conhecido
        foreach (var row in data)
        {
            if (!string.IsNullOrEmpty(row[0]))
            {
                lastEquipe = row[0];
            }
            else
            {
                row[0] = lastEquipe;
            }

            if (!string.IsNullOrEmpty(row[1]))
            {
                lastAgente = row[1];
            }
            else
            {
                row[1] = lastAgente;
            }
        }

        // Removendo linhas onde as colunas A e B têm valores, mas as colunas C, D, E e F estão vazias
        data = data.Where(row => !(string.IsNullOrEmpty(row[2]) && string.IsNullOrEmpty(row[3]) && string.IsNullOrEmpty(row[4]) && string.IsNullOrEmpty(row[5]))).ToList();

        // Salvando as alterações no CSV
        using (var writer = new StreamWriter(outputFilePath))
        {
            writer.WriteLine(header);
            foreach (var row in data)
            {
                writer.WriteLine(string.Join(";", row));
            }
        }

        Console.WriteLine("Processo concluído! Arquivo salvo em: " + outputFilePath);
    }
}