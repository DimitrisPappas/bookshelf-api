using Bookshelf.Utility;

namespace Bookshelf
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Open Bookshelf");
            Console.WriteLine($"\nDeveloper token: \n{JwtGenerator.DeveloperToken()}\n");
            Console.WriteLine($"User token: \n{JwtGenerator.UserToken()}\n");
            Console.WriteLine($"Unknown token: \n{JwtGenerator.UnknownToken()}\n");
            Console.WriteLine($"Expired token: \n{JwtGenerator.ExpiredToken()}\n");
            CreateHostBuilder(args).Build().Run();
            Console.WriteLine("Close Bookshelf");
        }
    
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}