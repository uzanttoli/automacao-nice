using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using PyxisNice.Interfaces;
using SeleniumExtras.WaitHelpers;

public class WebDriverService : IWebDriverService
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public WebDriverService(IWebDriver driver, WebDriverWait wait)
    {
        _driver = driver;
        _wait = wait;
    }

    public async Task<IWebElement> WaitForElement(By by)
    {
        return await Task.Run(() => _wait.Until(ExpectedConditions.ElementToBeClickable(by)));
    }

    public async Task WaitForAndClickElement(By by, bool useJavaScriptClick = true, int delay = 1000)
    {
        var element = _wait.Until(ExpectedConditions.ElementToBeClickable(by));
        if (element.Displayed && element.Enabled)
        {
            if (useJavaScriptClick)
            {
                var jsExecutor = (IJavaScriptExecutor)_driver;
                jsExecutor.ExecuteScript("arguments[0].click();", element);
            }
            else
            {
                element.Click();
            }
            await Task.Delay(delay);
        }
        else
        {
            throw new ElementNotInteractableException("Elemento não está interagível.");
        }
    }

    public async Task ClickElement(By by)
    {
        await WaitForAndClickElement(by);
    }

    public async Task NavigateToUrl(string url)
    {
        _driver.Navigate().GoToUrl(url);
    }

    public async Task<string> GetElementText(By by)
    {
        var element = await WaitForElement(by);
        return element.Text;
    }

    public async Task SendKeys(By by, string keys)
    {
        var element = await WaitForElement(by);
        element.SendKeys(keys);
    }

    public async Task WaitForElementToDisappear(By by)
    {
        await Task.Run(() => _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(by)));
    }

    public async Task<bool> WaitForTabToCloseAsync(int initialTabCount, int timeoutInSeconds = 300)
    {
        //var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutInSeconds));
        //await Task.Run(() => wait.Until(d => d.WindowHandles.Count < initialTabCount));

        try
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutInSeconds))
            {
                PollingInterval = TimeSpan.FromSeconds(1)
            };

            wait.IgnoreExceptionTypes(typeof(NoSuchWindowException), typeof(WebDriverException));

            await Task.Run(() =>
            {
                wait.Until(d =>
                {
                    try
                    {
                        return d.WindowHandles.Count < initialTabCount;
                    }
                    catch (WebDriverException)
                    {
                        return true;
                    }
                });
            });

            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Console.WriteLine($"[AVISO] Timeout: aba não foi fechada após {timeoutInSeconds} segundos.");
            return false;
        }
        catch (WebDriverException ex)
        {
            Console.WriteLine($"[ERRO] Driver falhou durante espera: {ex.Message}");
            return false;
        }
    }

    public void SwitchToIframe(By by)
    {
        var iframe = _wait.Until(ExpectedConditions.ElementIsVisible(by));
        _driver.SwitchTo().Frame(iframe);
    }

    public void SwitchToDefaultContent()
    {
        _driver.SwitchTo().DefaultContent();
    }

    public IReadOnlyCollection<string> WindowHandles => _driver.WindowHandles;

    public async Task WaitForPageToLoadAsync(int timeoutSeconds = 90)
    {
        var wait = new WebDriverWait(new SystemClock(), _driver, TimeSpan.FromSeconds(timeoutSeconds), TimeSpan.FromMilliseconds(500));
        wait.Until(d =>
        {
            try
            {
                return ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").ToString() == "complete";
            }
            catch
            {
                return false;
            }
        });
    }

    public async Task<bool> ElementExistsAsync(By by)
    {
        return await Task.Run(() =>
        {
            try
            {
                return _driver.FindElements(by).Count > 0;
            }
            catch
            {
                return false;
            }
        });
    }

}