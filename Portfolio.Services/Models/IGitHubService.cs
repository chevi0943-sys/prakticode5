using Portfolio.Services.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public interface IGitHubService
    {
        Task<List<PortfolioItem>> GetPortfolio();
        Task<List<PortfolioItem>> SearchRepositories(string? repoName, string? language, string? user);
        Task<DateTimeOffset?> GetLastUserActivity();
    }
}