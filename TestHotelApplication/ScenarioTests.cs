using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class ScenarioTests : BaseTest
    {
        [Test]
        public void Scenario01_FullUserJourney_FromGuestToRegistered()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/");
            Thread.Sleep(1000);

            driver.FindElement(By.Id("roomsDropdown")).Click();
            Thread.Sleep(500);

            driver.FindElement(By.LinkText("Всі категорії")).Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Catalog"), "Не вдалося перейти в каталог через меню");

            var detailsButtons = driver.FindElements(By.CssSelector("a[href*='/Home/Details']"));

            if (detailsButtons.Count == 0)
            {
                Assert.Ignore("Тест зупинено: у каталозі немає номерів.");
            }

            detailsButtons[0].Click();
            Thread.Sleep(1000);

            var loginToBookBtn = driver.FindElement(By.XPath("//a[contains(., 'Увійдіть для бронювання')]"));

            loginToBookBtn.Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("/Account/Login"));

            var registerLink = driver.FindElement(By.CssSelector("a[href*='Register']"));
            registerLink.Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Register"));

            string uniqueEmail = "scenariouser" + DateTime.Now.Ticks + "@test.com";
            string password = "Password123!";

            driver.FindElement(By.Id("FirstName")).SendKeys("Scenario");
            driver.FindElement(By.Id("LastName")).SendKeys("Test");
            driver.FindElement(By.Id("Age")).SendKeys("30");
            driver.FindElement(By.Id("Email")).SendKeys(uniqueEmail);
            driver.FindElement(By.Id("PhoneNumber")).SendKeys("+380999999999");

            driver.FindElement(By.Id("Password")).SendKeys(password);
            driver.FindElement(By.Id("ConfirmPassword")).SendKeys(password);

            Thread.Sleep(1000);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(2000);

            try
            {
                var profileLink = driver.FindElement(By.XPath("//a[contains(@href, '/Account/Profile')]"));

                Assert.That(profileLink.Text, Does.Contain(uniqueEmail));
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Реєстрація не вдалася або не відбувся автоматичний вхід (не знайдено посилання на профіль)");
            }
        }
    }
}
