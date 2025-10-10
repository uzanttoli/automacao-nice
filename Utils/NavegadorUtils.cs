using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static class NavegadorUtils
{
    public static Task LimparCacheENavegacao(IWebDriver driver)
    {
        try
        {
            if (driver is ChromeDriver chromeDriver)
            {
                Console.WriteLine("Limpando cache e histórico de navegação...");

                chromeDriver.ExecuteCdpCommand("Network.clearBrowserCache", new Dictionary<string, object>());

                //chromeDriver.ExecuteCdpCommand("BrowsingData.removeHistory", new Dictionary<string, object>());

                Console.WriteLine("Cache e histórico limpos com sucesso!");
            }
            else
            {
                Console.WriteLine(" O driver atual não é um ChromeDriver. Operação ignorada.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao limpar cache/histórico: {ex.Message}");
        }

        return Task.CompletedTask;
    }
}
