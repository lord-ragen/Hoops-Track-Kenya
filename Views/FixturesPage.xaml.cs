using Hoops_Track_Kenya.Models;
using System;

namespace Hoops_Track_Kenya.Views
{
    public partial class FixturesPage : ContentPage
    {
        public FixturesPage()
        {
            InitializeComponent();
        }

        private async void OnFixtureSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Fixture selectedFixture)
            {
                var route = $"fixtureDetail?" +
                    $"home={Uri.EscapeDataString(selectedFixture.HomeTeam)}" +
                    $"away={Uri.EscapeDataString(selectedFixture.AwayTeam)}" +
                    $"homeLogo={Uri.EscapeDataString(selectedFixture.HomeLogoUrl)}" +
                    $"awayLogo={Uri.EscapeDataString(selectedFixture.AwayLogoUrl)}" +
                    $"date={Uri.EscapeDataString(selectedFixture.GameTime.ToString("o"))}" +
                    $"venue={Uri.EscapeDataString(selectedFixture.Venue)}";

                await Shell.Current.GoToAsync(route);
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
