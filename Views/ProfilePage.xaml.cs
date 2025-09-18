using Hoops_Track_Kenya.ViewModels;
namespace Hoops_Track_Kenya.Views;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
        BindingContext = new ProfileViewModel();
    }
}

[QueryProperty(nameof(TeamId), "teamId")]
public partial class TeamsPage : ContentPage
{
    public int TeamId { get; set; }

    public TeamsPage()
    {
        InitializeComponent();
        BindingContext = new TeamsPageViewModel();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        ((TeamsPageViewModel)BindingContext).LoadTeamById(TeamId);
    }
}