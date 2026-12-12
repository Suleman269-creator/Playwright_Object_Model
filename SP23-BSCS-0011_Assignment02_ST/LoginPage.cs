using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Playwright_Page_Object_Model;
using System;
using System.IO;
using System.Threading.Tasks;

namespace playwright_page_object
{
    public class LoginPage
    {
        // data.json is copied next to the .dll ("Copy to Output Directory" = "Copy if newer")
        private readonly string dataFilePath = Path.Combine(AppContext.BaseDirectory, "data.json");

        private readonly IPage _page;
        private readonly ILocator _userName;
        private readonly ILocator _password;
        private readonly ILocator _loginButton;

        public LoginPage(IPage page)
        {
            _page = page;
            _userName = _page.Locator("#" + LocatorClass.UserName);
            _password = _page.Locator("#" + LocatorClass.Password);
            _loginButton = _page.Locator("#" + LocatorClass.LoginButton);
        }

        private JObject ReadData() => JObject.Parse(File.ReadAllText(dataFilePath));

        public async Task NavigateToURL()
        {
            var jsonData = ReadData();
            await _page.GotoAsync(jsonData["url"].ToString());
        }

        public async Task ValidLogin()
        {
            var jsonData = ReadData();
            string user = jsonData["username"].ToString();
            string password = jsonData["password"].ToString();
            string productText = jsonData["producttext"].ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(password);
            await _loginButton.ClickAsync();

            Assert.That(await _page.InnerTextAsync(LocatorClass.ExpectedProductText),
                        Is.EqualTo(productText));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "SuccessfulLogin.png",
                FullPage = true
            });
        }

        public async Task InValidLogin()
        {
            var jsonData = ReadData();
            string user = jsonData["username"].ToString();
            string inValidPassword = jsonData["inValidpassword"].ToString();
            string inValidMessage = jsonData["inValidMessage"].ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(inValidPassword);
            await _loginButton.ClickAsync();

            Assert.That(await _page.InnerTextAsync(LocatorClass.ExpectedInvalidMessageText),
                        Is.EqualTo(inValidMessage));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "InvalidLogin.png",
                FullPage = true
            });
        }

        public async Task VerifyProducts()
        {
            var jsonData = ReadData();

            Assert.That(await _page.InnerTextAsync(LocatorClass.ExpectedProductText),
                        Is.EqualTo(jsonData["producttext"].ToString()));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ProductsPage.png",
                FullPage = true
            });
        }
    }
}
