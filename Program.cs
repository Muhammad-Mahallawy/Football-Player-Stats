namespace FootballStats
{
    public class Program
    {
        // Main only creates the objects and starts the menu.
        public static void Main(string[] args)
        {
            LeagueManager league = new LeagueManager();
            league.LoadSampleData();
            ConsoleMenu menu = new ConsoleMenu(league);
            menu.Run();
        }
    }
}
