using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;

namespace PyxisNice.Reports
{
    public class SkillSummaryProcessorV2 : IRelatorioProcessor
    {
        private readonly int _compId;

        public SkillSummaryProcessorV2(int compId)
        {
            _compId = compId;
        }

        public async Task ProcessarRelatorio(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait)
        {
            Console.WriteLine("## - ## Summary Skill ################");

            // Caminhos dos arquivos de registro
            //string proxyOffRegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "proxy_off.reg");
            //string proxyOnRegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "proxy_on.reg");

            // Executa o arquivo de registro para desativar o proxy
            //Console.WriteLine("Executando proxy_off.reg...");
            //ReportUtils.ExecutarArquivoDeRegistro(proxyOffRegPath);

            await ReportUtils.NavegarEDownloadDashboard(driver, wait, fileService, excelService, downloadDirectory, targetDirectory, databaseService, webDriverService, _compId);

            // Executa o arquivo de registro para reativar o proxy
            //Console.WriteLine("Executando proxy_on.reg...");
            //ReportUtils.ExecutarArquivoDeRegistro(proxyOnRegPath);
        }
    }
}
