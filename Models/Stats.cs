namespace Hoops_Track_Kenya.Models
{
    public class Stats
    {
        public string PlayerName { get; set; } = string.Empty;   
        public int Points { get; set; }
        public int Rebounds { get; set; }
        public int Assists { get; set; }

        public DateTime GameDate { get; set; }
        public string Opponent { get; set; } = string.Empty;
        public int Steals { get; set; }
        public int Blocks { get; set; }
        public int Turnovers { get; set; }
        public int Fouls { get; set; }
        public int MinutesPlayed { get; set; }
    }
}
