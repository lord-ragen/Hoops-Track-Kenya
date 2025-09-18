using Hoops_Track_Kenya.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Hoops_Track_Kenya.ViewModels
{
    public class TeamsPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TeamGroup> GroupedTeams { get; set; }

        private Team _selectedTeam;
        public Team SelectedTeam
        {
            get => _selectedTeam;
            set
            {
                _selectedTeam = value;
                OnPropertyChanged();
            }
        }

        public TeamsPageViewModel()
        {
            LoadGroupedTeams();
        }

        private void LoadGroupedTeams()
        {
            var mensTeams = new List<Team>
            {
                new Team { Id = 1, Name = "NBK Phoenix", LogoUrl = "https://placehold.co/60x60?text=NBK", League = "Men" },
                new Team { Id = 2, Name = "Zetech Titans", LogoUrl = "https://placehold.co/60x60?text=ZT", League = "Men" }
            };

            var womensTeams = new List<Team>
            {
                new Team { Id = 3, Name = "Strath Queens", LogoUrl = "https://placehold.co/60x60?text=SQ", League = "Women" },
                new Team { Id = 4, Name = "Lakeside Ladies", LogoUrl = "https://placehold.co/60x60?text=LL", League = "Women" }
            };

            GroupedTeams = new ObservableCollection<TeamGroup>
            {
                new TeamGroup("Men's League", mensTeams),
                new TeamGroup("Women's League", womensTeams)
            };
        }

        // ✅ Method to load a team by Id
        public void LoadTeamById(int teamId)
        {
            SelectedTeam = GroupedTeams
                .SelectMany(group => group)
                .FirstOrDefault(t => t.Id == teamId);
        }

        // 🔔 INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
