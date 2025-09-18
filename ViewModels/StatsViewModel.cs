using Hoops_Track_Kenya.Data;
using System.Collections.ObjectModel;
using Hoops_Track_Kenya.Models;        
using Hoops_Track_Kenya.ViewModels;    


namespace Hoops_Track_Kenya.ViewModels
{
    public class StatsViewModel : BaseViewModel
    {
        public ObservableCollection<Stats> PlayerStats { get; set; }

        public StatsViewModel()
        {
            PlayerStats = new ObservableCollection<Stats>(MockDataService.GetPlayerStats());
        }
    }
}
