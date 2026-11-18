using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace TheInternet_Tests
{
    public class TheInternet_tests
    {
        ChromeDriver driver;

        private const string AddRemoveUrl = "https://the-internet.herokuapp.com/add_remove_elements/"; // Зберігає URL сторінки Add/Remove Elements.
        private const string CheckboxesUrl = "https://the-internet.herokuapp.com/checkboxes"; // Зберігає URL сторінки Checkboxes.
        private const string DropdownUrl = "https://the-internet.herokuapp.com/dropdown"; // Зберігає URL сторінки Dropdown.
        private const string InputsUrl = "https://the-internet.herokuapp.com/inputs"; // Зберігає URL сторінки Inputs.
        private const string StatusCodesUrl = "https://the-internet.herokuapp.com/status_codes"; // Зберігає URL сторінки Status Codes.
        private const string DynamicControlsUrl = "https://the-internet.herokuapp.com/dynamic_controls"; // Зберігає URL сторінки Dynamic Controls.
        private const string UploadUrl = "https://the-internet.herokuapp.com/upload"; // Зберігає URL сторінки File Upload.
        private const string AlertsUrl = "https://the-internet.herokuapp.com/javascript_alerts"; // Зберігає URL сторінки JavaScript Alerts.
        private const string WindowsUrl = "https://the-internet.herokuapp.com/windows"; // Зберігає URL сторінки Multiple Windows.
        private const string NotificationUrl = "https://the-internet.herokuapp.com/notification_message_rendered"; // Зберігає URL сторінки Notification Messages.


        [SetUp]
        public void Setup()
        {
            //відкриває ініціалізується для роботи у браузері Chrome
            driver = new ChromeDriver();
            //драйвер ініціалізується для роботи у браузері Edge
            // driver = new EdgeDriver();

            //керує вікном браузера таким чиносбом, щоб воно було на весь екран
            driver.Manage().Window.Maximize();
        }

        private IAlert WaitForAlert(int timeoutSeconds = 5) // Очікує появи JavaScript alert не довше вказаного часу.
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds)); // Створює явне очікування з граничним часом замість фіксованого Thread.Sleep.
            return wait.Until(d => // Повторює перевірку умови, доки alert не з'явиться або не вичерпається час.
            {
                try // Пробує переключитися на alert, який може з'явитися не миттєво.
                {
                    return d.SwitchTo().Alert(); // Повертає alert, щойно він стає доступним.
                }
                catch (NoAlertPresentException) // Обробляє ситуацію, коли alert ще не з'явився.
                {
                    return null; // Повертає null, щоб WebDriverWait продовжив очікування.
                }
            }); // Завершує очікування й повертає знайдений alert.
        }


        [Test]
        public void AddRemoveElements()
        {
            // Open Add/Remove Elements page
            driver.Navigate().GoToUrl(AddRemoveUrl);

            driver.FindElement(By.CssSelector("button[onclick='addElement()']")).Click(); // Натискає кнопку Add Element.
            var deleteButtons = driver.FindElements(By.CssSelector(".added-manually")); // Знаходить усі додані кнопки Delete.
            Assert.That(deleteButtons.Count, Is.EqualTo(1)); // Перевіряє, що з'явилась рівно одна кнопка Delete.

            deleteButtons[0].Click(); // Натискає кнопку Delete.
            Assert.That(driver.FindElements(By.CssSelector(".added-manually")), Is.Empty); // Перевіряє, що кнопок Delete більше немає.
        }


        [Test]
        public void Checkboxes()
        {
            // Open Checkboxes page
            driver.Navigate().GoToUrl(CheckboxesUrl);

            var checkboxes = driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']")); // Знаходить обидва прапорці.
            Assert.That(checkboxes.Count, Is.EqualTo(2)); // Перевіряє, що на сторінці два прапорці.
            Assert.That(checkboxes[0].Selected, Is.False); // Перевіряє, що перший прапорець спочатку не встановлений.
            Assert.That(checkboxes[1].Selected, Is.True); // Перевіряє, що другий прапорець спочатку встановлений.

            checkboxes[0].Click(); // Встановлює перший прапорець.
            checkboxes[1].Click(); // Знімає другий прапорець.

            Assert.That(checkboxes[0].Selected, Is.True); // Перевіряє, що перший прапорець став вибраним.
            Assert.That(checkboxes[1].Selected, Is.False); // Перевіряє, що другий прапорець став не вибраним.
        }


        [Test]
        public void Dropdown()
        {
            // Open Dropdown page
            driver.Navigate().GoToUrl(DropdownUrl);

            var dropdown = new SelectElement(driver.FindElement(By.Id("dropdown"))); // Знаходить список та створює об'єкт для роботи з HTML select.
            Assert.That(dropdown.SelectedOption.Text, Is.EqualTo("Please select an option")); // Перевіряє початкове значення списку.

            dropdown.SelectByText("Option 2"); // Вибирає опцію з текстом Option 2.
            Assert.That(dropdown.SelectedOption.Text, Is.EqualTo("Option 2")); // Перевіряє, що вибрано потрібну опцію.
        }


        [Test]
        public void Inputs()
        {
            // Open Inputs page
            driver.Navigate().GoToUrl(InputsUrl);

            var input = driver.FindElement(By.CssSelector("input[type='number']")); // Знаходить числове поле.
            input.SendKeys("5"); // Вводить число 5.
            input.SendKeys(Keys.ArrowUp); // Натискає стрілку вгору, щоб збільшити значення.
            Assert.That(input.GetAttribute("value"), Is.EqualTo("6")); // Перевіряє, що значення стало 6.

            input.SendKeys(Keys.ArrowDown); // Натискає стрілку вниз, щоб зменшити значення.
            input.SendKeys(Keys.ArrowDown); // Натискає стрілку вниз ще раз.
            Assert.That(input.GetAttribute("value"), Is.EqualTo("4")); // Перевіряє, що значення стало 4.
        }


        [TestCase(200)]
        [TestCase(301)]
        [TestCase(404)]
        [TestCase(500)]
        public void StatusCodes(int code)
        {
            // Open Status Codes page
            driver.Navigate().GoToUrl(StatusCodesUrl);

            driver.FindElement(By.LinkText(code.ToString())).Click(); // Натискає посилання з потрібним кодом статусу.

            Assert.That(driver.Url, Does.EndWith("/status_codes/" + code)); // Перевіряє, що URL відповідає вибраному коду.
            Assert.That(driver.FindElement(By.TagName("body")).Text,
                        Does.Contain("This page returned a " + code + " status code")); // Перевіряє текст сторінки з кодом статусу.
        }


        [Test]
        public void DynamicControls()
        {
            // Open Dynamic Controls page
            driver.Navigate().GoToUrl(DynamicControlsUrl);
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Створює явне очікування для динамічних елементів.

            driver.FindElement(By.CssSelector("#checkbox-example button")).Click(); // Натискає кнопку Remove.
            wait.Until(d => d.FindElements(By.CssSelector("#checkbox-example #message")).Count > 0); // Чекає, поки з'явиться повідомлення.
            Assert.That(driver.FindElement(By.CssSelector("#checkbox-example #message")).Text, Is.EqualTo("It's gone!")); // Перевіряє текст повідомлення.
            Assert.That(driver.FindElements(By.CssSelector("#checkbox-example input[type='checkbox']")), Is.Empty); // Перевіряє, що прапорець зник.

            var input = driver.FindElement(By.CssSelector("#input-example input")); // Знаходить текстове поле.
            Assert.That(input.Enabled, Is.False); // Перевіряє, що поле спочатку вимкнене.

            driver.FindElement(By.CssSelector("#input-example button")).Click(); // Натискає кнопку Enable.
            wait.Until(d => d.FindElements(By.CssSelector("#input-example #message")).Count > 0); // Чекає, поки з'явиться повідомлення.
            Assert.That(driver.FindElement(By.CssSelector("#input-example #message")).Text, Is.EqualTo("It's enabled!")); // Перевіряє текст повідомлення.
            Assert.That(input.Enabled, Is.True); // Перевіряє, що поле стало активним.
        }


        [Test]
        public void FileUpload()
        {
            // Open File Upload page
            driver.Navigate().GoToUrl(UploadUrl);

            var fileName = "upload_test.txt"; // Ім'я тимчасового файлу.
            var filePath = Path.Combine(Path.GetTempPath(), fileName); // Будує шлях до файлу в тимчасовій папці.
            File.WriteAllText(filePath, "Selenium upload test"); // Створює файл із тестовим вмістом.

            driver.FindElement(By.Id("file-upload")).SendKeys(filePath); // Передає шлях до файлу в поле input type=file.
            driver.FindElement(By.Id("file-submit")).Click(); // Натискає кнопку Upload.

            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("File Uploaded!")); // Перевіряє заголовок успішного завантаження.
            Assert.That(driver.FindElement(By.Id("uploaded-files")).Text.Trim(), Is.EqualTo(fileName)); // Перевіряє ім'я завантаженого файлу.

            File.Delete(filePath); // Видаляє тимчасовий файл.
        }


        [TestCase("Click for JS Alert", "accept", null, "You successfully clicked an alert")]
        [TestCase("Click for JS Confirm", "accept", null, "You clicked: Ok")]
        [TestCase("Click for JS Confirm", "dismiss", null, "You clicked: Cancel")]
        [TestCase("Click for JS Prompt", "accept", "Hello", "You entered: Hello")]
        public void JavaScriptAlerts(string buttonText, string action, string input, string expected)
        {
            // Open JavaScript Alerts page
            driver.Navigate().GoToUrl(AlertsUrl);

            driver.FindElement(By.XPath("//button[text()='" + buttonText + "']")).Click(); // Натискає потрібну кнопку.

            IAlert alert = WaitForAlert(); // Чекає появи alert замість фіксованої паузи.
            if (input != null) // Перевіряє, чи треба вводити текст у prompt.
            {
                alert.SendKeys(input); // Вводить текст у prompt.
            }

            if (action == "accept") // Перевіряє, яку дію треба виконати з alert.
            {
                alert.Accept(); // Натискає OK у сповіщенні.
            }
            else
            {
                alert.Dismiss(); // Натискає Cancel у сповіщенні.
            }

            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo(expected)); // Перевіряє текст результату.
        }


        [Test]
        public void MultipleWindows()
        {
            // Open Multiple Windows page
            driver.Navigate().GoToUrl(WindowsUrl);

            // Save the original window handle (зберігає початкове вікно)
            string originalWin = driver.CurrentWindowHandle;

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Створює очікування на відкриття нового вікна.

            // Click link that opens in new window (натискає посилання)
            driver.FindElement(By.LinkText("Click Here")).Click();

            wait.Until(d => d.WindowHandles.Count == 2); // Чекає, поки Selenium побачить два вікна.

            string newWindow = driver.WindowHandles.First(handle => handle != originalWin); // Знаходить ідентифікатор вікна, яке відрізняється від початкового.
            driver.SwitchTo().Window(newWindow); // Перемикає Selenium на нове вікно.

            Assert.That(driver.Url, Does.EndWith("/windows/new")); // Перевіряє URL нового вікна.
            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window")); // Перевіряє текст заголовку нового вікна.

            driver.Close(); // Закриває нове вікно.
            driver.SwitchTo().Window(originalWin); // Повертається до початкового вікна.

            Assert.That(driver.WindowHandles.Count, Is.EqualTo(1)); // Перевіряє, що залишилось одне вікно.
            Assert.That(driver.Url, Does.EndWith("/windows")); // Перевіряє, що активне початкове вікно.
        }


        [Test]
        public void NotificationMessages()
        {
            // Open Notification Messages page
            driver.Navigate().GoToUrl(NotificationUrl);

            string[] allowedMessages = // Сайт вибирає одне з повідомлень випадково.
            {
                "Action successful",
                "Action unsuccesful, please try again",
                "Action Unsuccessful, please try again"
            };

            driver.FindElement(By.LinkText("Click here")).Click(); // Натискає посилання для показу повідомлення.

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Створює очікування появи повідомлення.
            var flash = wait.Until(d => d.FindElement(By.Id("flash"))); // Чекає й знаходить блок повідомлення.
            string text = flash.Text; // Зберігає текст повідомлення.

            Assert.That(flash.Displayed, Is.True); // Перевіряє, що повідомлення відображається.
            Assert.That(allowedMessages.Any(m => text.Contains(m, StringComparison.OrdinalIgnoreCase)), Is.True,
                        "Unexpected notification text: " + text); // Перевіряє, що текст є одним зі стандартних.
        }


        // Метод виконується після кожного тесту

        [TearDown]
        public void TearDown()
        {
            // Закриває всі вікна браузера
            driver.Quit();
        }
    }
}