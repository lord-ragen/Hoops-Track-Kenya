using Hoops_Track_Kenya.Models;
using Microsoft.Maui.Controls;

namespace Hoops_Track_Kenya.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void OnReadMoreClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var blogPost = button?.BindingContext as BlogPost;

            if (blogPost != null)
            {
                await DisplayAlert(blogPost.Title, blogPost.Content, "Close");
            }
        }
    }
}
