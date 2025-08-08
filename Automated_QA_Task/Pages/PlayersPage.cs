using AltTester.AltTesterSDK.Driver;
using Automated_QA_Task.Utilities;
using System.Text;
using System.Text.Json;

namespace Automated_QA_Task.Pages
{

    public class PlayersPage : BasePage
    {

        public PlayersPage(AltDriver driver) : base(driver)
        {
        }

        public PlayerDataType CurrentPlayerSortCriterion;
        public SortOrderType CurrentPlayerSortOrder;

        public AltObject NameInputField { get => Driver.WaitForObject(By.NAME, "InputField (TMP)", timeout: 10); }
        public AltObject SearchButton { get => Driver.WaitForObject(By.NAME, "SearchButton", timeout: 10); }
        public AltObject RefreshButton { get => Driver.WaitForObject(By.NAME, "RefreshListButton", timeout: 10); }
        public AltObject NameCheckmark { get => Driver.WaitForObject(By.PATH, "//NameToggle//Checkmark", timeout: 10); }
        public AltObject RaidsCheckmark { get => Driver.WaitForObject(By.PATH, "//RaidsToggle//Checkmark", timeout: 10); }
        public AltObject ArenaCheckmark { get => Driver.WaitForObject(By.PATH, "//ArenaToggle//Checkmark", timeout: 10); }
        public AltObject OrderButton { get => Driver.WaitForObject(By.PATH, "//OrderToggle//Checkmark", timeout: 10); }
        public List<AltObject> PlayerLeaderboardItems { get => Driver.FindObjectsWhichContain(By.PATH, "//List//Content/*"); }
        public List<AltObject> PlayerNames { get => Driver.FindObjectsWhichContain(By.PATH, "//List//NameText (TMP)"); }
        public List<AltObject> PlayerRaidScores { get => Driver.FindObjectsWhichContain(By.PATH, "//List//Raid//ValueText (TMP)"); }
        public List<AltObject> PlayerArenaScores { get => Driver.FindObjectsWhichContain(By.PATH, "//List//Arena//ValueText (TMP)"); }
        public List<AltObject> PlayerDetailsButtons { get => Driver.FindObjectsWhichContain(By.PATH, "//List//Content/*/Button"); }



        public void ClickNameCheckmark()
        {
            NameCheckmark.Click();

            FluentWaitUntilPlayerListIsSorted(PlayerDataType.Name, CurrentPlayerSortOrder, 10, 0.5);
            CurrentPlayerSortCriterion = PlayerDataType.Name;
        }

        public void ClickRaidsCheckmark()
        {
            RaidsCheckmark.Click();

            FluentWaitUntilPlayerListIsSorted(PlayerDataType.Raids, CurrentPlayerSortOrder, 10, 0.5);
            CurrentPlayerSortCriterion = PlayerDataType.Raids;
        }

        public void ClickArenaCheckmark()
        {
            ArenaCheckmark.Click();

            FluentWaitUntilPlayerListIsSorted(PlayerDataType.Arena, CurrentPlayerSortOrder, 10, 0.5);
            CurrentPlayerSortCriterion = PlayerDataType.Arena;
        }

        public void ToggleOrder()
        {
            SortOrderType reversedPlayerSortOrder;

            reversedPlayerSortOrder = CurrentPlayerSortOrder == SortOrderType.Ascending ?
                  SortOrderType.Descending
                : SortOrderType.Ascending;

            OrderButton.Click();

            FluentWaitUntilPlayerListIsSorted(CurrentPlayerSortCriterion, reversedPlayerSortOrder, 10, 0.5);
            CurrentPlayerSortCriterion = PlayerDataType.Arena;
        }

        public int GetPlayerIdByPosition(int pos)
        {
            string objectName = PlayerLeaderboardItems[pos].name;
            return int.Parse(objectName.Substring(
                    objectName.IndexOf(":") + 1,
                    objectName.IndexOf(" ") - objectName.IndexOf(":") - 1
                    ));
        }

        public string GetPlayerNameByPosition(int pos)
        {
            return PlayerNames[pos].GetText();
        }

