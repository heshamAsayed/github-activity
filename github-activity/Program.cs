using github_activity.Models;
using github_activity.Utils;

namespace github_activity
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //var userName = args[1];

            if (args.Length == 0)
            {
                Console.WriteLine("Usage: github-activity <username>");
                return;
            }

            var userName = args[0];

            int limit = 10;
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] == "--limit" && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int parsedLimit))
                    {
                        limit = parsedLimit;
                    }
                }
            }



            if (userName == null)
            {
                Console.WriteLine("Please provide a GitHub username as an argument.");
                return;
            }


            var httpClient = new HttpClient();
            var service = new Service.GitHubService(httpClient);
            List<GitHubEvent> gitHubEvents;
            try
            {
                gitHubEvents = await service.GetUserActivityAsync(userName);


                if (gitHubEvents == null)
                {
                    Console.WriteLine("No recent activity found.");
                    return;
                }

                foreach (var ev in gitHubEvents.Take(limit))
                {
                    var output = EventFormatter.FormatEvent(ev);
                    Console.WriteLine("- " + output);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching GitHub activity: {ex.Message}");
                return;
            }

        }
    }
}
