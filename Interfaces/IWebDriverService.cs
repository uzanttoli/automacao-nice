using OpenQA.Selenium;


namespace PyxisNice.Interfaces
{
    public interface IWebDriverService
    {
        Task<IWebElement> WaitForElement(By by);
        Task WaitForAndClickElement(By by, bool useJavaScriptClick = true, int delay = 1000);
        Task ClickElement(By by);
        Task NavigateToUrl(string url);
        Task WaitForPageToLoadAsync(int timeoutSeconds = 30);
        Task<bool> ElementExistsAsync(By by);
        Task<string> GetElementText(By by);
        Task SendKeys(By by, string keys);
        Task<bool> WaitForTabToCloseAsync(int initialTabCount, int timeoutInSeconds = 300);
        Task WaitForElementToDisappear(By by);
        IReadOnlyCollection<string> WindowHandles { get; }

    }
}
