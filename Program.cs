using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using PyxisNice.Utils;
using System.Runtime.InteropServices;
using PyxisNice.Reports;
using Microsoft.Extensions.Configuration;
using PyxisNice.Models;
using PyxisNice.Enums;
using PyxisNice.AutomationTasks;

class Program
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    private const int SW_RESTORE = 9;

    //enum Relatorio
    //{
    //    IC_REPORTS_AGENTS_SUMMARY,
    //    ACTIVE_AGENTS,
    //    AGENT_TIME_CARD,
    //    SKILL_SUMMARY,
    //    ACTIVE_CONTACT
    //}

    //static Relatorio ultimoRelatorioProcessado = Relatorio.IC_REPORTS_AGENTS_SUMMARY;

    static async Task Main(string[] args)
    {

        string downloadDirectory = @"\\10.48.16.104\cco\EXTRACAO\CLARO_MOVEL\DADOS_NICE\BASES_BACKUP";

        string targetDirectory = @"\\10.48.16.104\cco\EXTRACAO\CLARO_MOVEL\DADOS_NICE\";

        LoggerUtils.ConsoleHeader("AUTOMAÇÃO NICE");

        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var appSettings = new AppSettings();
        config.Bind(appSettings);

        // Encontra a conta ativa
        var activeAccount                   = appSettings.Accounts.FirstOrDefault(a => a.Status == 1);

        if (activeAccount == null)
        {
            Console.WriteLine("Nenhuma conta com Status == 1 encontrada.");
            return;
        }

        string username                     = activeAccount.Credentials.User;
        string password                     = activeAccount.Credentials.Password;

        var options                         = ChromeOptionsHelper.GetChromeOptions(downloadDirectory);
        var chromeDriverPath                = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
        var chromeDriverExecutable          = Path.Combine(chromeDriverPath, "chromedriver.exe");

        if (!File.Exists(chromeDriverExecutable))
        {
            Console.WriteLine($"O arquivo {chromeDriverExecutable} não foi encontrado.");
            return;
        }
        var chromeDriverService             = ChromeDriverService.CreateDefaultService(chromeDriverPath);
        IWebDriver driver                   = null;

        driver                              = new ChromeDriver(chromeDriverService, options, TimeSpan.FromMinutes(4));

        driver.Manage().Timeouts().PageLoad                 = TimeSpan.FromSeconds(300);
        driver.Manage().Timeouts().ImplicitWait             = TimeSpan.FromSeconds(60);
        driver.Manage().Timeouts().AsynchronousJavaScript   = TimeSpan.FromSeconds(120);

        WebDriverWait wait                  = new WebDriverWait(driver, TimeSpan.FromSeconds(300)); // 5 minutos para não estourar o tempo enquanto a pagina aguarda o processamento concluir.

        IWebDriverService webDriverService  = new WebDriverService(driver, wait);
        IFileService fileService            = new FileService();
        IDatabaseService databaseService    = new DatabaseService();
        IExcelService excelService          = new ExcelService();

        try
        {
            await webDriverService.NavigateToUrl("https://ipc.claro.com.br/idp/startSSO.ping?PartnerSpId=https%3A%2F%2Fna1.nice-incontact.com%2Fauthentication%2Fv1%2Fsso%2Fsaml%3FtenantId%3D11ec17c6-45d3-93a0-9202-0242ac110003");
            var usernameField = await webDriverService.WaitForElement(By.Id("username"));
            await webDriverService.SendKeys(By.Id("username"), username);
            await webDriverService.SendKeys(By.Id("password"), password);
            await webDriverService.ClickElement(By.Id("signOnButton"));

            bool startAutomotationImmediate = false;
            int timeDefault                 = 15;
            int reportChoiceExecute         = 0;

            Console.WriteLine("Deseja iniciar o processamento agora?");
            Console.WriteLine("1. SIM");
            Console.WriteLine("2. NÃO");

            var currentInput = Console.ReadLine() ?? String.Empty;

            if(Enum.TryParse<CurrentReprocessEnum>(currentInput, true, out var currentReprocessEnum))
            {
                if(currentReprocessEnum == CurrentReprocessEnum.Sim)
                {
                    startAutomotationImmediate = true;
                    Console.WriteLine("Inicialização imediata solicitada (sem esperar o ciclo de 15 minutos).");
                }
                else
                {
                    Console.WriteLine($"Aguardando o próximo intervalo de {timeDefault} minutos...");
                }
            }
            else
            {
                Console.WriteLine($"Entrada inválida. Mantendo intervalo normal de {timeDefault} minutos.");
            }

            Console.WriteLine("Qual base deseja executar?");
            Console.WriteLine("1. IC_Summary_skill e Active Agents");
            Console.WriteLine("2. Demais Bases [Intervalo de 15 em 15 min] - Agent Time card, Active Contact e Skill Summary?");

            var currentChoiceReport = Console.ReadLine() ?? String.Empty;

            if(Enum.TryParse<CurrentChoiceReportExecute>(currentChoiceReport, true, out var currentChoiceReportExecute))
            {
                if(currentChoiceReportExecute == CurrentChoiceReportExecute.firstReportsList)
                {
                    reportChoiceExecute = 1;
                }
                else if(currentChoiceReportExecute == CurrentChoiceReportExecute.secondReportsList)
                {
                    reportChoiceExecute = 2;
                }
            }

            Console.WriteLine("Aguardando 1 minuto antes de iniciar a execução...");
            await Task.Delay(TimeSpan.FromMinutes(1));

            while (true)
            {
                try
                {
                    var currentTime = DateTime.Now;

                    if (startAutomotationImmediate)
                    {
                        LoggerUtils.ConsoleHeader($"Iniciando execução imediata em: {currentTime}");
                        if(reportChoiceExecute == 1)
                        {
                           await ExecuteAutomotationFirst.ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);
                        }
                        else if(reportChoiceExecute == 2)
                        {
                            await ExecuteAutomotationSeconds.ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);
                        }

                        startAutomotationImmediate = false;
                    }
                    else if (currentTime.Minute % timeDefault == 0)
                    {
                        LoggerUtils.ConsoleHeader($"Iniciando execução programada em: {currentTime}");

                        if (reportChoiceExecute == 1)
                        {
                            await ExecuteAutomotationFirst.ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);
                        }
                        else if (reportChoiceExecute == 2)
                        {
                            await ExecuteAutomotationSeconds.ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);
                        }
                    }
                    else
                    {
                        LoggerUtils.ConsoleHeader($"Aguardando o próximo intervalo de {timeDefault} minutos...");
                        try
                        {
                            driver.Navigate().Refresh();
                            LoggerUtils.ConsoleHeader("Refresh para preservação do token...");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ocorreu um erro ao tentar atualizar a página: {ex.Message}");
                            //await Task.Delay(TimeSpan.FromSeconds(30));
                            await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                        }
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1));
                }
                catch (WebDriverTimeoutException ex)
                {
                    Console.WriteLine($"Erro ao clicar em um elemento: {ex.Message}.");
                    //await Task.Delay(TimeSpan.FromMinutes(1));
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
                catch (WebDriverException ex) when (ex.Message.Contains("404") || ex.Message.Contains("NoSuchKey"))
                {
                    Console.WriteLine($"Erro de navegação detectado: {ex.Message}.");
                    //await Task.Delay(TimeSpan.FromMinutes(2));
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro inesperado: {ex.Message}.");
                    //await Task.Delay(TimeSpan.FromMinutes(2));
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro durante a execução: {ex.Message}");
            await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
        }
    }
}
