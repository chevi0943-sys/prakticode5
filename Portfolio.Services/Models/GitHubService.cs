using Microsoft.Extensions.Options;
using Octokit; // שימוש בספרייה שהתקנו
using Portfolio.Services.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubSettings _settings;

        // בנאי: מקבל את ההגדרות ויוצר את החיבור ל-GitHub
        public GitHubService(IOptions<GitHubSettings> options)
        {
            _settings = options.Value;

            // 1. יצירת הקליינט עם שם האפליקציה
            _client = new GitHubClient(new ProductHeaderValue(_settings.ApplicationName));

            // 2. הזדהות באמצעות הטוקן (חשוב מאוד!)
            var tokenAuth = new Credentials(_settings.Token);
            _client.Credentials = tokenAuth;
        }

        public async Task<List<PortfolioItem>> GetPortfolio()
        {
            // שליפת כל ה-Repositories של המשתמש שהגדרנו
            var repos = await _client.Repository.GetAllForUser(_settings.UserName);

            var portfolio = new List<PortfolioItem>();

            foreach (var repo in repos)
            {
                // סינון בסיסי: נציג רק פרויקטים ציבוריים שיש להם תוכן
                // (אפשר להסיר את התנאי אם רוצים הכל)
                if (repo.Private) continue;

                // --- איסוף מידע נוסף (דורש קריאות נוספות ל-API) ---

                // 1. שליפת שפות הפיתוח של הפרויקט
                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);

                // 2. שליפת Pull Requests (נספור כמה יש)
                // שים לב: זה מביא רק PR פתוחים כברירת מחדל, אבל לצורך הדוגמה זה מצוין
                var pullRequests = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name);

                // יצירת האובייקט שלנו
                var item = new PortfolioItem
                {
                    Name = repo.Name,
                    Stars = repo.StargazersCount,
                    HtmlUrl = repo.HtmlUrl,
                    LastCommit = repo.PushedAt, // תאריך הדחיפה האחרונה
                    PullRequestsCount = pullRequests.Count,
                    Languages = languages.Select(l => l.Name).ToList()
                };

                portfolio.Add(item);
            }

            return portfolio;
        }

        public async Task<List<PortfolioItem>> SearchRepositories(string? repoName, string? language, string? user)
        {
            // 1. יצירת אובייקט בקשת חיפוש.
            // אם לא נשלח שם לחיפוש, נחפש כוכבית (הכל), אחרת נחפש את השם.
            var searchTerm = string.IsNullOrWhiteSpace(repoName) ? "*" : repoName;
            var request = new SearchRepositoriesRequest(searchTerm);

            // 2. הוספת פילטרים אופציונליים
            if (!string.IsNullOrWhiteSpace(user))
            {
                request.User = user;
            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                // Octokit דורש שפה מסוג Enum. ננסה להמיר את המחרוזת ל-Enum
                if (Enum.TryParse(typeof(Language), language, true, out var langEnum))
                {
                    request.Language = (Language)langEnum;
                }
            }

            // 3. ביצוע החיפוש ב-GitHub
            var searchResult = await _client.Search.SearchRepo(request);

            // 4. המרת התוצאות למודל שלנו (PortfolioItem)
            // שים לב: בחיפוש אנחנו מקבלים מידע חלקי יותר, ולכן לא נשלוף את כל השפות לכל פרויקט כדי לא להכביד
            return searchResult.Items.Select(repo => new PortfolioItem
            {
                Name = repo.Name,
                HtmlUrl = repo.HtmlUrl,
                Stars = repo.StargazersCount,
                LastCommit = repo.PushedAt,
                PullRequestsCount = 0, // בחיפוש כללי קשה להביא את הנתון הזה לכל תוצאה בלי להכביד מאוד
                Languages = new List<string> { repo.Language } // מביא רק את השפה המרכזית
            }).ToList();
        }

        public async Task<DateTimeOffset?> GetLastUserActivity()
        {
            // שולף את האירועים האחרונים שביצע המשתמש
            var events = await _client.Activity.Events.GetAllUserPerformed(_settings.UserName);

            // לוקח את האירוע הראשון (הכי חדש) ומחזיר את התאריך שלו
            // אם אין אירועים בכלל, מחזיר null
            return events.FirstOrDefault()?.CreatedAt;
        }
    }
}