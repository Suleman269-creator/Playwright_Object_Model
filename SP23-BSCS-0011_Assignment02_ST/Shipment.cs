using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Playwright_Page_Object_Model;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ST_Lab_POM
{
    public class Shipment
    {
        private readonly string dataFilePath = Path.Combine(AppContext.BaseDirectory, "data.json");

        private readonly IPage _page;
        private readonly ILocator _firstName;
        private readonly ILocator _lastName;
        private readonly ILocator _zipcode;
        private readonly ILocator _continueButton;
        private readonly ILocator _finishButton;

        public Shipment(IPage page)
        {
            _page = page;
            _firstName = _page.Locator("#" + LocatorClass.FirstName);
            _lastName = _page.Locator("#" + LocatorClass.LastName);
            _zipcode = _page.Locator("#" + LocatorClass.Zipcode);
            _continueButton = _page.Locator("#" + LocatorClass.ContinueButton);
            _finishButton = _page.Locator("#" + LocatorClass.FinishButton);
        }

        private JObject ReadData() => JObject.Parse(File.ReadAllText(dataFilePath));

        public async Task FillShipmentDetails()
        {
            var jsonData = ReadData();
            string firstName = jsonData["firstname"].ToString();
            string lastName = jsonData["lastname"].ToString();
            string zipcode = jsonData["zipcode"].ToString();
            string orderNumber = jsonData["orderNumber"].ToString();

            await _firstName.FillAsync(firstName);
            await _lastName.FillAsync(lastName);
            await _zipcode.FillAsync(zipcode);
            await _continueButton.ClickAsync();

            // Overview page shows the payment info
            Assert.That(await _page.GetByText(orderNumber).IsVisibleAsync(), Is.True);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ShipmentDetails.png",
                FullPage = true
            });
        }

        public async Task FinishOrder()
        {
            var jsonData = ReadData();
            string confirmationText = jsonData["orderconfirmationtext"].ToString();

            await _finishButton.ClickAsync();

            Assert.That(await _page.InnerTextAsync(LocatorClass.OrderConfirmation),
                        Is.EqualTo(confirmationText));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "OrderConfirmation.png",
                FullPage = true
            });
        }
    }
}
