using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class RegisteredUserTests : BaseTest
    {
        private const string UserEmail = "zheka@gmail.com";
        private const string UserPassword = "Zheka123456";

        private void PerformLogin()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");

            driver.FindElement(By.Id("Email")).Clear();
            driver.FindElement(By.Id("Email")).SendKeys(UserEmail);

            driver.FindElement(By.Id("Password")).Clear();
            driver.FindElement(By.Id("Password")).SendKeys(UserPassword);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);
        }

        private void SetDateWithJs(IWebElement element, string dateValue)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('change'));", element, dateValue);
        }

        

        [Test]
        public void Test12_BookRoom_AsRegisteredUser()
        {
            PerformLogin();

            driver.Navigate().GoToUrl(BaseUrl + "/Home/Catalog");
            Thread.Sleep(1000);

            var detailsButtons = driver.FindElements(By.CssSelector("a[href*='/Home/Details']"));
            if (detailsButtons.Count == 0) Assert.Ignore("Немає номерів для бронювання");

            Random rnd = new Random();
            int randomIndex = rnd.Next(detailsButtons.Count);

            detailsButtons[randomIndex].Click();
            Thread.Sleep(1000);

            var occupiedButtons = driver.FindElements(By.XPath("//button[contains(., 'Зайнято')]"));

            if (occupiedButtons.Count > 0)
            {
                Assert.Ignore("Випала кімната зі статусом 'Зайнято'. Запустіть тест ще раз.");
                return;
            }

            var bookButtons = driver.FindElements(By.XPath("//a[contains(., 'Забронювати') or contains(@href, 'BookRoom')]"));

            if (bookButtons.Count == 0)
            {
                Assert.Fail("Не знайдено ні кнопки 'Забронювати', ні кнопки 'Зайнято'. Перевірте верстку.");
            }

            bookButtons[0].Click();
            Thread.Sleep(1000);

            var headerExists = driver.FindElements(By.XPath("//*[contains(text(), 'Бронювання номера')]")).Count > 0;
            Assert.That(headerExists, Is.True);

            int daysOffset = rnd.Next(20, 80);

            string checkIn = DateTime.Now.AddDays(daysOffset).ToString("yyyy-MM-dd");
            string checkOut = DateTime.Now.AddDays(daysOffset + 4).ToString("yyyy-MM-dd");

            var dateInputs = driver.FindElements(By.CssSelector("input[type='date']"));
            if (dateInputs.Count >= 2)
            {
                SetDateWithJs(dateInputs[0], checkIn);
                SetDateWithJs(dateInputs[1], checkOut);
            }
            else
            {
                Assert.Fail("Не знайдено полів дати");
            }

            try
            {
                var wifiCheckbox = driver.FindElement(By.Id("srv_4"));
                if (!wifiCheckbox.Selected) wifiCheckbox.Click();

                var spaCheckbox = driver.FindElement(By.Id("srv_6"));
                if (!spaCheckbox.Selected) spaCheckbox.Click();
            }
            catch (NoSuchElementException)
            {
                Assert.Warn("Додаткові послуги (srv_4 або srv_6) не знайдені на сторінці.");
            }

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Profile"));

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));
            Assert.That(successAlert.Displayed, Is.True);
            Assert.That(successAlert.Text, Does.Contain("успішно заброньовано"));
        }

        [Test]
        public void Test13_BookingConflict_Error()
        {
            PerformLogin();

            Random rnd = new Random();
            int startDay = rnd.Next(50, 150);
            string checkIn = DateTime.Now.AddDays(startDay).ToString("yyyy-MM-dd");
            string checkOut = DateTime.Now.AddDays(startDay + 3).ToString("yyyy-MM-dd");

            driver.Navigate().GoToUrl(BaseUrl + "/Home/Catalog");
            Thread.Sleep(1000);

            var detailsButtons = driver.FindElements(By.CssSelector("a[href*='/Home/Details']"));
            if (detailsButtons.Count == 0) Assert.Ignore("Немає номерів у каталозі.");

            int randomIndex = rnd.Next(detailsButtons.Count);

            string targetRoomUrl = detailsButtons[randomIndex].GetAttribute("href");

            detailsButtons[randomIndex].Click();
            Thread.Sleep(1000);

            var occupiedButtons = driver.FindElements(By.XPath("//button[contains(., 'Зайнято')]"));
            if (occupiedButtons.Count > 0)
            {
                Assert.Ignore("Випадкова кімната виявилася зайнятою (кнопка 'Зайнято'). Перезапустіть тест.");
                return;
            }

            var bookButtons = driver.FindElements(By.XPath("//a[contains(., 'Забронювати') or contains(@href, 'BookRoom')]"));
            if (bookButtons.Count == 0)
            {
                Assert.Fail("Не знайдено кнопку бронювання, хоча кімната не позначена як зайнята.");
            }

            bookButtons[0].Click();
            Thread.Sleep(1000);

            var dateInputs = driver.FindElements(By.CssSelector("input[type='date']"));
            if (dateInputs.Count < 2) Assert.Fail("Поля дати не знайдено.");

            SetDateWithJs(dateInputs[0], checkIn);
            SetDateWithJs(dateInputs[1], checkOut);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000); 

            Assert.That(driver.Url, Does.Contain("Profile"));

            driver.Navigate().GoToUrl(targetRoomUrl);
            Thread.Sleep(1000);

            var repeatBookButtons = driver.FindElements(By.XPath("//a[contains(., 'Забронювати') or contains(@href, 'BookRoom')]"));

            repeatBookButtons[0].Click();
            Thread.Sleep(1000);

            var dateInputs2 = driver.FindElements(By.CssSelector("input[type='date']"));
            SetDateWithJs(dateInputs2[0], checkIn);
            SetDateWithJs(dateInputs2[1], checkOut);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Not.Contain("Profile"));

            try
            {
                var errorAlert = driver.FindElement(By.CssSelector(".alert.alert-danger"));

                Assert.That(errorAlert.Displayed, Is.True);

                string expectedError = "На жаль, на вибрані дати цей номер вже зайнятий";
                Assert.That(errorAlert.Text, Does.Contain(expectedError));
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Не знайдено блок з помилкою (.alert-danger).");
            }
        }

        [Test]
        public void Test14_EditProfile()
        {
            PerformLogin();

            driver.Navigate().GoToUrl(BaseUrl + "/Account/Profile");
            Thread.Sleep(1000);

            var phoneInput = driver.FindElement(By.Id("PhoneNumber")); 

            string newPhone = "+38099" + new Random().Next(1000000, 9999999);
            phoneInput.Clear();
            phoneInput.SendKeys(newPhone);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));
            Assert.That(successAlert.Displayed, Is.True);

            string expectedMessage = "Профіль успішно оновлено!";
            Assert.That(successAlert.Text, Does.Contain(expectedMessage));

            var updatedPhoneInput = driver.FindElement(By.Id("PhoneNumber"));
            Assert.That(updatedPhoneInput.GetAttribute("value"), Is.EqualTo(newPhone));
        }

        [Test]
        public void Test15_Profile_PayBooking()
        {
            PerformLogin();

            driver.Navigate().GoToUrl(BaseUrl + "/Account/Profile");
            Thread.Sleep(1000);

            string pendingRowXPath = "//tr[.//span[contains(text(), 'Очікує')]]";
            var pendingRows = driver.FindElements(By.XPath(pendingRowXPath));

            if (pendingRows.Count == 0)
            {
                Assert.Ignore("У профілі немає бронювань зі статусом 'Очікує'. Тест пропущено.");
            }

            var targetRow = pendingRows[0];

            var payButton = targetRow.FindElement(By.CssSelector("button[title='Оплатити']"));
            payButton.Click();

            try
            {
                IAlert alert = driver.SwitchTo().Alert();
                alert.Accept();
            }
            catch (NoAlertPresentException)
            {
                Assert.Fail("Вікно підтвердження (Alert) не з'явилося.");
            }

            Thread.Sleep(1000);

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Displayed, Is.True);
            Assert.That(successAlert.Text, Does.Contain("успішно оплачено!"));
        }

        [Test]
        public void Test16_Profile_BookingDetails_DownloadReceipt()
        {
            PerformLogin();
            driver.Navigate().GoToUrl(BaseUrl + "/Account/Profile");
            Thread.Sleep(1000);

            var detailsButtons = driver.FindElements(By.CssSelector("a[title='Деталі']"));
            if (detailsButtons.Count == 0) Assert.Ignore("Немає бронювань.");
            detailsButtons[0].Click();
            Thread.Sleep(1000);

            var receiptButton = driver.FindElement(By.XPath("//a[contains(., 'Чек')]"));

            string userPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string downloadsFolder = Path.Combine(userPath, "Downloads");

            var directory = new DirectoryInfo(downloadsFolder);

            receiptButton.Click();

            Thread.Sleep(3000);

            var newestFile = directory.GetFiles()
                                      .OrderByDescending(f => f.LastWriteTime)
                                      .FirstOrDefault();

            Assert.That(newestFile.LastWriteTime, Is.GreaterThan(DateTime.Now.AddSeconds(-15)));

            Assert.That(newestFile.Extension.ToLower(), Is.EqualTo(".txt"));
        }
    }
}
