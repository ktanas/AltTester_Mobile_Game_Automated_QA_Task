using AltTester.AltTesterSDK.Driver;
using Automated_QA_Task.Pages;
using Automated_QA_Task.Utilities;

namespace Automated_QA_Task.Tests
{
    public class PlayersPage_Tests : BaseTests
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
        public async Task TestCase1_ValidatePlayerData()
        {
            // Compare player data obtained by HTTP GET request with those from player list in the application
            List<Player> playerListApp = playersPage.GetPlayerListFromApplication();
            var playerListFromServer = await playersPage.RetrievePlayerListFromServer();
            List<Player> playerListHttp = playerListFromServer.players;


            var appListPlayerData = from p1 in playerListApp
                        select (p1.id, p1.name, p1.raid_score, p1.arena_score);
            var httpListPlayerData = from p2 in playerListHttp
                                     select (p2.id, p2.name, p2.raid_score, p2.arena_score);

            var playerDataUnion = appListPlayerData.Union(httpListPlayerData).ToList();

            // If union between the first and second data does not contain more records
            // than the data form a single table (either first or second), and record
            // count is the same in both tables, then there are no unique player records
            // present in one of the data tables, but not in the other. So, player data is equal then.
            Assert.That(playerListApp.Count, Is.EqualTo(playerListHttp.Count));
            Assert.That(playerListApp.Count, Is.EqualTo(playerDataUnion.Count));

            playersPage.ClickRaidsCheckmark();
            Assert.True(playersPage.CheckIfPlayerListIsSorted(PlayerDataType.Raids, SortOrderType.Ascending));

            playersPage.ToggleOrder();
            Assert.True(playersPage.CheckIfPlayerListIsSorted(PlayerDataType.Raids, SortOrderType.Descending));
        }

        [Test]
        public async Task TestCase2_AddNewPlayer()
        {
            string newPlayerName = "test_userX78";

            string newPlayerStr = await playersPage.CreateNewPlayer(newPlayerName);

            // A method which finds position (index in the player list) of a player with
            // specified name is called. If this method returns '-1' then player with
            // this name does not exist in the list. Otherwise the player exists and
            // has been successfully added.
            int playerPos = playersPage.SearchForPlayer(newPlayerName);

            Assert.That(playerPos, Is.Not.EqualTo(-1));
        }

    }
}