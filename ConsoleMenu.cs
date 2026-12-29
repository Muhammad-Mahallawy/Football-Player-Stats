using System;
using System.Collections;

namespace FootballStats
{
    // Everything the user sees. The real work is asked from LeagueManager.
    public class ConsoleMenu
    {
        private LeagueManager league;

        public LeagueManager League
        {
            get { return league; }
            set { league = value; }
        }

        public ConsoleMenu(LeagueManager league)
        {
            League = league;
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                int choice = InputHelper.ReadNumber("Choice: ", 0, 11);
                if (choice == 0)
                    break;
                HandleChoice(choice);
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n===== Football Player Stats =====");
            Console.WriteLine("1. Add player          7. Log match stats");
            Console.WriteLine("2. Search player       8. Show player full stats");
            Console.WriteLine("3. Display all         9. Compare two players");
            Console.WriteLine("4. Delete player      10. Top scorers");
            Console.WriteLine("5. Add team           11. Top assists");
            Console.WriteLine("6. Transfer player     0. Exit");
        }

        private void HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1: AddPlayer(); break;
                case 2: SearchPlayer(); break;
                case 3: DisplayAll(); break;
                case 4: DeletePlayer(); break;
                case 5: AddTeam(); break;
                case 6: TransferPlayer(); break;
                case 7: LogMatch(); break;
                case 8: ShowFullStats(); break;
                case 9: ComparePlayers(); break;
                case 10: ShowTopScorers(); break;
                case 11: ShowTopAssists(); break;
            }
        }

        private void AddPlayer()
        {
            Team team = ChooseTeam();
            if (team == null)
                return;

            int type = InputHelper.ReadNumber("1. Outfielder  2. Goalkeeper: ", 1, 2);
            string name = InputHelper.ReadText("Name: ");
            int age = InputHelper.ReadNumber("Age: ", 15, 50);
            int jersey = ReadFreeJersey(team);

            Player player;
            if (type == 1)
                player = new Outfielder(League.NextPlayerId, name, age, jersey, team, ReadPosition());
            else
                player = new Goalkeeper(League.NextPlayerId, name, age, jersey, team);

            League.AddPlayer(player);
            Console.WriteLine($"Player added with ID {player.Id}.");
        }

        private string ReadPosition()
        {
            int choice = InputHelper.ReadNumber("1. Defender  2. Midfielder  3. Forward: ", 1, 3);
            if (choice == 1) return "Defender";
            if (choice == 2) return "Midfielder";
            return "Forward";
        }

        private int ReadFreeJersey(Team team)
        {
            while (true)
            {
                int jersey = InputHelper.ReadNumber("Shirt number: ", 1, 99);
                if (!League.IsJerseyTaken(team, jersey))
                    return jersey;
                Console.WriteLine("That number is already used in this team.");
            }
        }

        private Team ChooseTeam()
        {
            if (League.Teams.Count == 0)
            {
                Console.WriteLine("Add a team first.");
                return null;
            }
            foreach (Team team in League.Teams)
                Console.WriteLine($"{team.Id}. {team.Name}");

            int id = InputHelper.ReadNumber("Team ID: ", 1, int.MaxValue);
            Team chosen = League.FindTeamById(id);
            if (chosen == null)
                Console.WriteLine("No team with that ID.");
            return chosen;
        }

        // Shows the list, then returns the chosen player (or null).
        private Player ChoosePlayer(string message)
        {
            if (League.Players.Count == 0)
            {
                Console.WriteLine("There are no players.");
                return null;
            }
            foreach (Player p in League.Players)
                Console.WriteLine($"{p.Id}. {p.Name} ({p.Team.Name})");

            int id = InputHelper.ReadNumber(message, 1, int.MaxValue);
            Player player = League.FindPlayerById(id);
            if (player == null)
                Console.WriteLine("No player with that ID.");
            return player;
        }

        private void PrintPlayers(ArrayList list)
        {
            if (list.Count == 0)
                Console.WriteLine("No players found.");
            foreach (Player player in list)
                Console.WriteLine(player.GetSummary());
        }

        private void SearchPlayer()
        {
            string text = InputHelper.ReadText("Name (or part of it): ");
            PrintPlayers(League.SearchByName(text));
        }

        private void DisplayAll()
        {
            PrintPlayers(League.Players);
        }

        private void DeletePlayer()
        {
            Player player = ChoosePlayer("ID to delete: ");
            if (player == null)
                return;
            League.DeletePlayer(player);
            Console.WriteLine($"{player.Name} deleted.");
        }

        private void AddTeam()
        {
            string name = InputHelper.ReadText("Team name: ");
            if (League.FindTeamByName(name) != null)
            {
                Console.WriteLine("That team already exists.");
                return;
            }
            League.AddTeam(name);
            Console.WriteLine("Team added.");
        }

        private void TransferPlayer()
        {
            Player player = ChoosePlayer("Player ID: ");
            if (player == null)
                return;
            Team team = ChooseTeam();
            if (team == null)
                return;
            if (League.IsJerseyTaken(team, player.JerseyNumber) && player.Team != team)
                player.JerseyNumber = ReadFreeJersey(team);
            player.Team = team;
            Console.WriteLine($"{player.Name} now plays for {team.Name}.");
        }

        private void LogMatch()
        {
            Player player = ChoosePlayer("Player ID: ");
            if (player == null)
                return;

            string opponent = InputHelper.ReadText("Opponent: ");
            int minutes = InputHelper.ReadNumber("Minutes: ", 0, 120);
            int goals = InputHelper.ReadNumber("Goals: ", 0, 30);
            int assists = InputHelper.ReadNumber("Assists: ", 0, 30);
            int saves = 0;
            // "is" checks the real type of the object.
            if (player is Goalkeeper)
                saves = InputHelper.ReadNumber("Saves: ", 0, 50);

            player.AddMatch(new MatchStats(opponent, goals, assists, minutes, saves));
            Console.WriteLine("Match saved.");
        }

        private void ShowFullStats()
        {
            Player player = ChoosePlayer("Player ID: ");
            if (player == null)
                return;
            Console.WriteLine(player.GetSummary());
            foreach (MatchStats m in player.Matches)
                Console.WriteLine($"   vs {m.Opponent}: {m.Minutes} min, {m.Goals} goals, " +
                                  $"{m.Assists} assists, {m.Saves} saves");
        }

        private void ComparePlayers()
        {
            Player first = ChoosePlayer("First player ID: ");
            if (first == null)
                return;
            Player second = ChoosePlayer("Second player ID: ");
            if (second == null)
                return;

            PrintRow("", first.Name, second.Name);
            PrintRow("Team", first.Team.Name, second.Team.Name);
            PrintRow("Age", first.Age.ToString(), second.Age.ToString());
            PrintRow("Matches", first.Matches.Count.ToString(), second.Matches.Count.ToString());
            PrintRow("Goals", first.GetTotalGoals().ToString(), second.GetTotalGoals().ToString());
            PrintRow("Assists", first.GetTotalAssists().ToString(), second.GetTotalAssists().ToString());
            PrintRow("Minutes", first.GetTotalMinutes().ToString(), second.GetTotalMinutes().ToString());
            PrintRow("Role", first.GetRoleDetails(), second.GetRoleDetails());
        }

        // PadRight adds spaces so the columns line up.
        private void PrintRow(string label, string left, string right)
        {
            Console.WriteLine(label.PadRight(10) + left.PadRight(28) + right);
        }

        private void ShowTopScorers()
        {
            ArrayList list = League.GetTopScorers();
            Console.WriteLine("--- Top scorers ---");
            for (int i = 0; i < list.Count && i < 5; i++)
            {
                Player p = (Player)list[i];
                Console.WriteLine($"{i + 1}. {p.Name} - {p.GetTotalGoals()} goals");
            }
        }

        private void ShowTopAssists()
        {
            ArrayList list = League.GetTopAssists();
            Console.WriteLine("--- Top assists ---");
            for (int i = 0; i < list.Count && i < 5; i++)
            {
                Player p = (Player)list[i];
                Console.WriteLine($"{i + 1}. {p.Name} - {p.GetTotalAssists()} assists");
            }
        }
    }
}
