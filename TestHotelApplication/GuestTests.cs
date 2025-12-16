using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestHotelApplication
{
    public class Guest_tests : BaseTest
    {
        [Test]
        public void Test07_HomePage_Carousel_Interaction()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/");

            Thread.Sleep(1000);

            var carousel = driver.FindElements(By.Id("hotelCarousel"));
            Assert.That(carousel.Count, Is.GreaterThan(0));

            var nextButton = driver.FindElement(By.ClassName("carousel-control-next"));

            nextButton.Click();

            Thread.Sleep(1000);

            var activeSlide = driver.FindElements(By.CssSelector(".carousel-item.active"));
            Assert.That(activeSlide.Count, Is.EqualTo(1));
        }

        [Test]
        public void Test08_HomePage_HotOffers_Section()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/");

            Thread.Sleep(1000);

            var hotOffersHeader = driver.FindElement(By.XPath("//h2[contains(., 'Гарячі')]"));
            Assert.That(hotOffersHeader.Displayed, Is.True);
            Assert.That(hotOffersHeader.Text, Does.Contain("Гарячі пропозиції"));

            var catalogLink = driver.FindElement(By.XPath("//a[contains(., 'Дивитися всі номери')]"));

            Assert.That(catalogLink.Displayed, Is.True);

            catalogLink.Click();
            Thread.Sleep(1000);
            Assert.That(driver.Url, Does.Contain("Catalog"));
        }

        [Test]
        public void Test09_Navigation_Through_Dropdown()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/");
            Thread.Sleep(1000);

            var dropdownToggle = driver.FindElement(By.Id("roomsDropdown"));
            dropdownToggle.Click();
            Thread.Sleep(500);

            var allCategoriesLink = driver.FindElement(By.LinkText("Всі категорії"));
            allCategoriesLink.Click();
            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("Catalog"));

            var roomCards = driver.FindElements(By.XPath("//div[contains(@class, 'card')][.//a[contains(@href, 'Details')]]"));

            if (roomCards.Count == 0)
            {
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.That(bodyText, Does.Contain("Вільних номерів не знайдено"));
            }
            else
            {
                Assert.That(roomCards.Count, Is.GreaterThan(0));

                var firstCardText = roomCards[0].Text;

                Assert.That(firstCardText, Does.Contain("₴"));
            }
        }

        [Test]
        public void Test10_Catalog_Filter_And_Reset()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Home/Catalog");
            Thread.Sleep(1000);

            string checkInDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            string checkOutDate = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd");

            void SetDateWithJs(IWebElement element, string dateValue)
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('change'));", element, dateValue);
            }

            IWebElement checkInInput;
            try
            {
                checkInInput = driver.FindElement(By.Name("checkIn"));
            }
            catch (NoSuchElementException)
            {
                checkInInput = driver.FindElement(By.CssSelector("input[type='date']"));
            }
            SetDateWithJs(checkInInput, checkInDate);

            IWebElement checkOutInput;
            try
            {
                checkOutInput = driver.FindElement(By.Name("checkOut"));
            }
            catch (NoSuchElementException)
            {
                checkOutInput = driver.FindElements(By.CssSelector("input[type='date']"))[1];
            }
            SetDateWithJs(checkOutInput, checkOutDate);

            var selectElement = driver.FindElement(By.TagName("select"));
            var categorySelect = new SelectElement(selectElement);

            if (categorySelect.Options.Count > 1)
            {
                categorySelect.SelectByIndex(1);
            }

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Contain("checkIn="));

            var resetButton = driver.FindElement(By.CssSelector("a[title='Скинути фільтр']"));
            resetButton.Click();

            Thread.Sleep(1000);

            Assert.That(driver.Url, Does.Not.Contain("?checkIn="));
        }

        [Test]
        public void Test11_RoomDetails_GuestRestriction()
        {
            driver.Navigate().GoToUrl(BaseUrl + "/Home/Catalog");
            Thread.Sleep(1000);

            var detailsButtons = driver.FindElements(By.CssSelector("a[href*='/Home/Details']"));

            if (detailsButtons.Count > 0)
            {
                detailsButtons[0].Click();
                Thread.Sleep(1000);

                var loginButton = driver.FindElement(By.XPath("//a[contains(., 'Увійдіть для бронювання')]"));

                Assert.That(loginButton.Displayed, Is.True);

                Assert.That(loginButton.Text, Does.Contain("Увійдіть для бронювання"));
            }
            else
            {
                Assert.Ignore("Тест пропущено: в каталозі немає номерів для перевірки деталей");
            }
        }
    }
}
