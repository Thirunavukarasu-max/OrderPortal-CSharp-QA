using NUnit.Framework;

namespace OrderPortal.Tests.Tests;

[TestFixture]
public sealed class OrderWorkflowTests : BaseTest
{
    [Test]
    public void ValidLogin_OpensProductInventory()
    {
        LoginSuccessfully();

        Assert.That(InventoryPage.GetVisibleProducts(), Has.Count.EqualTo(4));
    }

    [TestCase("", "secret_sauce", "Username is required.")]
    [TestCase("standard_user", "", "Password is required.")]
    [TestCase("unknown_user", "wrong_password", "Invalid username or password.")]
    public void InvalidLogin_ShowsValidationMessage(string username, string password, string expectedMessage)
    {
        LoginPage.Login(username, password);

        Assert.That(LoginPage.GetErrorMessage(), Is.EqualTo(expectedMessage));
    }

    [Test]
    public void SearchAndAddProduct_UpdatesCart()
    {
        LoginSuccessfully();

        InventoryPage.Search("coffee");
        Assert.That(InventoryPage.GetVisibleProducts(), Has.Count.EqualTo(1));

        InventoryPage.AddProductToCart("Coffee Maker");
        Assert.That(InventoryPage.GetCartCount(), Is.EqualTo("1"));
    }

    [TestCase("", "buyer@example.test", "Name is required.")]
    [TestCase("Sam Buyer", "", "A valid email address is required.")]
    [TestCase("Sam Buyer", "not-an-email", "A valid email address is required.")]
    public void Checkout_InvalidCustomerDetails_ShowsValidationMessage(
        string name,
        string email,
        string expectedMessage)
    {
        LoginSuccessfully();
        InventoryPage.AddProductToCart("Coffee Maker");
        InventoryPage.OpenCheckout();

        InventoryPage.SubmitCheckout(name, email);

        Assert.That(InventoryPage.GetCheckoutError(), Is.EqualTo(expectedMessage));
    }

    [Test]
    public void Checkout_WithoutItems_ShowsCartValidationMessage()
    {
        LoginSuccessfully();
        InventoryPage.OpenCheckout();

        InventoryPage.SubmitCheckout("Sam Buyer", "buyer@example.test");

        Assert.That(InventoryPage.GetCheckoutError(), Is.EqualTo("Add at least one item to your cart."));
    }

    [Test]
    public void Checkout_WithValidDetails_ConfirmsOrder()
    {
        LoginSuccessfully();
        InventoryPage.AddProductToCart("Coffee Maker");
        InventoryPage.OpenCheckout();

        InventoryPage.SubmitCheckout("Sam Buyer", "buyer@example.test");

        Assert.That(InventoryPage.GetOrderConfirmation(), Is.EqualTo("Order placed successfully."));
    }
}
