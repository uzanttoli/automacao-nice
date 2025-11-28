using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;
using System.Diagnostics;

namespace PyxisNice.Reports
{
    public class AgentTimeCardProcessor : IRelatorioProcessor
    {
        private readonly int _compId;

        public AgentTimeCardProcessor(int compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
            Console.WriteLine("# Baixando AGENT_TIME_CARD");
            //await ReportUtils.BaixarRelatorioEspecifico(webDriverService, "https://home-c51.nice-incontact.com/inContact/Manage/Reports/CustomReports/AgentTimeCard.aspx?UHRequest=1", true, true);
            await ReportUtils.BaixarRelatorioEspecifico(webDriverService, $"div[comp-id='{_compId}']", true, true);
            await Task.Delay(5000);

            string agentTimeCardFilePath = Path.Combine(downloadDirectory, "AgentTimeCard.xlsx");
            ReportUtils.WaitForFile(agentTimeCardFilePath);
            string tempCsvFilePath = Path.Combine(downloadDirectory, "AgentTimeCard.csv");
            excelService.ConvertAndFormatExcelToCsv(agentTimeCardFilePath, tempCsvFilePath);
            var agentTimeCard = ReportUtils.RenomearEConverterArquivo(fileService, excelService, "AgentTimeCard", "AGENT_TIME_CARD", false, downloadDirectory, targetDirectory + "AGENT_TIME_CARD", "csv", "csv");
            await ReportUtils.ExecutarProcedimentoNoBanco(databaseService, "CCO.SP_BULK_CLARO_MOVEL_AGENT_TIME_CARD", agentTimeCard);
            await Task.Delay(2000);

            // Redirecionar para tela de relatorios
            Console.WriteLine("# Processado com sucesso, redirecionando para tela principal.");
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
        }
    }
}
