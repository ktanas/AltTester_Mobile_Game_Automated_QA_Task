
namespace Automated_QA_Task
{
    public class Player
    {
        public int id { get; set; }
        public string name { get; set; }
        public int raid_score { get; set; }
        public int arena_score { get; set; }

        public Player(int id, string name, int raid_score, int arena_score)
        {
            this.id = id;
            this.name = name;
            this.raid_score = raid_score;
            this.arena_score = arena_score;
        }
    }
}
