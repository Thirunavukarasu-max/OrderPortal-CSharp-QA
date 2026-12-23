using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace OrderPortal.Tests.Drivers;

public static class DriverFactory
{
    public static IWebDriver CreateChromeDriver()
    {
        var options = new ChromeOptions();
        var headlessValue = Environment.GetEnvironmentVariable("HEADLESS");
        var headless = string.IsNullOrWhiteSpace(headlessValue)
            || !bool.TryParse(headlessValue, out var parsedHeadless)
            || parsedHeadless;

        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--disable-gpu");

        return new ChromeDriver(options);
    }

    public static void Quit(IWebDriver? driver)
    {
        driver?.Quit();
        driver?.Dispose();
    }
}
