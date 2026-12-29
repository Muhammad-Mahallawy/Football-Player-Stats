namespace FootballStats
{
    // INHERITANCE: ":" means an Outfielder IS A Player.
    public class Outfielder : Player
    {
        // Only outfielders have this, so it lives here and not in Player.
        private string position;

        public string Position
        {
            get { return position; }
            set { position = value; }
        }

        // base(...) sends the shared data to the Player constructor first.
        public Outfielder(int id, string name, int age, int jerseyNumber,
                          Team team, string position)
            : base(id, name, age, jerseyNumber, team)
        {
            Position = position;
        }

        // "override" replaces the abstract method of the parent.
        public override string GetRoleDetails()
        {
            return "Outfielder - " + Position;
        }
    }
}
