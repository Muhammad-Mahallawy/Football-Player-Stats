namespace FootballStats
{
    public class Team
    {
        private int id;
        private string name;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Team(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
