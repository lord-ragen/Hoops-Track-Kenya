using Hoops_Track_Kenya.Models;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoops_Track_Kenya.Data
{
    public static class MockDataService
    {
        public static List<Team> GetTeams()
        {
            return new List<Team>
            {
                new Team { Id = 1, Name = "NBK Phoenix", LogoUrl = "nbk.png" },
                new Team { Id = 2, Name = "Zetech Titans", LogoUrl = "zetech.png" },
                new Team { Id = 3, Name = "Lakeside", LogoUrl = "lakeside.png" },
            };
        }

        public static List<Fixture> GetFixtures()
        {
            return new List<Fixture>
            {
                new Fixture { Id = 1, HomeTeam = "NBK Phoenix", AwayTeam = "Zetech Titans", GameTime = DateTime.Now.AddDays(2), Venue = "Nyayo Stadium" },
                new Fixture { Id = 2, HomeTeam = "Lakeside", AwayTeam = "Blazers", GameTime = DateTime.Now.AddDays(3), Venue = "Kasarani Arena" },
            };
        }

        public static List<BlogPost> GetBlogPosts()
        {
            return new List<BlogPost>
            {
                new BlogPost { Id = "1", Title = "NBK vs Zetech Recap", Content = "NBK edged out Zetech 68-65...", PublishedDate = DateTime.Now }
            };
        }

        public static Profile GetProfile()
        {
            return new Profile
            {
                Id = 1,
                FullName = "Thomas Ragen",
                Role = "Point Guard",
                Team = "NBK Phoenix"
            };
        }

        public static List<Stats> GetPlayerStats()
        {
            return new List<Stats>
            {
                new Stats
                {
                    PlayerName = "Thomas Ragen",
                    GameDate = DateTime.ParseExact("2025-06-10", "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Opponent = "Zetech Titans",
                    Points = 18,
                    Assists = 6,
                    Rebounds = 4,
                    Steals = 2,
                    Blocks = 1,
                    Turnovers = 3,
                    Fouls = 2,
                    MinutesPlayed = 28
                },
                new Stats
                {
                    PlayerName = "Ser Dervous",
                    GameDate = DateTime.ParseExact("2025-06-10", "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Opponent = "KCA Blazers",
                    Points = 12,
                    Assists = 9,
                    Rebounds = 3,
                    Steals = 1,
                    Blocks = 0,
                    Turnovers = 2,
                    Fouls = 1,
                    MinutesPlayed = 26
                },
                new Stats
                {
                    PlayerName = "War Priest",
                    GameDate = DateTime.ParseExact("2025-06-10", "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Opponent = "Lakeside",
                    Points = 21,
                    Assists = 4,
                    Rebounds = 7,
                    Steals = 3,
                    Blocks = 2,
                    Turnovers = 1,
                    Fouls = 3,
                    MinutesPlayed = 30
                }
            };
        }

    }
}
