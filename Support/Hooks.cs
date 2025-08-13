using System.Threading;
using Reqnroll;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium.Chrome;
using waracle.StepDefinitions;

namespace waracle.Support;

[Binding]
public class Hooks
{
    [BeforeScenario]
    public static void BeforeScenario()
    {
        var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json", false, true);
        
        foreach (var keyValuePair in builder.Build().AsEnumerable())
        {
            Test.Env.Add(keyValuePair.Key, keyValuePair.Value);
        }
        
        // Initialize the webdriver
        StepDefinitionsBase.Driver = new ChromeDriver();
    }
    
    [AfterScenario]
    public static void AfterScenario()
    {
        StepDefinitionsBase.Driver!.Quit();
    }
}