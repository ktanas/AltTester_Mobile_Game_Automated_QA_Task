using AltTester.AltTesterSDK.Driver;
using Automated_QA_Task.Pages;
using Automated_QA_Task.Utilities;

namespace Automated_QA_Task.Tests
{
    public class PlayerDetailsPage_Tests : BaseTests
    {


        [SetUp]
        public void Setup()
        {
            // Set initial conditions before running tests
            playersPage.RefreshPlayerList();

            playersPage.ClickArenaCheckmark();
            if (playersPage.CheckIfPlayerListIsSorted(PlayerDataType.Arena, SortOrderType.Descending))
                playersPage.ToggleOrder();
            playersPage.ClickNameCheckmark();

            playersPage.CurrentPlayerSortCriterion = PlayerDataType.Name;
            playersPage.CurrentPlayerSortOrder = SortOrderType.Ascending;
        }

        [Test]
        public void TestCase3_ShowPlayerDetails()
        {
            string verifiedPlayerName = "Grimfang";

            // Like in test case 2, we find position of a player with the specified name
            // in the player list
            int playerPos = playersPage.SearchForPlayer(verifiedPlayerName);

            Assert.That(playerPos, Is.Not.EqualTo(-1));

            string nameFromPlayerList = playersPage.GetPlayerNameByPosition(playerPos);
            int raidScoreFromPlayerList = playersPage.GetPlayerRaidScoreByPosition(playerPos);
            int arenaScoreFromPlayerList = playersPage.GetPlayerArenaScoreByPosition(playerPos);
            playersPage.OpenDetailsWindowForPlayer(verifiedPlayerName);

            // Verify that the player details popup window is shown
            Assert.NotNull(playerDetailsPage.PlayerDetailsPopupWindow);

            string nameFromDetailsPopupWindow = playerDetailsPage.GetPlayerNameFromDetailsPopupWindow();
            int raidScoreFromDetailsPopupWindow = playerDetailsPage.GetPlayerRaidScoreFromDetailsPopupWindow();
            int arenaScoreFromDetailsPopupWindow = playerDetailsPage.GetPlayerArenaScoreFromDetailsPopupWindow();

            playerDetailsPage.ExitPlayerDetailsPopupWindow();

            // Compare the player's name, raid score and arena score obtained from the player list
            // with the ones from details window.

            // NOTE --- THIS TEST ACTUALLY FAILS --- because the raid score and arena score values
            // in the details popup window are actually swapped.
            // This error is not associated with the test, but with the application itself.
            // It can be checked manually to see that, for example, the player named "Grimfang"
            // has 'Raids = 183' and 'Arena=5345' on the player list, but
            //     'Raids = 5345' and 'Arena=183' in the detail window.
            // The same problem applies to every player.
            // In a real-life project, this problem would be reported as a bug.
            Assert.That(nameFromPlayerList, Is.EqualTo(nameFromDetailsPopupWindow));
            Assert.That(raidScoreFromPlayerList, Is.EqualTo(raidScoreFromDetailsPopupWindow));
            Assert.That(arenaScoreFromPlayerList, Is.EqualTo(arenaScoreFromDetailsPopupWindow));
        }

    }
}
