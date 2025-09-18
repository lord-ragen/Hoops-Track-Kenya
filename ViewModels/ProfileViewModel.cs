using Hoops_Track_Kenya.Models;
using Hoops_Track_Kenya.Data;
using System.Collections.ObjectModel;


namespace Hoops_Track_Kenya.ViewModels
{
    public class ProfileViewModel
    {
        public ObservableCollection<Profile> Profile { get; set; }

        public ProfileViewModel()
        {
            var singleUser = MockDataService.GetProfile();
            Profile = new ObservableCollection<Profile> { singleUser };
        }
    }
}
