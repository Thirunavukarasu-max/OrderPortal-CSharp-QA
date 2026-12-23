using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace OrderPortal.Tests.Pages;

public sealed class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By UsernameInput = By.Id("username");
    private static readonly By PasswordInput = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By ErrorMessage = By.Id("login-error");

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open(string appDirectory)
    {
        var loginPath = Path.GetFullPath(Path.Combine(appDirectory, "login.html"));
        _driver.Navigate().GoToUrl(new Uri(loginPath).AbsoluteUri);
        _wait.Until(ExpectedConditions.ElementIsVisible(UsernameInput));
    }

    public void Login(string username, string password)
    {
        var usernameInput = _wait.Until(ExpectedConditions.ElementIsVisible(UsernameInput));
        usernameInput.Clear();
        usernameInput.SendKeys(username);

        var passwordInput = _driver.FindElement(PasswordInput);
        passwordInput.Clear();
        passwordInput.SendKeys(password);

        _driver.FindElement(LoginButton).Click();
    }

    public string GetErrorMessage()
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(ErrorMessage)).Text;
    }
}
