using Hoops_Track_Kenya.Models;
using System.Collections.ObjectModel;

namespace Hoops_Track_Kenya.ViewModels
{
    public class HomePageViewModel
    {
        public ObservableCollection<string> InstagramPhotos { get; set; }
        public ObservableCollection<BlogPost> BlogPosts { get; set; }
        public bool IsAdmin { get; set; } = true; // Simulate admin login

        public HomePageViewModel()
        {
            InstagramPhotos = new ObservableCollection<string>
            {
                "https://placehold.co/300x200?text=IG1",
                "https://placehold.co/300x200?text=IG2",
                "https://placehold.co/300x200?text=IG3"
            };

            BlogPosts = new ObservableCollection<BlogPost>
            {
                new BlogPost
                {
                    Title = "🏀 Zetech vs NBK – Game Recap",
                    Id = "https://placehold.co/150x100?text=Recap",
                    Content = "Full game analysis and highlights go here..."
                },
                new BlogPost
                {
                    Title = "🔥 MVP of the Week: Thomas Ragen",
                    Id = "https://placehold.co/150x100?text=MVP",
                    Content = "Detailed MVP breakdown..."
                }
            };
        }
    }
}
