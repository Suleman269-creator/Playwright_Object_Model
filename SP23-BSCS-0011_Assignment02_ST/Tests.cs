using Microsoft.Playwright;
using NUnit.Framework;
using ST_Lab_POM;
using System.Threading.Tasks;

namespace playwright_page_object
{
    [TestFixture]
    public class Tests
    {
        IPlaywright playwright;
        IBrowser browser;
        IPage page;

        [SetUp]
        public async Task Setup()
        {
            System.IO.Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            playwright = await Playwright.CreateAsync();
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Channel = "chrome",
                Headless = false,
                SlowMo = 300
            });
            page = await browser.NewPageAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await browser.CloseAsync();
            playwright.Dispose();
        }

        [Test, Order(1)]
        public async Task Test01_ValidLogin()
        {
            var loginPage = new LoginPage(page);
            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();
        }

        [Test, Order(2)]
        public async Task Test02_InvalidLogin()
        {
            var loginPage = new LoginPage(page);
            await loginPage.NavigateToURL();
            await loginPage.InValidLogin();
        }

        [Test, Order(3)]
        public async Task Test03_CompleteOrder()
        {
            var loginPage = new LoginPage(page);
            var productPage = new product(page);
            var shipment = new Shipment(page);

            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();
            await loginPage.VerifyProducts();

            await productPage.AddProducts();
            await productPage.Checkout();

            await shipment.FillShipmentDetails();
            await shipment.FinishOrder();
        }
    }
}
