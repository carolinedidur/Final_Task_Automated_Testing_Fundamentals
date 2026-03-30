using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CoreLayer
{
    public static class Configuration
    {
        public static string BrowserType { get; private set; } = string.Empty;

        public static string ApplicationUrl { get; private set; } = string.Empty;

        public static string TestDataPath { get; private set; } = string.Empty;

        public static Data.TestData TestData { get; private set; } = null!;

        static Configuration()
        {
            Init();
        }

        public static void Init()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            BrowserType = configuration["BrowserType"] ?? "Chrome";
            ApplicationUrl = configuration["ApplicationUrl"] ?? string.Empty;
            
            var partialPath = configuration["TestDataPath"] ?? string.Empty;
            TestDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, partialPath);

            var json = File.ReadAllText(TestDataPath);
            TestData = JsonSerializer.Deserialize<Data.TestData>(json) ?? throw new InvalidOperationException("TestData.json could not be deserialized. Please check the file content.");

            TestData.ValidUser.Email = $"test_{Guid.NewGuid()}@gmail.com";
            TestData.ValidUser.LoginName = $"user{Guid.NewGuid().ToString("N")[..8]}";
        }
    }
}
