using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace mphillips.Support;

public static class Test
{
    public const string BASE_URL = "BASE_URL";
    public const string TIMESTAMP = "TIMESTAMP";
    public const string TEST_DIR = "TEST_DIR"; // Folder name for this test's output (timestamp + sanitised scenario name)
    public const string TEST_PATH = "TEST_PATH"; // Full path to TEST_DIR
    public const string BROWSER = "BROWSER";
    
    public static Dictionary<string, string> Env = new Dictionary<string, string>();

    public static void SetupEnv(string scenarioTitle)
    {
        // Read config
        var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .AddEnvironmentVariables();

        
        // convert to dictionary for ease of use
        foreach (var keyValuePair in builder.Build().AsEnumerable())
        {
            Env.Add(keyValuePair.Key, keyValuePair.Value);
        }

        Env[TIMESTAMP] = Timestamp();
        Env[TEST_DIR] = $"{Env[TIMESTAMP]}-{SanitizeScenarioName(scenarioTitle)}";
        Env[TEST_PATH] = Directory.CreateDirectory(Path.Combine("Results", Env[TEST_DIR])).FullName;
    }

    

    // Turn the scenario name into a safe folder name
    private static string SanitizeScenarioName(string name)
    {
        
        name = name.Replace(" ", ""); // remove spaces
        name = string.Join("", name.Split(Path.GetInvalidFileNameChars())); // remove invalid filename chars
        if (name.Length > 30)
            name = name.Substring(0, 30); // truncate to reasonable length
        
        return name;
    }


    private static string Timestamp()
    {
        return DateTime.Now.ToString("MM'-'dd'T'HH'_'mm'_'ss'_'fff");
    }
}