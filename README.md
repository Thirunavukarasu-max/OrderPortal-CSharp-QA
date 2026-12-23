[![OrderPortal C# QA CI](https://github.com/Thirunavukarasu-max/OrderPortal-CSharp-QA/actions/workflows/dotnet-tests.yml/badge.svg)](https://github.com/Thirunavukarasu-max/OrderPortal-CSharp-QA/actions/workflows/dotnet-tests.yml)
# Order Portal UI Automation

A self-contained .NET 10 UI automation sample using Selenium WebDriver 4, NUnit, and the Page Object Model. The test target is the local e-commerce portal in `TestApp/`; no external application or network access is needed while tests run.

## Requirements

- .NET 10 SDK
- Google Chrome installed
- Network access on the first restore if the NuGet packages are not already cached

Selenium Manager locates a compatible ChromeDriver. If the driver is not already available locally, Selenium Manager may need network access to obtain it. The application itself always runs locally.

## Run tests

From the project directory:

```powershell
dotnet restore
dotnet test
```

By default, Chrome runs headless. To run with a visible browser:

```powershell
$env:HEADLESS = "false"
dotnet test
Remove-Item Env:HEADLESS
```

The suite covers valid and invalid sign-in, product search, cart updates, checkout with missing or malformed customer details, an empty cart, and a successful order. Screenshots from failed tests are saved under `Screenshots/` in the test working directory and attached to NUnit results.

## Demo credentials

- Username: `standard_user`
- Password: `secret_sauce`
