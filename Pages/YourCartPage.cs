using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Pages
{
    internal class YourCartPage
    {
        public readonly IPage _page;
        public YourCartPage(IPage page) => _page = page;
        private ILocator _CheckoutBtn => _page.Locator("#checkout");

        public async Task ClickOnCheckout() { 
        await _CheckoutBtn.ClickAsync();
        }

    }
}
