using AltTester.AltTesterSDK.Driver;
using Automated_QA_Task.Pages;

namespace Automated_QA_Task.Tests
{
    public class BaseTests
    {

        public AltDriver driver;
        public PlayersPage playersPage;
        public PlayerDetailsPage playerDetailsPage;

        [OneTimeSetUp]
        public void Init()
        {
            driver = new AltDriver(host: "127.0.0.1", port: 13000, appName: "__default__", connectTimeout: 600);

            playersPage = new PlayersPage(driver);
            playerDetailsPage = new PlayerDetailsPage(driver);
        }

        [OneTimeTearDown]
        public void Quit()
        {
            playersPage.RefreshPlayerList();
            driver.Stop();
        }

    }
}
