using AltTester.AltTesterSDK.Driver;

namespace Automated_QA_Task.Pages
{

    public class PlayerDetailsPage : BasePage
    {
        public PlayerDetailsPage(AltDriver driver) : base(driver)
        {
        }

        public AltObject PlayerDetailsPopupWindow { get => Driver.WaitForObject(By.NAME, "PlayerDetailsPopup(Clone)", timeout: 10); }
        public AltObject PlayerDetailsPopupNameField { get => Driver.WaitForObject(By.PATH, "//PlayerDetailsPopup(Clone)//NameText (TMP)", timeout: 10); }
        public AltObject PlayerDetailsPopupRaidScoreField { get => Driver.WaitForObject(By.PATH, "//PlayerDetailsPopup(Clone)//Raid//ValueText (TMP)", timeout: 10); }
        public AltObject PlayerDetailsPopupArenaScoreField { get => Driver.WaitForObject(By.PATH, "//PlayerDetailsPopup(Clone)//Arena//ValueText (TMP)", timeout: 10); }
        public AltObject PlayerDetailsPopupExitButton { get => Driver.WaitForObject(By.PATH, "//PlayerDetailsPopup(Clone)//xButton", timeout: 10); }

        public string GetPlayerNameFromDetailsPopupWindow()
        {
            return PlayerDetailsPopupNameField.GetText();
        }

        public int GetPlayerRaidScoreFromDetailsPopupWindow()
        {
            return int.Parse(PlayerDetailsPopupRaidScoreField.GetText());
        }

        public int GetPlayerArenaScoreFromDetailsPopupWindow()
        {
            return int.Parse(PlayerDetailsPopupArenaScoreField.GetText());
        }

        public void ExitPlayerDetailsPopupWindow()
        {
            PlayerDetailsPopupExitButton.Click();
            Driver.WaitForObject(By.NAME, "RefreshListButton", timeout: 10);
        }

    }
}
