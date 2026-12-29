using System.Collections;

namespace FootballStats
{
    // The "brain": stores the data and does the work. It never reads or prints.
    public class LeagueManager
    {
        private ArrayList players = new ArrayList();
        private ArrayList teams = new ArrayList();
        private int nextPlayerId = 1;
        private int nextTeamId = 1;

        public ArrayList Players
        {
            get { return players; }
            set { players = value; }
        }

        public ArrayList Teams
        {
            get { return teams; }
            set { teams = value; }
        }

        public int NextPlayerId
        {
            get { return nextPlayerId; }
            set { nextPlayerId = value; }
        }

        public int NextTeamId
        {
            get { return nextTeamId; }
            set { nextTeamId = value; }
        }

        public LeagueManager()
        {
        }

        // ---------- Teams ----------
        public Team AddTeam(string name)
        {
            Team team = new Team(NextTeamId, name);
            NextTeamId++;
            Teams.Add(team);
            return team;
        }

        public Team FindTeamById(int id)
        {
            foreach (Team team in Teams)
                if (team.Id == id)
                    return team;
            return null;
        }

        public Team FindTeamByName(string name)
        {
            foreach (Team team in Teams)
                if (team.Name.ToLower() == name.ToLower())
                    return team;
            return null;
        }

        // ---------- Players ----------
        // The parameter type is the PARENT, so both subclasses are accepted.
        public void AddPlayer(Player player)
        {
            Players.Add(player);
            NextPlayerId++;
        }

        public Player FindPlayerById(int id)
        {
            foreach (Player player in Players)
                if (player.Id == id)
                    return player;
            return null;
        }

        // Matches any part of the name, ignoring upper/lower case.
        public ArrayList SearchByName(string text)
        {
            ArrayList results = new ArrayList();
            foreach (Player player in Players)
                if (player.Name.ToLower().Contains(text.ToLower()))
                    results.Add(player);
            return results;
        }

        public void DeletePlayer(Player player)
        {
            Players.Remove(player);
        }

        public bool IsJerseyTaken(Team team, int jerseyNumber)
        {
            foreach (Player player in Players)
                if (player.Team == team && player.JerseyNumber == jerseyNumber)
                    return true;
            return false;
        }

        // ---------- Rankings ----------
        // Returns a sorted COPY, so the original list keeps its order.
        public ArrayList GetTopScorers()
        {
            ArrayList sorted = new ArrayList(Players);
            // Selection sort: put the biggest remaining value at position i.
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int best = i;
                for (int j = i + 1; j < sorted.Count; j++)
                    if (((Player)sorted[j]).GetTotalGoals() > ((Player)sorted[best]).GetTotalGoals())
                        best = j;
                Swap(sorted, i, best);
            }
            return sorted;
        }

        public ArrayList GetTopAssists()
        {
            ArrayList sorted = new ArrayList(Players);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int best = i;
                for (int j = i + 1; j < sorted.Count; j++)
                    if (((Player)sorted[j]).GetTotalAssists() > ((Player)sorted[best]).GetTotalAssists())
                        best = j;
                Swap(sorted, i, best);
            }
            return sorted;
        }

        private void Swap(ArrayList list, int first, int second)
        {
            object temp = list[first];
            list[first] = list[second];
            list[second] = temp;
        }

        // ---------- Demo data ----------
        public void LoadSampleData()
        {
            Team ahly = AddTeam("Al Ahly");
            Team zamalek = AddTeam("Zamalek");

            Player first = new Outfielder(NextPlayerId, "Ali Hassan", 24, 9, ahly, "Forward");
            first.AddMatch(new MatchStats("Zamalek", 2, 0, 90, 0));
            AddPlayer(first);

            Player second = new Outfielder(NextPlayerId, "Omar Adel", 22, 10, zamalek, "Midfielder");
            second.AddMatch(new MatchStats("Al Ahly", 1, 1, 85, 0));
            AddPlayer(second);

            Player third = new Goalkeeper(NextPlayerId, "Karim Samy", 29, 1, ahly);
            third.AddMatch(new MatchStats("Zamalek", 0, 0, 90, 4));
            AddPlayer(third);
        }
    }
}
