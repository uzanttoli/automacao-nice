using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;

namespace PyxisNice.Reports
{
    public class ActiveContactProcessor : IRelatorioProcessor
    {
        private readonly int _compId;
        public ActiveContactProcessor(int compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
            Console.WriteLine("# Baixando ACTIVE_CONTACT");
            //await ReportUtils.BaixarRelatorioEspecifico(webDriverService, "https://home-c51.nice-incontact.com/inContact/Manage/Reports/ActiveContacts.aspx?UHRequest=1", true);
            await ReportUtils.BaixarRelatorioEspecifico(webDriverService, $"div[comp-id='{_compId}']", true);
            await Task.Delay(5000);

            string activeContactFilePath = Path.Combine(downloadDirectory, "ActiveContacts.xlsx");
            ReportUtils.WaitForFile(activeContactFilePath);

            var activeContactsBase = ReportUtils.RenomearEConverterArquivo(fileService, excelService, "ActiveContacts", "ACTIVE_CONTACT", false, downloadDirectory, targetDirectory + "ACTIVE_CONTACT", "xlsx", "csv");
            await ReportUtils.ExecutarProcedimentoNoBanco(databaseService, "CCO.SP_BULK_CLARO_MOVEL_ACTIVE_CONTACT", activeContactsBase);
            await Task.Delay(2000);

            // Redirecionar para tela de relatorios
            Console.WriteLine("# Processado com sucesso, redirecionando para tela principal.");
            await ReportUtils.NavegarEBaixarRelatorios(webDriverService);
        }
    }
}
