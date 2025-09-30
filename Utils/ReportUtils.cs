using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using System.Diagnostics;

namespace PyxisNice.Utils
{
    public static class ReportUtils
    {
        public static async Task NavegarEBaixarRelatorios(IWebDriverService webDriverService)
        {
            await webDriverService.ClickElement(By.CssSelector("div.app-picker-panel"));
            await webDriverService.ClickElement(By.Id("select-reporting"));
        }

        public static async Task BaixarRelatorioEspecifico(IWebDriverService webDriverService, string relatorioSelector, bool aguardarCarregamento = false, bool relatorioManual = false)
        {
            try
            {
                Console.WriteLine($"Tentando clicar no relatório com o seletor: {relatorioSelector}");
                await webDriverService.ClickElement(By.CssSelector(relatorioSelector));
                await Task.Delay(5000);

                // Clicar no botão "Executar Relatório" se relatorioManual for true
                if (relatorioManual)
                {
                    Console.WriteLine("Clicando no botão 'Executar Relatório'...");
                    var runReportButton = By.Id("ctl00_ctl00_ctl00_BaseContent_ReportOptions_btnRunReport_ShadowButton");
                    await webDriverService.WaitForAndClickElement(runReportButton);
                    await Task.Delay(5000); // Aguarda o carregamento do relatório
                }

                if (aguardarCarregamento)
                {
                    Console.WriteLine("Aguardando o carregamento do relatório...");
                    await webDriverService.WaitForElementToDisappear(By.Id("ctl00_ctl00_ctl00_BaseContent_ReportContent_reportViewerControl_AsyncWait_Wait"));
                }

                await Task.Delay(3000);
                Console.WriteLine("Tentando clicar no botão de exportação...");
                await webDriverService.ClickElement(By.Id("ctl00_ctl00_ctl00_BaseContent_ReportContent_reportViewerControl_ctl05_ctl04_ctl00_Button"));
                await webDriverService.WaitForElement(By.Id("ctl00_ctl00_ctl00_BaseContent_ReportContent_reportViewerControl_ctl05_ctl04_ctl00_Menu"));
                Console.WriteLine("Tentando selecionar a opção de exportação para Excel...");
                await webDriverService.ClickElement(By.CssSelector("a[title='Excel']"));
                int initialTabCount = webDriverService.WindowHandles.Count;
                Console.WriteLine("Aguardando o fechamento da aba de exportação...");
                await webDriverService.WaitForTabToClose(initialTabCount);

            }
            catch (Exception ex)
            {
                try
                {
                    string audioFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources", "error-sound.wav");
                    if (File.Exists(audioFilePath))
                    {
                        using (var player = new System.Media.SoundPlayer(audioFilePath))
                        {
                            player.Play();
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Arquivo de áudio não encontrado: {audioFilePath}");
                    }
                }
                catch (Exception audioEx)
                {
                    Console.WriteLine($"Erro ao tentar reproduzir o áudio: {audioEx.Message}");
                }
                LoggerUtils.ConsoleError($"Erro ao baixar o relatório com o seletor {relatorioSelector}: {ex.Message}");
                Console.WriteLine($"Erro ao baixar o relatório com o seletor {relatorioSelector}: {ex.Message}");
                throw;
            }
        }

        public static void WaitForFile(string filePath)
        {
            int retries = 10;
            while (retries > 0)
            {
                try
                {
                    using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        if (stream.Length > 0)
                        {
                            break;
                        }
                    }
                }
                catch (IOException)
                {
                    retries--;
                    Thread.Sleep(500);
                }
            }
        }

        public static string RenomearEConverterArquivo(IFileService fileService, IExcelService excelService, string originalFileNamePattern, string newFileNamePattern, bool hasInterval, string downloadDirectory, string targetDirectory, string originalFileFormat, string newFileFormat)
        {
            string originalFileName = $"{originalFileNamePattern}.{originalFileFormat}";
            string originalFilePath = Path.Combine(downloadDirectory, originalFileName);

            string newFilePath = GerarNovoNomeArquivo(newFileNamePattern, hasInterval, targetDirectory, newFileFormat);
            string convertedFilePath = ConverterArquivo(excelService, originalFilePath, originalFileFormat, newFileFormat, downloadDirectory, originalFileNamePattern);

            MoverERenomearArquivo(fileService, convertedFilePath, newFilePath);

            return newFilePath;
        }

