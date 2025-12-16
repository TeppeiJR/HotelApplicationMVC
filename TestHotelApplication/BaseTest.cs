using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TestHotelApplication
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected string BaseUrl = "https://localhost:7163";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}
