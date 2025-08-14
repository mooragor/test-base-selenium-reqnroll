using System.Threading;
using Reqnroll;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium.Chrome;
using waracle.StepDefinitions;

namespace waracle.Support;

[Binding]
public class Hooks
{
    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        // Read config
        var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json", false, true);
        
        foreach (var keyValuePair in builder.Build().AsEnumerable())
        {
            Test.Env.Add(keyValuePair.Key, keyValuePair.Value);
        }
    }

    [BeforeScenario]
    public static void BeforeScenario()
    {
        // Initialize the webdriver
        StepDefinitionsBase.Driver = new ChromeDriver();
    }

    [AfterScenario]
    public static void AfterScenario()
    {
        // TODO: Take screenshot if failed
        StepDefinitionsBase.Driver!.Quit();
    }
}