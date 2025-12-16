using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class AdminBookingTests : BaseTest
    {
        private const string AdminEmail = "admin@hotel.com";
        private const string AdminPassword = "Admin123!";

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

        private void NavigateToBookings()
        {
            driver.FindElement(By.XPath("//a[contains(., 'Адмін')]")).Click();
            Thread.Sleep(500);

            driver.FindElement(By.CssSelector("a[href='/Bookings']")).Click();
            Thread.Sleep(1000);
        }

        [Test]
        public void Test35_Admin_SearchBooking_ByEmail()
        {
            PerformAdminLogin();
            NavigateToBookings();

            var rows = driver.FindElements(By.CssSelector("table tbody tr"));
            if (rows.Count == 0)
            {
                Assert.Ignore("Таблиця бронювань пуста. Тест пошуку пропущено.");
                return;
            }

            var targetEmailElement = rows[0].FindElement(By.CssSelector("td:nth-child(2) small.text-muted"));
            string emailToSearch = targetEmailElement.Text.Trim();

            var searchInput = driver.FindElement(By.Name("searchEmail"));
            searchInput.Clear();
            searchInput.SendKeys(emailToSearch);

            driver.FindElement(By.XPath("//button[contains(text(), 'Знайти')]")).Click();
            Thread.Sleep(1000);

            var resultRows = driver.FindElements(By.CssSelector("table tbody tr"));
            Assert.That(resultRows.Count, Is.GreaterThan(0));

            var foundEmail = resultRows[0].FindElement(By.CssSelector("td:nth-child(2)")).Text;
            Assert.That(foundEmail, Does.Contain(emailToSearch));
        }

        [Test]
        public void Test36_Admin_CreateBooking_ForGuest()
        {
            PerformAdminLogin();
            NavigateToBookings();
            driver.FindElement(By.CssSelector("a[href*='/Bookings/Create']")).Click();
            Thread.Sleep(1000);

            Random rnd = new Random();

            var guestSelectElem = driver.FindElement(By.Id("GuestId"));
            var guestSelect = new SelectElement(guestSelectElem);

            int guestCount = guestSelect.Options.Count;

            if (guestCount <= 1)
            {
                Assert.Ignore("Немає гостей у списку. Створіть гостей перед тестом.");
            }

            int randomGuestIndex = rnd.Next(1, guestCount);
            guestSelect.SelectByIndex(randomGuestIndex);

            var roomSelectElem = driver.FindElement(By.Id("RoomId"));
            var roomSelect = new SelectElement(roomSelectElem);

            int roomCount = roomSelect.Options.Count;

            if (roomCount <= 1)
            {
                Assert.Ignore("Немає вільних кімнат у списку.");
            }

            int randomRoomIndex = rnd.Next(1, roomCount);
            roomSelect.SelectByIndex(randomRoomIndex);

            int daysUntilCheckIn = rnd.Next(1, 30);

            int stayDuration = rnd.Next(1, 14);

            string checkIn = DateTime.Now.AddDays(daysUntilCheckIn).ToString("yyyy-MM-dd");
            string checkOut = DateTime.Now.AddDays(daysUntilCheckIn + stayDuration).ToString("yyyy-MM-dd");

            var checkInInput = driver.FindElement(By.Id("CheckInDate"));
            var checkOutInput = driver.FindElement(By.Id("CheckOutDate"));

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].value = arguments[1];", checkInInput, checkIn);
            js.ExecuteScript("arguments[0].value = arguments[1];", checkOutInput, checkOut);

            var services = driver.FindElements(By.Name("ServiceIds"));
            if (services.Count > 0)
            {
                if (rnd.Next(0, 2) == 1 && !services[0].Selected)
                {
                    services[0].Click();
                }
            }

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Not.Contain("/Bookings/Create"));

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));

            Assert.That(successAlert.Text, Does.Contain("Бронювання успішно створено!"));
        }
    }
}
