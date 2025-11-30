using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Pages
{
    internal class InventoryPage
    {
        public readonly IPage _page;
        public InventoryPage(IPage page) => _page = page;
        private ILocator _Items => _page.Locator(".inventory_item_name");

        private ILocator _Cart => _page.Locator(".shopping_cart_link");
        public ILocator _CartBag => _page.Locator(".shopping_cart_badge");
        public ILocator _ItemPrice => _page.Locator(".inventory_item_price");


        private ILocator _AddToCartbtn => _page.Locator(".btn.btn_primary.btn_small.btn_inventory");
        private ILocator _Removebtn => _page.Locator(".btn.btn_secondary.btn_small.btn_inventorys");

        public async Task AddItem(string item)
        {
            int ItemCounts = await _Items.CountAsync();
            for (int i = 0; i < ItemCounts; i++)
            {
                string itemName = await _Items.Nth(i).InnerTextAsync();
                if (itemName == item)
                {
                    await _AddToCartbtn.Nth(i).ClickAsync();
                }
            }
        }
        public async Task<int> CartCount()
        {

            int count = int.Parse(await _CartBag.InnerTextAsync());
            return count;
        }
        public async Task GoTOCart()
        {
            await _Cart.ClickAsync();

        }
    }
}
