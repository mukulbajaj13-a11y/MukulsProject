using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MukulsProject.Base;
using MukulsProject.Pages;
using NUnit.Framework;
using Microsoft.Playwright;


namespace MukulsProject
{
    public class WorkFlow : GlobalSetup
    {
        [Test]
        public async Task WorkFlows()
        {
            LoginPage l1 = new LoginPage(Page);
            await l1.GotoAsync();
            await l1.LoginAsync("standard_user", "secret_sauce");
            InventoryPage InvPage = new InventoryPage(Page);
            await InvPage.AddItem("Sauce Labs Backpack");
            await InvPage.AddItem("Sauce Labs Onesie");
            await InvPage.GoTOCart();
            YourCartPage YourCart = new YourCartPage(Page);
            await YourCart.ClickOnCheckout();
            CheckoutYourInfo info = new CheckoutYourInfo(Page);
            await info.FillYourInfo("Mukul", "Bajaj", "400604");
            await info.ClickContinue();
            Checkoutovverview overview = new Checkoutovverview(Page);
            await overview.ClickFinish();
            CheckoutComplete complete = new CheckoutComplete(Page);
            string msg = await complete.ValidateThankYouMsg();
            Assert.That(msg, Is.EqualTo("Thank you for your order!"));
            await complete.BackToHome();
        }
    }
}
