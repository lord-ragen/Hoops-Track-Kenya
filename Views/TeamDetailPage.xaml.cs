using Hoops_Track_Kenya.Models;

namespace Hoops_Track_Kenya.Views
{
    [QueryProperty(nameof(TeamNameValue), "teamName")]
    [QueryProperty(nameof(LogoUrlValue), "logoUrl")]
    [QueryProperty(nameof(LeagueValue), "league")]
    public partial class TeamDetailPage : ContentPage
    {
        public string TeamNameValue
        {
            set => TeamName.Text = Uri.UnescapeDataString(value);
        }

        public string LogoUrlValue
        {
            set => TeamLogo.Source = Uri.UnescapeDataString(value);
        }

        public string LeagueValue
        {
            set => TeamLeague.Text = Uri.UnescapeDataString(value);
        }

        public TeamDetailPage()
        {
            InitializeComponent();
        }
    }
}
