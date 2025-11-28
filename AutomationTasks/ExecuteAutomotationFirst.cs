using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using PyxisNice.Interfaces;
using PyxisNice.Reports;
using PyxisNice.Utils;
using Microsoft.IdentityModel.Tokens;
using OpenQA.Selenium.Interactions;

namespace PyxisNice.AutomationTasks
{

    enum RelatorioOther
    {
        IC_REPORTS_AGENTS_SUMMARY,
        ACTIVE_AGENTS
    }

    public class ExecuteAutomotationFirst
    {
        public static async Task ExecutarDownloadEMovimentacao(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait, PyxisNice.Models.Account activeAccount, DateTime inicioExecucao)
        {

            Actions actions = new Actions(driver);

            List<string> reportList = ["ActiveAgents.xlsx","IC_Reports_AgentSummary.xlsx"];

            foreach (var report in reportList)
            {
                fileService.DeleteFileInDirectory(downloadDirectory, report);
            }

            int reportIdIcReportsAgentSummary = activeAccount.Reports.IC_Reports_AgentSummary;
            int reportIdActiveAgents = activeAccount.Reports.ActiveAgents;

            // Agora instanciamos as classes passando o compId correto
            var relatorioProcessors = new Dictionary<RelatorioOther, IRelatorioProcessor>
            {
                { RelatorioOther.IC_REPORTS_AGENTS_SUMMARY,
                    new ICReportsAgentsSummaryProcessor(reportIdIcReportsAgentSummary)
                },
                { RelatorioOther.ACTIVE_AGENTS,
                    new ActiveAgentsProcessor(reportIdActiveAgents)
                },
            };

            var relatoriosComErro = new List<KeyValuePair<RelatorioOther, IRelatorioProcessor>>();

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
                }
            }

            if (relatoriosComErro.Any())
            {
                Console.WriteLine("Tentando reprocessar relatórios com erro...");

                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                string key = "wfo_saas.userDetails";

                object storedValue = js.ExecuteScript($"return localStorage.getItem('{key}')");
                
                string messageEmail;

                if (String.IsNullOrEmpty(storedValue?.ToString())) 
                {
                    messageEmail = "Conta do Nice está deslogada, necessário verificação.";
                }
                else
                {
                    messageEmail = String.Join(", ", relatoriosComErro.ToList());
                }

                string[] parametros = { $"Erro ao baixar o relatório.", 
                                        $@"<html>
                                           <body>
                                                <p>Este é um <strong>alerta de erro na automação do NICE</strong>.</p>
                                                <p>Necessário verificar se comprometeu sua execução, estamos tentando reprocessar...</p>
                                                <ul>
                                                    <li>{messageEmail}</li>
                                                </ul>
                                           </body>
                                           </html>"
                };

                SendEmail.Executar(parametros);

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

                        actions.KeyDown(Keys.Control).SendKeys(Keys.F5).KeyUp(Keys.Control).Perform(); // Ctrl + F5

                        await webDriverService.NavigateToUrl("https://na1.nice-incontact.com/apps/#/reporting/wfo");
                    }
                }
            }
        }
    }
}
