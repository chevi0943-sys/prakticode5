
namespace Portfolio.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // טעינת ההגדרות מה-Configuration למחלקה
            builder.Services.Configure<Portfolio.Services.GitHubSettings>(
                builder.Configuration.GetSection("GitHubSettings"));

            // Add services to the container.
            // הוספת השירות למערכת (Dependency Injection)
            // 1. הפעלת מנגנון ה-Cache של .NET
            builder.Services.AddMemoryCache();

            // 2. רישום השירות המקורי
            builder.Services.AddScoped<Portfolio.Services.IGitHubService, Portfolio.Services.GitHubService>();

            // 3. שימוש ב-Scrutor כדי "לקשט" (Decorate) את השירות המקורי עם ה-Cache
            // המשמעות: קח את IGitHubService ותעטוף אותו ב-CachedGitHubService
            builder.Services.Decorate<Portfolio.Services.IGitHubService, Portfolio.API.Services.CachedGitHubService>();
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