        public int GetPlayerRaidScoreByPosition(int pos)
        {
            return int.Parse(PlayerRaidScores[pos].GetText());
        }

        public int GetPlayerArenaScoreByPosition(int pos)
        {
            return int.Parse(PlayerArenaScores[pos].GetText());
        }

        public int GetPlayerPositionByName(string name)
        {
            int numberOfPlayers = PlayerNames.Count;
            bool success;
            int notFoundCounter;
            string playerName = "";

            if (numberOfPlayers == 0)
                return -1;

            for (int i = 0; i < numberOfPlayers; i++)
            {
                notFoundCounter = 0;

                do
                {
                    success = true;
                    try
                    {
                        playerName = PlayerNames[i].GetText();
                    }
                    catch (NotFoundException)
                    {
                        notFoundCounter++;
                        success = false;
                    }
                }
                while (!success && notFoundCounter < 10);

                if (!success)
                    return -1;

                if (playerName == name)
                    return i;
            }
            return -1;
        }

        public void OpenDetailsWindowForPlayer(string playerName)
        {

            int playerPos = GetPlayerPositionByName(playerName);

            if (playerPos != -1)
            {
                PlayerDetailsButtons[playerPos].Click();
                Driver.WaitForObject(By.NAME, "PlayerDetailsPopup(Clone)", timeout: 10);
            }
        }

        public int SearchForPlayer(string name)
        {
            int numberOfPlayersBeforeSearch = PlayerNames.Count;

            NameInputField.SetText(name);
            SearchButton.Click();

            // Wait until a new list, containing only the players whose names match the string entered in the
            // search input field (lettercase is irrelevant, so 'Robert' matches the 'oBEr' search, for example) is loaded.
            // A safeguard against a rare case when all player names match the entered string, in which case the player list
            // would not be changed at all.
            if (!CheckIfAllPlayerNamesMatchSearchText(name))
                Waits.FluentWaitUntilListIsTruncated<AltObject>(PlayerNames, numberOfPlayersBeforeSearch, 10, 0.5);

            Driver.WaitForObject(By.NAME, "SearchButton", timeout: 10);

            return GetPlayerPositionByName(name);

        }

        public void RefreshPlayerList()
        {
            RefreshButton.Click();

            Driver.WaitForObject(By.NAME, "RefreshListButton", timeout: 10);

            FluentWaitUntilPlayerListIsSorted(CurrentPlayerSortCriterion, CurrentPlayerSortOrder, 10, 0.5);
        }

        public List<Player> GetPlayerListFromApplication()
        {
            List<Player> playerList = new List<Player>();

            for (int i = 0; i < PlayerLeaderboardItems.Count; i++)
            {
                int id = GetPlayerIdByPosition(i);
                string name = GetPlayerNameByPosition(i);
                int raid_score = GetPlayerRaidScoreByPosition(i);
                int arena_score = GetPlayerArenaScoreByPosition(i);

                playerList.Add(new Player(id, name, raid_score, arena_score));
            }
            return playerList;
        }

        public async Task<GameObject> RetrievePlayerListFromServer()
        {
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("http://127.0.0.1:8887/players");
            string responseStr = await response.Content.ReadAsStringAsync();

            var responseStrDeserialized = JsonSerializer.Deserialize<GameObject>(responseStr);

            return responseStrDeserialized;
        }


        public async Task<string> CreateNewPlayer(string playerName)
        {
            string newPlayerJson = "{ \"name\": \"" + playerName + "\" }";
            var newPlayerData = new StringContent(newPlayerJson, Encoding.UTF8, "application/json");

            using HttpClient client = new HttpClient();

            var response = await client.PutAsync("http://127.0.0.1:8887/player", newPlayerData);
            string responseStr = await response.Content.ReadAsStringAsync();

            return responseStr;
        }


