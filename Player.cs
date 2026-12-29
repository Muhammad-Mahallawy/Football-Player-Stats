using System.Collections;

namespace FootballStats
{
    // ABSTRACTION: "abstract" means you cannot write new Player().
    // Every real player must be an Outfielder or a Goalkeeper.
    public abstract class Player
    {
        // ENCAPSULATION: private fields, reached only through properties.
        private int id;
        private string name;
        private int age;
        private int jerseyNumber;
        private Team team;
        private ArrayList matches = new ArrayList();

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

        public int Age
        {
            get { return age; }
            set
            {
                // A value outside the range is ignored.
                if (value >= 15 && value <= 50)
                    age = value;
            }
        }

        public int JerseyNumber
        {
            get { return jerseyNumber; }
            set
            {
                if (value >= 1 && value <= 99)
                    jerseyNumber = value;
            }
        }

        public Team Team
        {
            get { return team; }
            set { team = value; }
        }

        public ArrayList Matches
        {
            get { return matches; }
            set { matches = value; }
        }

        // A constructor is NOT inherited. Subclasses call this one with base(...).
        public Player(int id, string name, int age, int jerseyNumber, Team team)
        {
            Id = id;
            Name = name;
            Age = age;
            JerseyNumber = jerseyNumber;
            Team = team;
        }

        // ABSTRACT method: no body here, every subclass MUST override it.
        public abstract string GetRoleDetails();

        // Normal methods: written once, INHERITED by both subclasses.
        public void AddMatch(MatchStats match)
        {
            matches.Add(match);
        }

        public int GetTotalGoals()
        {
            int total = 0;
            // ArrayList stores objects; foreach casts each one to MatchStats.
            foreach (MatchStats match in matches)
                total += match.Goals;
            return total;
        }

        public int GetTotalAssists()
        {
            int total = 0;
            foreach (MatchStats match in matches)
                total += match.Assists;
            return total;
        }

        public int GetTotalMinutes()
        {
            int total = 0;
            foreach (MatchStats match in matches)
                total += match.Minutes;
            return total;
        }

        public string GetSummary()
        {
            // GetRoleDetails() runs the SUBCLASS version: POLYMORPHISM.
            return $"#{Id} {Name} | Age {Age} | Shirt {JerseyNumber} | {Team.Name}\n" +
                   $"   {GetRoleDetails()}\n" +
                   $"   Matches {Matches.Count}, Goals {GetTotalGoals()}, " +
                   $"Assists {GetTotalAssists()}, Minutes {GetTotalMinutes()}";
        }
    }
}
