using Microsoft.Playwright;
using NUnit.Framework;
using Playwright_Page_Object_Model;
using System.Threading.Tasks;

namespace ST_Lab_POM
{
    public class product
    {
        private readonly IPage _page;
        private readonly ILocator _product2;
        private readonly ILocator _product3;
        private readonly ILocator _cartBadge;
        private readonly ILocator _cartLink;
        private readonly ILocator _checkoutButton;

        public product(IPage page)
        {
            _page = page;
            _product2 = _page.Locator("#" + LocatorClass.Product2);
            _product3 = _page.Locator("#" + LocatorClass.Product3);
            _cartBadge = _page.Locator(LocatorClass.CartBadge);
            _cartLink = _page.Locator(LocatorClass.CartLink);
            _checkoutButton = _page.Locator("#" + LocatorClass.CheckoutButton);
        }

        public async Task AddProducts()
        {
            await _product2.ClickAsync();
            await _product3.ClickAsync();

            // 2 products added -> cart badge shows 2
            Assert.That(await _cartBadge.InnerTextAsync(), Is.EqualTo("2"));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ProductsAdded.png",
                FullPage = true
            });
        }

        public async Task Checkout()
        {
            await _cartLink.ClickAsync();
            await _checkoutButton.ClickAsync();

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "CheckoutPage.png",
                FullPage = true
            });
        }
    }
}
