using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MukulsProject.Base
{
    public class GlobalSetup
    {
        protected IPlaywright Playwright;
        protected IBrowser Browser;
        protected IPage Page;

        [OneTimeSetUp]
        public async Task OneTimeSetup()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false ,
                SlowMo  = 500,
            });
        }

        [SetUp]
        public async Task Setup()
        {
            var context = await Browser.NewContextAsync();
            Page = await context.NewPageAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            if (outcome == TestStatus.Failed && Page != null)
            {
                try
                {
                    var testName = TestContext.CurrentContext.Test.Name;
                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                    var screenshotsDir = Path.Combine(
                        TestContext.CurrentContext.WorkDirectory,
                        "Screenshots");

                    Directory.CreateDirectory(screenshotsDir);

                    var fileName = $"{testName}_{timestamp}.png";
                    var fullPath = Path.Combine(screenshotsDir, fileName);

                    await Page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = fullPath,
                        FullPage = true
                    });

                    TestContext.WriteLine($"[Screenshot on failure] {fullPath}");
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Failed to capture screenshot: {ex.Message}");
                }
            }

            await Page.Context.CloseAsync();
        }

        [OneTimeTearDown]
        public async Task OneTimeTeardown()
        {
            await Browser.CloseAsync();
            Playwright.Dispose();
        }
}
}
