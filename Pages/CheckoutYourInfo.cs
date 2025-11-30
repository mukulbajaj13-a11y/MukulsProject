using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Pages
{
    internal class CheckoutYourInfo
    {
        public readonly IPage _page;
        private ILocator _EnterFname => _page.Locator("#first-name");
        private ILocator _EnterLname => _page.Locator("#last-name");
        private ILocator _EnterZipcode => _page.Locator("#postal-code");
        private ILocator _ContinueBtn => _page.Locator("#continue");

        public CheckoutYourInfo(IPage page) => _page = page;

        public async Task FillYourInfo(String Fname,String Lname, String Zipcode) {
            await _EnterFname.FillAsync(Fname);
            await _EnterLname.FillAsync(Lname);
            await _EnterZipcode.FillAsync(Zipcode);
        }
        public async Task ClickContinue() {
            await _ContinueBtn.ClickAsync();
        }

    }
}
