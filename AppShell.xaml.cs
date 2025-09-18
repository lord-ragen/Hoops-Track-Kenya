namespace Hoops_Track_Kenya
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            SetHomeAsDefault();
        }

        private void SetHomeAsDefault()
        {
            foreach (var item in Items)
            {
                if (item.Route == "home")
                {
                    CurrentItem = item;
                    break;
                }
            }
        }
    }
}
