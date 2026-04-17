using github_activity.Models;

namespace github_activity.Utils
{
    internal static class EventFormatter
    {
        internal static string FormatEvent(GitHubEvent ev)
        {
            //switch (gitHubEvent.Type)
            //{
            //    case "PushEvent":
            //        return $"Pushed {gitHubEvent.Payload.Size} commits to {gitHubEvent.Repo.Name}";
            //    case "PullRequestEvent":
            //        return $"Pull request in {gitHubEvent.Repo.Name}";
            //    case "IssuesEvent":
            //        return $"Opened a new issue in {gitHubEvent.Repo.Name}";
            //    case "WatchEvent":
            //        return $"Started watching {gitHubEvent.Repo.Name}";
            //    default:
            //        return $"Did { gitHubEvent.Type} in { gitHubEvent.Repo.Name}";
            //}

            return ev.Type switch
            {
                "PushEvent" => $"Pushed {ev.Payload?.Size ?? 0} commits to {ev.Repo?.Name}",
                "PullRequestEvent" => $"Opened a pull request in {ev.Repo?.Name}",
                "IssuesEvent" => $"Opened a new issue in {ev.Repo?.Name}",
                "WatchEvent" => $"Starred {ev.Repo?.Name}",
                _ => $"Did {ev.Type} in {ev.Repo?.Name}"
            };
        }
    }
}
