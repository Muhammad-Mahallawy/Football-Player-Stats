namespace FootballStats
{
    // One player's numbers in one match.
    public class MatchStats
    {
        private string opponent;
        private int goals;
        private int assists;
        private int minutes;
        private int saves;

        public string Opponent
        {
            get { return opponent; }
            set { opponent = value; }
        }

        public int Goals
        {
            get { return goals; }
            set { if (value >= 0) goals = value; }
        }

        public int Assists
        {
            get { return assists; }
            set { if (value >= 0) assists = value; }
        }

        public int Minutes
        {
            get { return minutes; }
            set { if (value >= 0 && value <= 120) minutes = value; }
        }

        public int Saves
        {
            get { return saves; }
            set { if (value >= 0) saves = value; }
        }

        public MatchStats(string opponent, int goals, int assists, int minutes, int saves)
        {
            Opponent = opponent;
            Goals = goals;
            Assists = assists;
            Minutes = minutes;
            Saves = saves;
        }
    }
}
