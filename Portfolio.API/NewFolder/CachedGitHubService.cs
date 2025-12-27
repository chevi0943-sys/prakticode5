using Microsoft.Extensions.Caching.Memory;
using Portfolio.Services; // הפניה לפרויקט השירותים
using Portfolio.Services.Models;

namespace Portfolio.API.Services
{
    // המחלקה הזו מממשת את אותו ממשק בדיוק!
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService; // השירות המקורי (האמיתי)
        private readonly IMemoryCache _cache; // המנגנון של הזיכרון

        // בנאי שמקבל את השירות המקורי ואת ה-Cache
        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        public async Task<List<PortfolioItem>> GetPortfolio()
        {
            string portfolioKey = "PortfolioData";
            string timeKey = "PortfolioLastFetchTime";

            // 1. נבדוק מתי הייתה הפעילות האחרונה ב-GitHub (קריאה מהירה וקלה)
            var lastGitHubActivity = await _innerService.GetLastUserActivity();

            // 2. נבדוק אם יש לנו מידע ב-Cache
            bool isCacheExists = _cache.TryGetValue(portfolioKey, out List<PortfolioItem>? cachedPortfolio);
            _cache.TryGetValue(timeKey, out DateTimeOffset? lastFetchTime);

            // 3. תנאי השימוש ב-Cache:
            // א. המידע קיים בזיכרון
            // ב. וגם - לא הייתה שום פעילות ב-GitHub מאז הפעם האחרונה שמשכנו נתונים
            if (isCacheExists && lastGitHubActivity != null && lastFetchTime != null && lastGitHubActivity <= lastFetchTime)
            {
                // המידע בזיכרון עדיין רלוונטי!
                return cachedPortfolio;
            }

            // 4. אם הגענו לפה - המידע ישן או לא קיים. נביא מידע מלא מחדש.
            var freshResult = await _innerService.GetPortfolio();

            // 5. נשמור בזיכרון את המידע החדש + את הזמן הנוכחי
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // אפשר לשמור להרבה זמן, כי אנחנו חכמים עכשיו!

            _cache.Set(portfolioKey, freshResult, cacheOptions);
            _cache.Set(timeKey, DateTimeOffset.UtcNow, cacheOptions); // שומרים את זמן העדכון

            return freshResult;
        }

        // אל תשכח לממש גם את הפונקציה החדשה שיצרנו בממשק, אחרת הקוד לא יתקמפל
        // ה-Decorator פשוט מעביר את הבקשה לשירות הפנימי
        public async Task<DateTimeOffset?> GetLastUserActivity()
        {
            return await _innerService.GetLastUserActivity();
        }

        // את החיפוש אנחנו לא שומרים ב-Cache (כי כל חיפוש הוא שונה)
        // אז אנחנו פשוט מעבירים את הבקשה הלאה לשירות המקורי
        public async Task<List<PortfolioItem>> SearchRepositories(string? repoName, string? language, string? user)
        {
            return await _innerService.SearchRepositories(repoName, language, user);
        }
    }
}