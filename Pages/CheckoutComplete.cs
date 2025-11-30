using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Pages
{
    internal class CheckoutComplete
    {
        private IPage _page;

        private ILocator _BackHomeBtn => _page.Locator("#back-to-products");

        private ILocator _ThankYouMsg => _page.Locator("//*[@id=\"checkout_complete_container\"]/h2");

        public CheckoutComplete(IPage page)=>_page = page;

        public async Task BackToHome() {
            await _BackHomeBtn.ClickAsync();
        }

        public async Task<string> ValidateThankYouMsg() {
            return await _ThankYouMsg.InnerTextAsync();
        }
        
    }
}
