using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using PyxisNice.Interfaces;
using PyxisNice.Reports;
using PyxisNice.Utils;

namespace PyxisNice.AutomationTasks
{

    enum Relatorio
    {
        AGENT_TIME_CARD,
        ACTIVE_CONTACT,
        SKILL_SUMMARY
    }
    class ExecuteAutomotationSeconds
    {

        public static async Task ExecutarDownloadEMovimentacao(IWebDriverService webDriverService, IFileService fileService, IDatabaseService databaseService, IExcelService excelService, string downloadDirectory, string targetDirectory, IWebDriver driver, WebDriverWait wait, PyxisNice.Models.Account activeAccount, DateTime inicioExecucao)
        {
            Actions actions =  new Actions(driver);

            List<string> reportList = ["AgentTimeCard.xlsx", "ActiveContacts.xlsx", "SkillSummary.csv"];

            foreach (var report in reportList)
            {
                fileService.DeleteFileInDirectory(downloadDirectory, report);
            }

            //fileService.DeleteFileInDirectory(downloadDirectory, "AgentTimeCard.xlsx");

            int reportIdAgentTimeCard = activeAccount.Reports.AgentTimeCard;
            int reportIdActiveContacts = activeAccount.Reports.ActiveContacts;
            string reportIdSkillSummary = activeAccount.Reports.SkillSummary_V2;

            var relatorioProcessors = new Dictionary<Relatorio, IRelatorioProcessor>
            {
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
