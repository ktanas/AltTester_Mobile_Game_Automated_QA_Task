
using AltTester.AltTesterSDK.Driver;

namespace Automated_QA_Task.Pages
{
    public class BasePage
    {
        AltDriver driver;

        public AltDriver Driver { get => driver; set => driver = value; }
        public BasePage(AltDriver driver)
        {
            Driver = driver;
        }
    }
}
