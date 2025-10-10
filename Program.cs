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

class Program
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    private const int SW_RESTORE = 9;

    enum Relatorio
    {
        IC_REPORTS_AGENTS_SUMMARY,
        ACTIVE_AGENTS,
        AGENT_TIME_CARD,
        SKILL_SUMMARY,
        ACTIVE_CONTACT
    }

    static Relatorio ultimoRelatorioProcessado = Relatorio.IC_REPORTS_AGENTS_SUMMARY;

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
        var activeAccount = appSettings.Accounts.FirstOrDefault(a => a.Status == 1);

        if (activeAccount == null)
        {
            Console.WriteLine("Nenhuma conta com Status == 1 encontrada.");
            return;
        }

        string username = activeAccount.Credentials.User;
        string password = activeAccount.Credentials.Password;

        //int reportIdAgentSummary = activeAccount.Reports.IC_Reports_AgentSummary;
        //int reportIdActiveAgents = activeAccount.Reports.ActiveAgents;
        //int reportIdActiveContacts = activeAccount.Reports.ActiveContacts;
        //int reportIdAgentTimeCard = activeAccount.Reports.AgentTimeCard;
        //int reportIdSkillSummary = activeAccount.Reports.SkillSummary;

        var options = ChromeOptionsHelper.GetChromeOptions(downloadDirectory);
        var chromeDriverPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
        var chromeDriverExecutable = Path.Combine(chromeDriverPath, "chromedriver.exe");

        if (!File.Exists(chromeDriverExecutable))
        {
            Console.WriteLine($"O arquivo {chromeDriverExecutable} não foi encontrado.");
            return;
        }
        var chromeDriverService = ChromeDriverService.CreateDefaultService(chromeDriverPath);
        IWebDriver driver = null;

        driver = new ChromeDriver(chromeDriverService, options);

        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromMinutes(5));

        IWebDriverService webDriverService = new WebDriverService(driver, wait);
        IFileService fileService = new FileService();
        IDatabaseService databaseService = new DatabaseService();
        IExcelService excelService = new ExcelService();

        try
        {
            await webDriverService.NavigateToUrl("https://ipc.claro.com.br/idp/startSSO.ping?PartnerSpId=https%3A%2F%2Fna1.nice-incontact.com%2Fauthentication%2Fv1%2Fsso%2Fsaml%3FtenantId%3D11ec17c6-45d3-93a0-9202-0242ac110003");
            var usernameField = await webDriverService.WaitForElement(By.Id("username"));
            await webDriverService.SendKeys(By.Id("username"), username);
            await webDriverService.SendKeys(By.Id("password"), password);
            await webDriverService.ClickElement(By.Id("signOnButton"));

            Console.WriteLine("Aguardando 1 minuto antes de iniciar a execução...");
            await Task.Delay(TimeSpan.FromMinutes(1));

            bool startAutomotationImmediate = false;
            int timeDefault = 15;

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
                    Console.WriteLine("Aguardando o próximo intervalo de 15 minutos...");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Mantendo intervalo normal de 15 minutos.");
            }

            while (true)
            {
                try
                {
                    var currentTime = DateTime.Now;

                    if (startAutomotationImmediate)
                    {
                        LoggerUtils.ConsoleHeader($"Iniciando execução imediata em: {currentTime}");
                        await ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);

                        await NavegadorUtils.LimparCacheENavegacao(driver);

                        startAutomotationImmediate = false;
                    }
                    else if (currentTime.Minute % timeDefault == 0)
                    {
                        LoggerUtils.ConsoleHeader($"Iniciando execução programada em: {currentTime}");
                        await ExecutarDownloadEMovimentacao(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait, activeAccount, DateTime.Now);

                        await NavegadorUtils.LimparCacheENavegacao(driver);
                    }
                    else
                    {
                        LoggerUtils.ConsoleHeader("Aguardando o próximo intervalo de 15 minutos...");
                        try
                        {
                            //driver.Navigate().Refresh();
                            await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                            LoggerUtils.ConsoleHeader("Refresh para preservação do token...");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ocorreu um erro ao tentar atualizar a página: {ex.Message}");
                        }
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1));
                }
                catch (WebDriverTimeoutException ex)
                {
                    Console.WriteLine($"Erro ao clicar em um elemento: {ex.Message}. Tentando novamente após 5 minutos...");
                    await Task.Delay(TimeSpan.FromMinutes(5));
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
                catch (WebDriverException ex) when (ex.Message.Contains("404") || ex.Message.Contains("NoSuchKey"))
                {
                    Console.WriteLine($"Erro de navegação detectado: {ex.Message}. Tentando novamente após 5 minutos...");
                    await Task.Delay(TimeSpan.FromMinutes(5));
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro inesperado: {ex.Message}. Tentando novamente após 5 minutos...");
                    await Task.Delay(TimeSpan.FromMinutes(5));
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

    static async Task ExecutarDownloadEMovimentacao(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait, PyxisNice.Models.Account activeAccount, DateTime inicioExecucao)
    {
        fileService.DeleteAllFilesInDirectory(downloadDirectory);

        int reportIdAgentSummary = activeAccount.Reports.IC_Reports_AgentSummary;
        int reportIdActiveAgents = activeAccount.Reports.ActiveAgents;
        int reportIdActiveContacts = activeAccount.Reports.ActiveContacts;
        int reportIdAgentTimeCard = activeAccount.Reports.AgentTimeCard;
        string reportIdSkillSummary = activeAccount.Reports.SkillSummary_V2;

        // Agora instanciamos as classes passando o compId correto
        var relatorioProcessors = new Dictionary<Relatorio, IRelatorioProcessor>
        {
            { Relatorio.IC_REPORTS_AGENTS_SUMMARY,
                new ICReportsAgentsSummaryProcessor(reportIdAgentSummary)
            },
            { Relatorio.ACTIVE_AGENTS,
                new ActiveAgentsProcessor(reportIdActiveAgents)
            },
            { Relatorio.AGENT_TIME_CARD,
                new AgentTimeCardProcessor(reportIdAgentTimeCard)
            },
            { Relatorio.ACTIVE_CONTACT,
                new ActiveContactProcessor(reportIdActiveContacts)
            },
            { Relatorio.SKILL_SUMMARY,
                new SkillSummaryProcessor(reportIdSkillSummary)
            },
        };

        var relatoriosComErro = new List<KeyValuePair<Relatorio, IRelatorioProcessor>>();

        foreach (var relatorio in relatorioProcessors)
        {
            try
            {
                await relatorio.Value.ProcessarRelatorio(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar o relatório {relatorio.Key}: {ex.Message}. Continuando com o próximo relatório...");
                await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                relatoriosComErro.Add(relatorio);

                Logger.LogError(ex, $"Erro ao processar relatório: {relatorio.Key}");

                string[] parametros = { $"Erro ao baixar relatorio: {relatorio.Key} processado em Program", $@"<html>
                                                                                            <body>
                                                                                                <h2>Olá!</h2>
                                                                                                <p>Este é um <strong>alerta de erro na automação do NICE</strong>.</p>
                                                                                                <p>Necessário verificar se comprometeu sua execução</p>
                                                                                                <ul>
                                                                                                    <li>Erro:
                                                                                                        <ul>
                                                                                                            <li>{ex.Message}</li>
                                                                                                        </ul>
                                                                                                    </li>
                                                                                                </ul>
                                                                                            </body>
                                                                                           </html>" };
                SendEmail.Executar(parametros);
            }
        }

        if (relatoriosComErro.Any())
        {
            Console.WriteLine("Tentando reprocessar relatórios com erro...");

            foreach (var relatorio in relatoriosComErro.ToList())
            {
                var tempoDecorrido = DateTime.Now - inicioExecucao;
                if (tempoDecorrido.TotalMinutes >= 13)
                {
                    Console.WriteLine("Tempo limite atingido. Encerrando tentativas para não atrapalhar o próximo ciclo.");
                    break;
                }

                try
                {
                    await relatorio.Value.ProcessarRelatorio(webDriverService, fileService, databaseService, excelService, downloadDirectory, targetDirectory, driver, wait);
                    Console.WriteLine($"Relatório {relatorio.Key} reprocessado com sucesso!");
                    relatoriosComErro.Remove(relatorio);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Falha ao reprocessar {relatorio.Key}: {ex.Message}");
                    await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                }
            }
        }
    }
}
