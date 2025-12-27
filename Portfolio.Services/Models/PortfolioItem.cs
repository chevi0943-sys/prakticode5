using System;
using System.Collections.Generic;

namespace Portfolio.Services.Models // שים לב ל-namespace
{
    public class PortfolioItem
    {
        public string Name { get; set; }
        public string HtmlUrl { get; set; } // קישור לאתר ה-Repo
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public DateTimeOffset? LastCommit { get; set; } // מתי עדכנו פעם אחרונה
        public List<string> Languages { get; set; } = new List<string>();
    }
}