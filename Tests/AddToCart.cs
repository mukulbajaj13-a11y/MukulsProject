using Microsoft.Playwright;
using MukulsProject.Base;
using MukulsProject.Pages;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Tests
{
    [TestFixture]
   internal class AddToCart:GlobalSetup
    {

        [Test]
        public async Task ValidLogin()
        {
            var Login = new LoginPage(Page);
            await Login.GotoAsync();
            await Login.LoginAsync("standard_user", "secret_sauce");
            string currentUrl = Login.GetCurrentUrl();
            Assert.AreEqual("https://www.saucedemo.com/inventory.html", currentUrl);
        }
        [Test]
        public async Task InvalidLogin_ShowsErrorMessage()
        {
            var loginPage = new LoginPage(Page);

            await loginPage.GotoAsync();
            await loginPage.LoginAsync("wrongUser", "wrongPass");

            var error = await loginPage.GetErrorMessageAsync();

            Assert.That(error, Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
        }
        [Test]
        public async Task ProductAppearsInCart()
        {
            var Login = new LoginPage(Page);
            await Login.GotoAsync();
            await Login.LoginAsync("standard_user", "secret_sauce");
            var InvPage = new InventoryPage(Page);
            await InvPage.AddItem("Sauce Labs Backpack");
            int ItemCount = await InvPage.CartCount();
            Assert.AreEqual(1, ItemCount);
        }
    }
}
