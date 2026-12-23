using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace OrderPortal.Tests.Pages;

public sealed class InventoryPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By SearchInput = By.Id("product-search");
    private static readonly By ProductCards = By.CssSelector(".product-card");
    private static readonly By CartCount = By.Id("cart-count");
    private static readonly By CartButton = By.Id("cart-button");
    private static readonly By CheckoutForm = By.Id("checkout-form");
    private static readonly By CustomerName = By.Id("customer-name");
    private static readonly By CustomerEmail = By.Id("customer-email");
    private static readonly By PlaceOrderButton = By.Id("place-order");
    private static readonly By CheckoutError = By.Id("checkout-error");
    private static readonly By OrderConfirmation = By.Id("order-confirmation");

    public InventoryPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        _wait.Until(ExpectedConditions.ElementIsVisible(SearchInput));
    }

    public void Search(string query)
    {
        var search = _driver.FindElement(SearchInput);
        search.Clear();
        search.SendKeys(query);
    }

    public IReadOnlyCollection<IWebElement> GetVisibleProducts()
    {
        return _driver.FindElements(ProductCards)
            .Where(product => product.Displayed)
            .ToArray();
    }

    public void AddProductToCart(string productName)
    {
        var product = _wait.Until(driver => driver.FindElements(ProductCards)
            .FirstOrDefault(card => card.Displayed
                && card.FindElement(By.CssSelector(".product-name")).Text == productName)
            ?? throw new NoSuchElementException($"Product '{productName}' was not found."));

        product.FindElement(By.CssSelector(".add-to-cart")).Click();
    }

    public string GetCartCount()
    {
        return _driver.FindElement(CartCount).Text;
    }

    public void OpenCheckout()
    {
        _driver.FindElement(CartButton).Click();
        _wait.Until(ExpectedConditions.ElementIsVisible(CheckoutForm));
    }

    public void SubmitCheckout(string name, string email)
    {
        var nameInput = _driver.FindElement(CustomerName);
        nameInput.Clear();
        nameInput.SendKeys(name);

        var emailInput = _driver.FindElement(CustomerEmail);
        emailInput.Clear();
        emailInput.SendKeys(email);

        _driver.FindElement(PlaceOrderButton).Click();
    }

    public string GetCheckoutError()
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(CheckoutError)).Text;
    }

    public string GetOrderConfirmation()
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(OrderConfirmation)).Text;
    }
}