        public bool CheckIfPlayerListIsSorted(PlayerDataType playerSortCriterion, SortOrderType playerSortOrder)
        {
            string firstElementText = "";
            string secondElementText = "";

            bool elementsWereSuccessfullyRead;
            int notFoundCounter;

            // We can assume that the number of player names, raid scores and arena scores is the same (every player has exactly
            // one of these), so there is no need to differentiate the number of needed iterations for various player sort criteria.
            for (int i = 0; i < PlayerNames.Count - 1; i++)
            {
                notFoundCounter = 0;

                // This loop is a safeguard against 'NotFoundException' which appears if GetText() is performed too early, before
                // the given object actually loads. This techinque was used to replace fixed Thread.Sleep instructions.
                // NOTE: This could, probably, be done better, when I am able to see the object paths and related data again
                // (unfortunately AltTester Community version does not allow to inspect objects, and the 14-day trial version of
                // AltTester Pro has already expired). I also believe that, due to the fact that the screen of my mobile device
                // darkens and a 'Loading...' inscription appears when performing a sort/search/refresh/toggle order operation,
                // a new type of wait such as 'WaitUntilLoadingIsFinished' or 'WaitUntilLoadingScreenIsGone' could be implemented.
                do
                {

                    try
                    {
                        elementsWereSuccessfullyRead = true;
                        switch (playerSortCriterion)
                        {

                            case PlayerDataType.Name:
                                firstElementText = PlayerNames[i].GetText();
                                secondElementText = PlayerNames[i + 1].GetText();
                                break;
                            case PlayerDataType.Raids:
                                firstElementText = PlayerRaidScores[i].GetText();
                                secondElementText = PlayerRaidScores[i + 1].GetText();
                                break;
                            case PlayerDataType.Arena:
                                firstElementText = PlayerArenaScores[i].GetText();
                                secondElementText = PlayerArenaScores[i + 1].GetText();
                                break;
                            default:
                                // Error - the specified criterion does not exist
                                return false;
                        }
                    }
                    catch (NotFoundException)
                    {
                        notFoundCounter++;
                        elementsWereSuccessfullyRead = false;
                    }
                }
                while (!elementsWereSuccessfullyRead && notFoundCounter < 10);

                if (!elementsWereSuccessfullyRead)
                    return false;


                switch (playerSortOrder)
                {
                    case SortOrderType.Ascending:
                        if (playerSortCriterion == PlayerDataType.Name)
                        {
                            if (String.Compare(firstElementText.ToUpper(), secondElementText.ToUpper()) > 0)
                                return false;
                        }
                        else
                        {
                            if (int.Parse(firstElementText) > int.Parse(secondElementText))
                                return false;
                        }
                        break;
                    case SortOrderType.Descending:
                        if (playerSortCriterion == PlayerDataType.Name)
                        {
                            if (String.Compare(firstElementText.ToUpper(), secondElementText.ToUpper()) < 0)
                                return false;
                        }
                        else
                        {
                            if (int.Parse(firstElementText) < int.Parse(secondElementText))
                                return false;
                        }

                        break;
                    default:
                        // Error - the specified sort order does not exist
                        return false;

                }
            }
            return true;
        }

        public bool CheckIfAllPlayerNamesMatchSearchText(string searchText)
        {
            // A safeguard against a rare case when all player names match the entered string, in which case the player list
            // would not be changed when performing a search operation.
            if (PlayerNames.Count < 2)
                return true;

            for (int i = 0; i < PlayerNames.Count; i++)
            {
                if (!PlayerNames[i].GetText().ToLower().Contains(searchText.ToLower()))
                    return false;
            }
            return true;
        }

        public bool FluentWaitUntilPlayerListIsSorted(PlayerDataType playerSortCriterion, SortOrderType playerSortOrder, int timeLimit, double interval)
        {
            DateTime startTime = DateTime.Now;

            while (!CheckIfPlayerListIsSorted(playerSortCriterion, playerSortOrder))
            {
                TimeSpan elapsedTime = DateTime.Now - startTime;
                if (elapsedTime.TotalSeconds > timeLimit)
                    return false;

                // It is assumed that time limit and interval are specified in seconds
                Thread.Sleep((int)interval * 1000);
            }
            return true;
        }


    }
}
