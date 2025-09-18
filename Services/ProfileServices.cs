using Hoops_Track_Kenya.Models;

namespace Hoops_Track_Kenya.Services
{
    public interface IProfileService
    {
        Task<PlayerProfile> GetProfileAsync(int userId);
        Task SaveProfileAsync(PlayerProfile profile);
    }

    public interface ISettingsService
    {
        Task<AppSettings> GetSettingsAsync();
        Task SaveSettingsAsync(AppSettings settings);
    }

    // Example In-Memory / Mock Implementation (Replace with EF Core/SQLite)
    public class ProfileService : IProfileService
    {
        private PlayerProfile _mockProfile = new PlayerProfile
        {
            Id = 1,
            FullName = "Thomas Ragen",
            Email = "thomasragen@example.com",
            Team = "NBK Phoenix",
            Role = "Point Guard",
            PhoneNumber = "+254726297777",
            Avatar = "https://placehold.co/100x100?text=TR",
            Height = 180,
            Weight = 78,
            Age = 26
        };

        public Task<PlayerProfile> GetProfileAsync(int userId) => Task.FromResult(_mockProfile);

        public Task SaveProfileAsync(PlayerProfile profile)
        {
            _mockProfile = profile;
            return Task.CompletedTask;
        }
    }

    public class SettingsService : ISettingsService
    {
        private AppSettings _settings = new AppSettings
        {
            NotificationsEnabled = true,
            DarkModeEnabled = false,
            AutoSyncEnabled = true,
            LocationTrackingEnabled = false
        };

        public Task<AppSettings> GetSettingsAsync() => Task.FromResult(_settings);

        public Task SaveSettingsAsync(AppSettings settings)
        {
            _settings = settings;
            return Task.CompletedTask;
        }
    }
}
