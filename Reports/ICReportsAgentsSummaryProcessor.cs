using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;

namespace PyxisNice.Reports
{
    // Relatório de Resumo do Agente
    public class ICReportsAgentsSummaryProcessor : IRelatorioProcessor
    {
        private readonly int _compId;

        public ICReportsAgentsSummaryProcessor(int compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
            Console.WriteLine("# Baixando IC_REPORTS_AGENT_SUMMARY");
            //await ReportUtils.BaixarRelatorioEspecifico(webDriverService, "https://home-c51.nice-incontact.com/inContact/Manage/Reports/CustomReports/AgentSummary.aspx?UHRequest=1", false);
            await ReportUtils.BaixarRelatorioEspecifico(webDriverService, $"div[comp-id='{_compId}']", false);
            await Task.Delay(2000);

            string icReportsAgentSummaryFilePath = Path.Combine(downloadDirectory, "IC_Reports_AgentSummary.xlsx");
            ReportUtils.WaitForFile(icReportsAgentSummaryFilePath);
            var icReportsAgentSummary = ReportUtils.RenomearEConverterArquivo(fileService, excelService, "IC_Reports_AgentSummary", "IC_REPORTS_AGENT_SUMMARY", true, downloadDirectory, targetDirectory + "IC_REPORTS_AGENT_SUMMARY", "xlsx", "csv");
            await ReportUtils.ExecutarProcedimentoNoBanco(databaseService, "CCO.SP_BULK_CLARO_MOVEL_IC_REPORTS_AGENT_SUMMARY", icReportsAgentSummary);
            await Task.Delay(2000);

            // Redirecionar para tela de relatorios
            Console.WriteLine("# Processado com sucesso, redirecionando para tela principal.");
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
        }
    }
}
