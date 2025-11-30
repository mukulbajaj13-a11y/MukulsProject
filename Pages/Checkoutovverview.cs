using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Pages
{
    internal class Checkoutovverview
    {
        private IPage _page;

        private ILocator _FinishBtn => _page.Locator("#finish");
        public Checkoutovverview(IPage page)=>_page = page;

        public async Task ClickFinish() {
            await _FinishBtn.ClickAsync();
        }
        
    }
}
