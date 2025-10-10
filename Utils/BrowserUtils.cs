using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PyxisNice.Utils
{
    public static class BrowserUtils
    {
        /// <summary>
        /// Executa um script Angular para capturar todos os dados do AG Grid e retorna em JSON.
        /// </summary>
        public static string ExtrairDadosDashboardFarol(IWebDriver driver, int timeoutEmSegundos = 15)
        {
            try
            {

                //var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutEmSegundos));
                // PLANO B: Se o código abaixo ainda falhar, troque a linha abaixo por:
                // wait.Until(d => d.FindElement(By.CssSelector(".ag-row")));
                // Isso vai esperar uma LINHA de dados aparecer, não apenas a estrutura do grid.
                //wait.Until(d => d.FindElement(By.CssSelector("[ag-grid]")));

                //var jsExecutor = (IJavaScriptExecutor)driver;

                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                // Script V2: Mais robusto, com múltiplas tentativas de acesso à API.
                string script = @"const gridEl = document.querySelector('[ag-grid]');

                                    const scope = angular.element(gridEl).scope();
                                    const gridOptions = scope?.$ctrl?.gridOptions;

                                    const allData = [];
                                    gridOptions.api.forEachNode(node => {
                                        allData.push(node.data);
                                    
                                    });
                                    
                                    const keys = Object.keys(allData[0] || {});
                                    const csvContent = [keys.join("";"")].concat(
                                        allData.map(row => keys.map(k => `""${(row[k] ?? """").toString().replace(/""/g, '""""')}""`).join("";""))
                                    ).join(""\n"");

                                    const blob = new Blob([csvContent], { type: ""text/csv;charset=utf-8;"" });
                                    const link = document.createElement(""a"");
                                    link.href = URL.createObjectURL(blob);
                                    link.download = ""SkillSummary.csv"";
                                    document.body.appendChild(link);
                                    link.click();
                                    document.body.removeChild(link);
                                    return allData;";

                var resultadoJs = js.ExecuteScript(script) as string;
                if (resultadoJs is null)
                {
                    return "[]";
                }

                Console.WriteLine(JsonConvert.SerializeObject(resultadoJs, Formatting.Indented));
                return JsonConvert.SerializeObject(JsonConvert.DeserializeObject(resultadoJs), Formatting.Indented);
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Erro: Elemento AG Grid (ou uma de suas linhas) não foi encontrado na página dentro do tempo limite.");
                return "[]";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro inesperado ao extrair dados do AG Grid: {ex.Message}");
                return "[]";
            }
        }

        /// <summary>
        /// Salva os dados JSON em formato CSV.
        /// </summary>
        public static void SalvarJsonComoCsv(string json, string filePath = "aggrid_export.csv")
        {
            var dados = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(json);
            if (dados == null || dados.Count == 0)
            {
                Console.WriteLine("Nenhum dado para exportar.");
                return;
            }

            var sb = new StringBuilder();
            var headers = string.Join(",", dados[0].Keys);
            sb.AppendLine(headers);

            foreach (var linha in dados)
            {
                var valores = new List<string>();
                foreach (var key in dados[0].Keys)
                {
                    var valor = linha.ContainsKey(key) ? linha[key]?.ToString()?.Replace("\"", "\"\"") : "";
                    valores.Add($"\"{valor}\"");
                }
                sb.AppendLine(string.Join(",", valores));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"CSV salvo em: {Path.GetFullPath(filePath)}");
        }
    }
}
