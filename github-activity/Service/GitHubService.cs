using github_activity.Models;
using System.Text.Json;
namespace github_activity.Service
{
    internal class GitHubService
    {
        private readonly HttpClient _httpClient;
        public GitHubService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        internal async Task<List<GitHubEvent>> GetUserActivityAsync(string username)
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubActivityApp");
            var response = await _httpClient.GetAsync($"https://api.github.com/users/{username}/events");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new Exception("User not found");
            if (!response.IsSuccessStatusCode)
                throw new Exception("Error fetching data");

            var json = await response.Content.ReadAsStringAsync();


            var events = JsonSerializer.Deserialize<List<GitHubEvent>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return events ?? new List<GitHubEvent>();
        }
    }
}
