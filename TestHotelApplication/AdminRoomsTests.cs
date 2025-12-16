using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class AdminRoomsTests : BaseTest
    {
        private const string AdminEmail = "admin@hotel.com";
        private const string AdminPassword = "Admin123!";

        private const string ImagePath = @"D:\VisualStudio\HotelMVCPhoto\standart.png";

        private const int SharedRoomNumber = 7777;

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

        private void NavigateToRooms()
        {
            driver.FindElement(By.XPath("//a[contains(., 'Адмін')]")).Click();
            Thread.Sleep(500);
            driver.FindElement(By.CssSelector("a[href='/Rooms']")).Click();
            Thread.Sleep(500);
        }

        [Test]
        public void Test23_Admin_NavigateToRooms()
        {
            PerformAdminLogin();
            NavigateToRooms();

            var pageHeader = driver.FindElement(By.TagName("h1")).Text;
            Assert.That(pageHeader, Does.Contain("Номерний фонд"));
        }

        [Test]
        public void Test24_Validation_CreateRoom()
        {
            PerformAdminLogin();
            NavigateToRooms();
            driver.FindElement(By.CssSelector("a[href='/Rooms/Create']")).Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var roomField = driver.FindElement(By.Id("RoomNumber"));
            roomField.Clear();
            roomField.SendKeys("-1");

            var capacityField = driver.FindElement(By.Id("Capacity"));
            capacityField.Clear();
            capacityField.SendKeys("100");

            var priceField = driver.FindElement(By.Id("PricePerNight"));
            priceField.Clear();
            priceField.SendKeys("-5");

            var roomTypeSelect = new SelectElement(driver.FindElement(By.Id("Type")));
            roomTypeSelect.SelectByIndex(1);

            var statusSelect = new SelectElement(driver.FindElement(By.Id("Status")));
            statusSelect.SelectByIndex(0);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            var numberError = driver.FindElement(By.CssSelector("span[data-valmsg-for='RoomNumber']")).Text;
            Assert.That(numberError, Does.Contain("більше 0").Or.Contain("10000"));

            wait.Until(d => d.FindElement(By.CssSelector("span[data-valmsg-for='Capacity']")).Text.Contains("від 1 до 10"));
            var capacityError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Capacity']")).Text;
            Assert.That(capacityError, Does.Contain("від 1 до 10"));

            wait.Until(d => d.FindElement(By.CssSelector("span[data-valmsg-for='PricePerNight']")).Text.Contains("більшою за 0"));
            var priceError = driver.FindElement(By.CssSelector("span[data-valmsg-for='PricePerNight']")).Text;
            Assert.That(priceError, Does.Contain("більшою за 0"));
        }

        [Test]
        public void Test25_CreateRoom_WithImage()
        {
            PerformAdminLogin();
            NavigateToRooms();
            driver.FindElement(By.CssSelector("a[href='/Rooms/Create']")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.Id("RoomNumber")).SendKeys(SharedRoomNumber.ToString());
            driver.FindElement(By.Id("Capacity")).SendKeys("2");
            driver.FindElement(By.Id("PricePerNight")).SendKeys("1500");
            driver.FindElement(By.Id("Description")).SendKeys("Test Room with Image via Selenium");

            new SelectElement(driver.FindElement(By.Id("Type"))).SelectByIndex(1); 
            new SelectElement(driver.FindElement(By.Id("Status"))).SelectByIndex(1); 

            if (File.Exists(ImagePath))
            {
                driver.FindElement(By.Id("ImageFile")).SendKeys(ImagePath);
            }
            else
            {
                Assert.Warn($"Увага! Файл зображення {ImagePath} не знайдено.");
            }

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            var card = driver.FindElements(By.XPath($"//div[contains(@class, 'room-card')][.//h6[contains(text(), '{SharedRoomNumber}')]]"));

            Assert.That(card.Count, Is.GreaterThan(0));
        }


        [Test]
        public void Test26_Validation_EditRoom()
        {
            PerformAdminLogin();
            NavigateToRooms();

            var cards = driver.FindElements(By.XPath($"//div[contains(@class, 'room-card')][.//h6[contains(text(), '№ {SharedRoomNumber}')]]"));
            if (cards.Count == 0) Assert.Fail($"Кімната {SharedRoomNumber} відсутня!");

            cards[0].FindElement(By.LinkText("Редагувати")).Click();
            Thread.Sleep(1000);

            var numInput = driver.FindElement(By.Id("RoomNumber"));
            numInput.Clear();
            numInput.SendKeys("-1");

            var capInput = driver.FindElement(By.Id("Capacity"));
            capInput.Clear();
            capInput.SendKeys("50");

            var priceInput = driver.FindElement(By.Id("PricePerNight"));
            priceInput.Clear();
            priceInput.SendKeys("-100");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(500);

            Assert.That(driver.Url, Does.Contain("Edit"));

            var numError = driver.FindElement(By.CssSelector("span[data-valmsg-for='RoomNumber']"));
            Assert.That(numError.Text, Is.Not.Empty);
            Assert.That(numError.Text, Does.Contain("більше 0").Or.Contain("10000"));

            var capError = driver.FindElement(By.CssSelector("span[data-valmsg-for='Capacity']"));
            Assert.That(capError.Text, Is.Not.Empty);
            Assert.That(capError.Text, Does.Contain("від 1 до 10"));

            var priceError = driver.FindElement(By.CssSelector("span[data-valmsg-for='PricePerNight']"));
            Assert.That(priceError.Text, Is.Not.Empty);
            Assert.That(priceError.Text, Does.Contain("більшою за 0"));
        }


        [Test]
        public void Test27_EditRoom_Success()
        {
            PerformAdminLogin();
            NavigateToRooms();

            var cards = driver.FindElements(By.XPath($"//div[contains(@class, 'room-card')][.//h6[contains(text(), '{SharedRoomNumber}')]]"));
            cards[0].FindElement(By.LinkText("Редагувати")).Click();
            Thread.Sleep(1000);

            var numInput = driver.FindElement(By.Id("RoomNumber"));
            numInput.Clear();
            numInput.SendKeys(SharedRoomNumber.ToString());

            var priceInput = driver.FindElement(By.Id("PricePerNight"));
            priceInput.Clear();
            priceInput.SendKeys("2500"); 

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000);

            var updatedCard = driver.FindElement(By.XPath($"//div[contains(@class, 'room-card')][.//h6[contains(text(), '{SharedRoomNumber}')]]"));

            Assert.That(updatedCard.Text, Does.Contain("2 500").Or.Contain("2500"));
        }


        [Test]
        public void Test28_DeleteRoom()
        {
            PerformAdminLogin();
            NavigateToRooms();

            var cards = driver.FindElements(By.XPath($"//div[contains(@class, 'room-card')][.//h6[contains(text(), '{SharedRoomNumber}')]]"));
            if (cards.Count == 0) Assert.Fail("Кімната для видалення не знайдена.");

            cards[0].FindElement(By.CssSelector(".btn-delete")).Click();

            Thread.Sleep(1000);

            driver.FindElement(By.XPath("//div[@id='deleteModal']//button[contains(., 'Так, видалити')]")).Click();

            Thread.Sleep(1000); 

            var successAlert = driver.FindElement(By.CssSelector(".alert.alert-success"));
            Assert.That(successAlert.Text, Does.Contain("видалено"));
        }

        [Test] 
        public void Test29_Filter_PriceRange_CheckLabelsAndResults()
        {
            PerformAdminLogin();
            NavigateToRooms();


            int targetMinPrice = 3000;
            int targetMaxPrice = 6000;

            var minSlider = driver.FindElement(By.Id("minPriceRange"));
            var maxSlider = driver.FindElement(By.Id("maxPriceRange"));
            var minLabel = driver.FindElement(By.Id("minPriceValue"));
            var maxLabel = driver.FindElement(By.Id("maxPriceValue"));

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            js.ExecuteScript(
                "arguments[0].value = arguments[1]; " +
                "arguments[0].dispatchEvent(new Event('input')); " + 
                "arguments[0].dispatchEvent(new Event('change'));", 
                minSlider, targetMinPrice);

            js.ExecuteScript(
                "arguments[0].value = arguments[1]; " +
                "arguments[0].dispatchEvent(new Event('input')); " +
                "arguments[0].dispatchEvent(new Event('change'));",
                maxSlider, targetMaxPrice);

            Assert.That(minLabel.Text, Is.EqualTo(targetMinPrice.ToString()));

            Assert.That(maxLabel.Text, Is.EqualTo(targetMaxPrice.ToString()));

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(1000); 

            var priceElements = driver.FindElements(By.CssSelector(".room-card .card-body .fw-bold.fs-5"));

            if (priceElements.Count == 0)
            {
                Assert.Warn($"Увага! Фільтр {targetMinPrice}-{targetMaxPrice} не знайшов жодної кімнати.");
            }
            else
            {
                foreach (var priceEl in priceElements)
                {
                    string rawText = priceEl.Text; 

                    string cleanText = rawText
                        .Replace("₴", "")
                        .Replace("/ніч", "")
                        .Replace(" ", "")
                        .Replace("\u00A0", "")
                        .Replace(",", ".")
                        .Trim();

                    if (decimal.TryParse(cleanText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal actualPrice))
                    {
                        Assert.That(actualPrice, Is.GreaterThanOrEqualTo(targetMinPrice));

                        Assert.That(actualPrice, Is.LessThanOrEqualTo(targetMaxPrice));
                    }
                    else
                    {
                        Assert.Fail($"Не вдалося розпарсити ціну з тексту: '{rawText}' (Cleaned: '{cleanText}')");
                    }
                }
            }
        }
    }
}
