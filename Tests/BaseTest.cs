using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OrderPortal.Tests.Drivers;
using OrderPortal.Tests.Pages;

namespace OrderPortal.Tests.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected LoginPage LoginPage { get; private set; } = null!;
    protected InventoryPage InventoryPage { get; private set; } = null!;

    private string AppDirectory => Path.Combine(AppContext.BaseDirectory, "TestApp");

    [SetUp]
    public void SetUp()
    {
        Driver = DriverFactory.CreateChromeDriver();
        LoginPage = new LoginPage(Driver);
        LoginPage.Open(AppDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed
                && Driver is ITakesScreenshot screenshotDriver)
            {
                var screenshotsDirectory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(screenshotsDirectory);

                var safeTestName = string.Concat(TestContext.CurrentContext.Test.Name
                    .Select(character => Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
                var screenshotPath = Path.Combine(screenshotsDirectory, $"{safeTestName}.png");
                screenshotDriver.GetScreenshot().SaveAsFile(screenshotPath);
                TestContext.AddTestAttachment(screenshotPath);
            }
        }
        finally
        {
            DriverFactory.Quit(Driver);
        }
    }

    protected void LoginSuccessfully()
    {
        LoginPage.Login("standard_user", "secret_sauce");
        InventoryPage = new InventoryPage(Driver);
    }
}
