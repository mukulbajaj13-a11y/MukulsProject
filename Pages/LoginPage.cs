using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace MukulsProject.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        // Locators
        private ILocator UserNameInput => _page.GetByPlaceholder("Username");
        private ILocator PasswordInput => _page.GetByPlaceholder("Password");
        private ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        private ILocator ErrorMessage => _page.Locator("[data-test='error']");

        public LoginPage(IPage page)=>_page = page;
       

        // Actions
        public async Task GotoAsync()
        {
            await _page.GotoAsync("https://www.saucedemo.com/");
        }
        public async Task LoginAsync(string username, string password)
        {
            await UserNameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return (await ErrorMessage.InnerTextAsync()).Trim();
        }

        public string GetCurrentUrl()
        {
            return _page.Url;
        }
    }
}
