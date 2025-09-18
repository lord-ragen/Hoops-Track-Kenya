using Hoops_Track_Kenya.Models;

namespace Hoops_Track_Kenya.Views
{
    public partial class TeamsPage : ContentPage
    {


        private async void OnTeamSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Team selectedTeam)
            {
                var route = $"teamDetail?teamName={Uri.EscapeDataString(selectedTeam.Name)}" +
                            $"&logoUrl={Uri.EscapeDataString(selectedTeam.LogoUrl)}" +
                            $"&league={Uri.EscapeDataString(selectedTeam.League)}";

                await Shell.Current.GoToAsync(route);

                ((CollectionView)sender).SelectedItem = null; // Deselect
            }
        }
    }
}
