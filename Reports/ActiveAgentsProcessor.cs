using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;

namespace PyxisNice.Reports
{
    public class ActiveAgentsProcessor : IRelatorioProcessor
    {
        private readonly int _compId;

        public ActiveAgentsProcessor(int compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
            Console.WriteLine("# Baixando ACTIVE_AGENTS");
            //await ReportUtils.BaixarRelatorioEspecifico(webDriverService, "https://home-c51.nice-incontact.com/inContact/Manage/Reports/ActiveAgents.aspx?UHRequest=1");
            await ReportUtils.BaixarRelatorioEspecifico(webDriverService, $"div[comp-id='{_compId}']");
            await Task.Delay(2000);

            string activeAgentsFilePath = Path.Combine(downloadDirectory, "ActiveAgents.xlsx");
            ReportUtils.WaitForFile(activeAgentsFilePath);

            var activeAgentsBase = ReportUtils.RenomearEConverterArquivo(fileService, excelService, "ActiveAgents", "ACTIVE_AGENTS", false, downloadDirectory, targetDirectory + "ACTIVE_AGENTS", "xlsx", "csv");
            await ReportUtils.ExecutarProcedimentoNoBanco(databaseService, "CCO.SP_BULK_CLARO_MOVEL_ACTIVE_AGENTS", activeAgentsBase);
            await Task.Delay(2000);

            // Redirecionar para tela de relatorios
            Console.WriteLine("# Processado com sucesso, redirecionando para tela principal.");
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
        }
    }
}
