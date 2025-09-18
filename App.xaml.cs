namespace Hoops_Track_Kenya
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set initial icon color based on theme
            UpdateIconColor();
            RequestedThemeChanged += (s, e) => UpdateIconColor();

            MainPage = new AppShell();
        }

        void UpdateIconColor()
        {
            var newColor = RequestedTheme == AppTheme.Dark ? Colors.White : Colors.Black;

            if (Resources.ContainsKey("IconColor"))
                Resources["IconColor"] = newColor;
        }

    }
}
