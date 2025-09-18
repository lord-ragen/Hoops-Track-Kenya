using Hoops_Track_Kenya.Models;
using Hoops_Track_Kenya.Data;
using System.Collections.ObjectModel;

namespace Hoops_Track_Kenya.ViewModels
{
    public class FixturesViewModel
    {
        public ObservableCollection<Fixture> Fixtures { get; set; }

        public FixturesViewModel()
        {
            Fixtures = new ObservableCollection<Fixture>(MockDataService.GetFixtures());
        }
    }
}
