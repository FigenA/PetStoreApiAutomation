using Microsoft.Extensions.Configuration;

public static class ConfigManager
{
    public static string ApiUrl;
    public static int TimeoutAsSeconds;

    static ConfigManager()
    {
        var env = TestContext.Parameters.Get("Environment");

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .Build();

        ApiUrl = config.GetValue<string>("ApiUrl");

        TimeoutAsSeconds = config.GetValue<int>("TimeoutAsSeconds");
    }
}
