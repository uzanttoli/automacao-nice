using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;

namespace PyxisNice.Reports
{
    public class SkillSummaryProcessor : IRelatorioProcessor
    {
        private readonly string _compId;

        public SkillSummaryProcessor(string compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {

            Console.WriteLine("## - ## Summary Skill - V2 ## - ##");

            await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/mydashboard/#/myDashboards");
            Console.WriteLine(_compId);
            await ReportUtils.NavegarEDownloadMyDashboard(driver, wait, fileService, excelService, downloadDirectory, targetDirectory, databaseService, webDriverService, _compId);
            
            await Task.Delay(5000);

            wait.Until(d => d.FindElement(By.CssSelector(".ag-row")));

            Console.WriteLine("## - ## BAIXANDO DADOS ## - ##");
            BrowserUtils.ExtrairDadosDashboardFarol(driver);

            await Task.Delay(5000);

            Console.WriteLine("## - ## TRATANDO DADOS DO SKILL SUMMARY ## - ##");
            string summarySkillReportFilePath = Path.Combine(downloadDirectory, "SkillSummary.csv");
            Console.WriteLine(summarySkillReportFilePath);
            ReportUtils.WaitForFile(summarySkillReportFilePath);

            Console.WriteLine("## - ## CONVERTENDO E RENOMEANDO ARQUIVO ## - ##");
            var extracaoFarol = ReportUtils.RenomearEConverterArquivo(fileService, excelService, "SkillSummary", "EXTRACAO_FAROL", false, downloadDirectory, targetDirectory + "EXTRACAO_FAROL", "csv", "csv");

            Console.WriteLine("TRATANDO ARQUIVO");
            ReportUtils.RemoverQualificadoresAspas(extracaoFarol);

            Console.WriteLine("## - ## PROCESSANDO... ## - ##");
            await ReportUtils.ExecutarProcedimentoNoBanco(databaseService, "CCO.SP_BULK_CLARO_BASE_SUMMARY", extracaoFarol);
            await Task.Delay(2000);

            Console.WriteLine("## - ## EXECUTADO COM SUCESSO! ## - ##");

            // Redirecionar para tela de relatorios
            Console.WriteLine("# Processado com sucesso, redirecionando para tela principal.");
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
        }
    }

}