        public static string GerarNovoNomeArquivo(string newFileNamePattern, bool hasInterval, string targetDirectory, string newFileFormat)
        {
            var currentTime = DateTime.Now;
            var currentDate = currentTime.Date;
            var intervalTime = IntervalCalculator.GetCurrentInterval(currentTime);

            string today = currentDate.ToString("ddMMyyyy");
            string intervalFormatted = hasInterval ? $"_{intervalTime:HHmm}" : "";
            string newFileName = $"{today}_1_{newFileNamePattern}{intervalFormatted}.{newFileFormat}";
            string newFilePath = Path.Combine(targetDirectory, newFileName);

            return newFilePath;
        }

        public static string ConverterArquivo(IExcelService excelService, string originalFilePath, string originalFileFormat, string newFileFormat, string downloadDirectory, string originalFileNamePattern)
        {
            if (originalFileFormat == "xlsx" && newFileFormat == "csv")
            {
                string tempCsvFilePath = Path.Combine(downloadDirectory, $"{originalFileNamePattern}.csv");
                excelService.ConvertXlsxToCsv(originalFilePath, tempCsvFilePath);
                return tempCsvFilePath;
            }
            return originalFilePath;
        }

        public static void MoverERenomearArquivo(IFileService fileService, string originalFilePath, string newFilePath)
        {
            fileService.MoveFile(originalFilePath, newFilePath);
        }

        public static async Task ExecutarProcedimentoNoBanco(IDatabaseService databaseService, string procedureName, string filePath)
        {
            await databaseService.ExecuteProcedureAsync(procedureName, "@CAMINHO", filePath);
        }

        public static async Task NavegarEDownloadDashboard(IWebDriver driver, WebDriverWait wait, IFileService fileService, IExcelService excelService, string downloadDirectory, string targetDirectory, IDatabaseService databaseService, IWebDriverService webDriverService, int reportId)
        {
            await webDriverService.WaitForAndClickElement(By.Id("Dashboards"));

            // Selecionar a opção "extracao_competencias_skill_cco" no dropdown
            var dropdown = await webDriverService.WaitForElement(By.Id("dashboardUserViewList"));
            var selectElement = new SelectElement(dropdown);
            selectElement.SelectByValue($"{reportId}");

            // Aguardar o carregamento do dashboard
            await Task.Delay(5000);

            // Clicar no ícone de exportação
            await webDriverService.WaitForAndClickElement(By.CssSelector(".widgetExportIconContainer img[src='/inContact/css/dashboard/images/widgetExport.gif']"));

            // Selecionar a opção "Excel (*.xlsx)"
            await webDriverService.WaitForAndClickElement(By.XPath("//li[text()='Excel (*.xlsx)']"));

            await Task.Delay(3000);

            // Renomear e converter o arquivo baixado
            string originalFilePath = Path.Combine(downloadDirectory, "SkillSummary.xlsx");
            string tempCsvFilePath = Path.Combine(downloadDirectory, "SkillSummary.csv");
            excelService.ConvertAndFormatExcelToCsv(originalFilePath, tempCsvFilePath);
            var skillSummary = RenomearEConverterArquivo(fileService, excelService, "SkillSummary", "SKILL_SUMMARY", true, downloadDirectory, targetDirectory + "SKILL_SUMMARY", "csv", "csv");
            LoggerUtils.ConsoleWriteLine($"CCO.SP_BULK_CLARO_MOVEL_SUMMARY_SKILL");
            await databaseService.ExecuteProcedureAsync("CCO.SP_BULK_CLARO_MOVEL_SUMMARY_SKILL", "@CAMINHO", skillSummary);
            await Task.Delay(2000);
        }

        public static void ExecutarArquivoDeRegistro(string regFilePath)
        {
            if (!File.Exists(regFilePath))
            {
                throw new FileNotFoundException($"O arquivo de registro não foi encontrado: {regFilePath}");
            }

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "regedit.exe",
                    Arguments = $"/s \"{regFilePath}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new Exception($"Erro ao executar o arquivo de registro: {regFilePath}");
            }
        }

    }
}

