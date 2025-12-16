using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class AdminServicesTests : BaseTest
    {
        private const string AdminEmail = "admin@hotel.com";
        private const string AdminPassword = "Admin123!";

        private static string ServiceName = "AutoService";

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

        private void NavigateToServices()
        {
            driver.FindElement(By.XPath("//a[contains(., 'Адмін')]")).Click();
            Thread.Sleep(500);

            driver.FindElement(By.CssSelector("a[href='/Services']")).Click();
            Thread.Sleep(1000);
        }

        [Test]
        public void Test17_Admin_NavigateToServices()
        {
            PerformAdminLogin();
            NavigateToServices();

            var pageHeader = driver.FindElement(By.TagName("h1")).Text;
            Assert.That(pageHeader, Does.Contain("Додаткові послуги"));
        }

        [Test]
        public void Test18_Admin_CreateService()
        {
            PerformAdminLogin();
            NavigateToServices();

            driver.FindElement(By.CssSelector("a[href='/Services/Create']")).Click();
            Thread.Sleep(1000);

            var formHeader = driver.FindElement(By.TagName("h5")).Text;
            Assert.That(formHeader, Does.Contain("Нова послуга"));

            driver.FindElement(By.Id("Name")).SendKeys(ServiceName);
            driver.FindElement(By.Id("Price")).SendKeys("100");

            try { driver.FindElement(By.Id("Description")).SendKeys("Test Description"); } catch { }

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Services"));
            Assert.That(driver.Url, Does.Not.Contain("Create"));

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Displayed, Is.True);

            Assert.That(successAlert.Text, Does.Contain("Послугу успішно створено!"));
        }

        [Test]
        public void Test19_Validation_CreateService_NegativePrice()
        {
            PerformAdminLogin();
            NavigateToServices();

            driver.FindElement(By.CssSelector("a[href='/Services/Create']")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.Id("Name")).SendKeys("Invalid Price Service");

            var priceField = driver.FindElement(By.Id("Price"));
            priceField.SendKeys("-50");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(500);

            Assert.That(driver.Url, Does.Contain("Create"));

            try
            {
                var errorSpan = driver.FindElement(By.CssSelector("span[data-valmsg-for='Price']"));

                Assert.That(errorSpan.Text, Is.Not.Empty);

                string expectedError = "Ціна не може бути меншою за 0";
                Assert.That(errorSpan.Text, Does.Contain(expectedError));
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Елемент відображення помилки не знайдено.");
            }
        }

        [Test]
        public void Test20_Admin_EditService()
        {
            PerformAdminLogin();
            NavigateToServices();

            var rows = driver.FindElements(By.XPath($"//tr[.//td[normalize-space() = '{ServiceName}']]"));

            if (rows.Count == 0)
            {
                Assert.Fail($"Рядок з послугою '{ServiceName}' не знайдено.");
            }

            var targetRow = rows[0];

            try
            {
                var editButton = targetRow.FindElement(By.XPath(".//a[@title='Редагувати']"));
                editButton.Click();
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Рядок знайдено, але кнопку 'Редагувати' в ньому не знайдено.");
            }

            Thread.Sleep(1000);

            var priceField = driver.FindElement(By.Id("Price"));
            priceField.Clear();
            priceField.SendKeys("999");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Services"));
            Assert.That(driver.Url, Does.Not.Contain("Edit"));

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Displayed, Is.True);
            Assert.That(successAlert.Text, Does.Contain("Послугу оновлено!"));
        }

        [Test]
        public void Test21_Validation_EditService_NegativePrice()
        {
            PerformAdminLogin();
            NavigateToServices();

            var rows = driver.FindElements(By.XPath($"//tr[.//td[normalize-space() = '{ServiceName}']]"));

            if (rows.Count == 0) Assert.Ignore($"Сервіс '{ServiceName}' не знайдено для тесту валідації.");

            var targetRow = rows[0];

            targetRow.FindElement(By.XPath(".//a[@title='Редагувати']")).Click();
            Thread.Sleep(1000);

            var priceField = driver.FindElement(By.Id("Price"));
            priceField.Clear();
            priceField.SendKeys("-100");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(500);

            Assert.That(driver.Url, Does.Contain("Edit"));

            try
            {
                var errorSpan = driver.FindElement(By.CssSelector("span[data-valmsg-for='Price']"));

                Assert.That(errorSpan.Displayed, Is.True);
                Assert.That(errorSpan.Text, Does.Contain("Ціна не може бути меншою за 0"));
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Помилка валідації ціни не знайдена.");
            }
        }

        [Test]
        public void Test22_Admin_DeleteService()
        {
            PerformAdminLogin();
            NavigateToServices();

            var rows = driver.FindElements(By.XPath($"//tr[.//td[normalize-space() = '{ServiceName}']]"));

            if (rows.Count == 0) Assert.Fail($"Сервіс '{ServiceName}' не знайдено для видалення.");

            var targetRow = rows[0];

            try
            {
                var deleteBtn = targetRow.FindElement(By.XPath(".//button[@title='Видалити']"));
                deleteBtn.Click();
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Кнопка видалення не знайдена в рядку.");
            }

            Thread.Sleep(2000);

            try
            {
                var confirmDeleteBtn = driver.FindElement(By.XPath("//button[contains(., 'Так, видалити')]"));

                confirmDeleteBtn.Click();
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Модальне вікно не відкрилося або кнопку 'Так, видалити' не знайдено.");
            }

            Thread.Sleep(1000);

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Displayed, Is.True, "Алерт про успіх не з'явився");
            Assert.That(successAlert.Text, Does.Contain("Послугу успішно видалено!"));
        }
    }
}
