using Hoops_Track_Kenya.Models;
using System;

namespace Hoops_Track_Kenya.Views
{
    public partial class StatsPage : ContentPage
    {
        public StatsPage()
        {
            InitializeComponent();
        }

        private async void OnStatSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Stats selectedStat)
            {
                var route = $"playerProfile?" +
                    $"name={Uri.EscapeDataString(selectedStat.PlayerName)}" +
                    $"points={selectedStat.Points}" +
                    $"assists={selectedStat.Assists}" +
                    $"rebounds={selectedStat.Rebounds}" +
                    $"steals={selectedStat.Steals}" +
                    $"blocks={selectedStat.Blocks}" +
                    $"minutes={selectedStat.MinutesPlayed}" +
                    $"turnovers={selectedStat.Turnovers}" +
                    $"fouls={selectedStat.Fouls}" +
                    $"date={Uri.EscapeDataString(selectedStat.GameDate.ToString("o"))}" +
                    $"opponent={Uri.EscapeDataString(selectedStat.Opponent)}";

                await Shell.Current.GoToAsync(route);
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
