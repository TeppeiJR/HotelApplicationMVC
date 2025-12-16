using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class AdminGuestsTests : BaseTest
    {

        private const string AdminEmail = "admin@hotel.com";
        private const string AdminPassword = "Admin123!";

        private const string SharedGuestEmail = "test_guest_selenium@test.com";

        private void PerformAdminLogin()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");

            driver.FindElement(By.Id("Email")).Clear();
            driver.FindElement(By.Id("Email")).SendKeys(AdminEmail);

            driver.FindElement(By.Id("Password")).Clear();
            driver.FindElement(By.Id("Password")).SendKeys(AdminPassword);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);
        }

        private void NavigateToGuests()
        {
            driver.FindElement(By.XPath("//a[contains(., 'Адмін')]")).Click();
            Thread.Sleep(500);

            driver.FindElement(By.CssSelector("a[href='/Guests']")).Click();
            Thread.Sleep(1000);
        }

       
        [Test]
        public void Test30_Guest_Create_HappyPath()
        {
            PerformAdminLogin();
            NavigateToGuests();
            driver.FindElement(By.CssSelector("a[href*='/Guests/Create']")).Click();

            driver.FindElement(By.Id("FirstName")).SendKeys("Selenium");
            driver.FindElement(By.Id("LastName")).SendKeys("Bot");

            driver.FindElement(By.Id("Age")).SendKeys("25");

            driver.FindElement(By.Id("Email")).SendKeys(SharedGuestEmail);

            driver.FindElement(By.Id("Phone")).SendKeys("+380501112233");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            var guestRow = driver.FindElements(By.XPath($"//td[contains(text(), '{SharedGuestEmail}')]"));

            var mailLink = driver.FindElements(By.CssSelector($"a[href='mailto:{SharedGuestEmail}']"));

            Assert.That(mailLink.Count, Is.GreaterThan(0));
        }

        [Test]
        public void Test31_Guest_Search()
        {
            PerformAdminLogin();
            NavigateToGuests();

            var searchInput = driver.FindElement(By.Name("searchEmail"));
            searchInput.Clear();
            searchInput.SendKeys(SharedGuestEmail);

            driver.FindElement(By.XPath("//button[contains(text(), 'Знайти')]")).Click();
            Thread.Sleep(1000);

            var rows = driver.FindElements(By.CssSelector("table tbody tr"));
            var firstRowText = rows[0].Text;

            Assert.That(firstRowText, Does.Contain(SharedGuestEmail));
        }

        [Test]
        public void Test32_Guest_Edit()
        {
            PerformAdminLogin();
            NavigateToGuests();

            var editBtn = driver.FindElement(By.XPath($"//tr[.//a[contains(@href, 'mailto:{SharedGuestEmail}')]]//a[contains(@class, 'btn-outline-warning')]"));
            editBtn.Click();
            Thread.Sleep(1000);

            var nameInput = driver.FindElement(By.Id("FirstName"));
            nameInput.Clear();
            nameInput.SendKeys("UpdatedBot");

            var ageInput = driver.FindElement(By.Id("Age"));
            ageInput.Clear();
            ageInput.SendKeys("30");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            var updatedRow = driver.FindElement(By.XPath($"//tr[.//a[contains(@href, 'mailto:{SharedGuestEmail}')]]"));
            Assert.That(updatedRow.Text, Does.Contain("UpdatedBot"));
        }

        [Test]
        public void Test33_Guest_Details_Modal()
        {
            PerformAdminLogin();
            NavigateToGuests();

            var detailsBtn = driver.FindElement(By.XPath($"//tr[.//a[contains(@href, 'mailto:{SharedGuestEmail}')]]//button[contains(@class, 'btn-details')]"));
            detailsBtn.Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var modal = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("detailsModal")));

            wait.Until(d => modal.Text.Contains("UpdatedBot"));

            var modalText = modal.Text;
            Assert.That(modalText, Does.Contain("Картка гостя"));
            Assert.That(modalText, Does.Contain(SharedGuestEmail));

            modal.FindElement(By.CssSelector(".btn-close")).Click();
            Thread.Sleep(500); 
        }

        [Test]
        public void Test34_Guest_Delete()
        {
            PerformAdminLogin();
            NavigateToGuests();

            var deleteBtn = driver.FindElement(By.XPath($"//tr[.//a[contains(@href, 'mailto:{SharedGuestEmail}')]]//button[contains(@class, 'btn-delete')]"));
            deleteBtn.Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var modal = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("deleteModal")));

            wait.Until(d => modal.Text.Contains("Ви збираєтесь назавжди"));

            var confirmBtn = modal.FindElement(By.CssSelector("button[type='submit'].btn-danger"));
            confirmBtn.Click();

            Thread.Sleep(1000); 

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Text, Does.Contain("Гостя успішно видалено!"));
        }
    }
}
