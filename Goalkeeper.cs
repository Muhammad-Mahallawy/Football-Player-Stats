namespace FootballStats
{
    public class Goalkeeper : Player
    {
        public Goalkeeper(int id, string name, int age, int jerseyNumber, Team team)
            : base(id, name, age, jerseyNumber, team)
        {
        }

        // Only goalkeepers make saves.
        public int GetTotalSaves()
        {
            int total = 0;
            // Matches is the public property: the parent's private field
            // "matches" is NOT accessible from a subclass.
            foreach (MatchStats match in Matches)
                total += match.Saves;
            return total;
        }

        public override string GetRoleDetails()
        {
            return "Goalkeeper - Saves " + GetTotalSaves();
        }
    }
}
