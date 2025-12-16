using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class Auth_tests : BaseTest
    {
        [Test]
        public void Test01_Registration_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Register");

            string uniqueEmail = "testuser" + DateTime.Now.Ticks + "@test.com";

            driver.FindElement(By.Id("FirstName")).SendKeys("Test");

            driver.FindElement(By.Id("LastName")).SendKeys("User");

            driver.FindElement(By.Id("Age")).SendKeys("25");

            driver.FindElement(By.Id("Email")).SendKeys(uniqueEmail);

            driver.FindElement(By.Id("PhoneNumber")).SendKeys("+380991234567");

            driver.FindElement(By.Id("Password")).SendKeys("Password123!");

            driver.FindElement(By.Id("ConfirmPassword")).SendKeys("Password123!");

            Thread.Sleep(1000);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(2000);

            var actualProfileText = driver.FindElement(By.XPath("//a[contains(@href, '/Account/Profile')]")).Text;

            Assert.That(actualProfileText, Does.Contain(uniqueEmail));
        }

        [Test]
        public void Test02_Registration_Validation_EmptyFields()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Register");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            var emailError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Email']")).Text;

            Assert.That(emailError, Is.Not.Empty);

            var passError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Password']")).Text;

            Assert.That(passError, Is.Not.Empty);
        }

        [Test]
        public void Test03_Registration_InvalidData()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Register");

            driver.FindElement(By.Id("FirstName")).SendKeys("Bad");
            
            driver.FindElement(By.Id("LastName")).SendKeys("Data");

            driver.FindElement(By.Id("Age")).SendKeys("10");

            driver.FindElement(By.Id("PhoneNumber")).SendKeys("0991234567");

            driver.FindElement(By.Id("Email")).SendKeys("invalid-email-text");

            driver.FindElement(By.Id("Password")).SendKeys("Password123!");
            
            driver.FindElement(By.Id("ConfirmPassword")).SendKeys("Password999!");

            Thread.Sleep(1000);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            var ageError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Age']")).Text;
            Assert.That(ageError, Is.EqualTo("Вік має бути в межах від 18 до 120 років"));

            var emailError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Email']")).Text;
            Assert.That(emailError, Is.EqualTo("Невірний формат email адреси"));

            var phoneError = driver.FindElement(By.CssSelector("span[data-valmsg-for='PhoneNumber']")).Text;
            Assert.That(phoneError, Is.EqualTo("Телефон має бути в форматі +380XXXXXXXXX"));

            var confirmError = driver.FindElement(By.CssSelector("span[data-valmsg-for='ConfirmPassword']")).Text;
            Assert.That(confirmError, Is.EqualTo("Паролі не співпадають"));
        }

        [Test]
        public void Test04_Login_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");

            string targetEmail = "admin@hotel.com";

            driver.FindElement(By.Id("Email")).Clear();
            driver.FindElement(By.Id("Email")).SendKeys(targetEmail);

            driver.FindElement(By.Id("Password")).Clear();
            driver.FindElement(By.Id("Password")).SendKeys("Admin123!");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Not.Contain("Login"));

            var profileLink = driver.FindElement(By.XPath("//a[contains(@href, '/Account/Profile')]"));

            Assert.That(profileLink.Text, Does.Contain(targetEmail));
        }

        [Test]
        public void Test05_Login_InvalidPassword()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");

            driver.FindElement(By.Id("Email")).SendKeys("admin@hotel.com");

            driver.FindElement(By.Id("Password")).SendKeys("WrongPass123");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Login"));

            var errorSummary = driver.FindElement(By.CssSelector(".text-danger.small.mb-3, .validation-summary-errors"));

            Assert.That(errorSummary.Text, Does.Contain("Невірний логін або пароль"));
        }

        [Test]
        public void Test06_ShowPassword_ToggleVisibility()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");

            var passwordField = driver.FindElement(By.Id("Password"));

            passwordField.SendKeys("Secret123!");

            string initialType = passwordField.GetAttribute("type");

            Assert.That(initialType, Is.EqualTo("password"));

            var toggleButton = driver.FindElement(By.CssSelector(".btn-toggle-password"));
            toggleButton.Click();

            Thread.Sleep(1000);

            string toggledType = passwordField.GetAttribute("type");

            Assert.That(toggledType, Is.EqualTo("text"));

            toggleButton.Click();
            Thread.Sleep(1000);

            Assert.That(passwordField.GetAttribute("type"), Is.EqualTo("password"));
        }
    }
}
