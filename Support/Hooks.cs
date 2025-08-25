using System;
using Reqnroll;
using OpenQA.Selenium.Chrome;
using mphillips.StepDefinitions;
using OpenQA.Selenium;
using Reqnroll.BoDi;

namespace mphillips.Support;

[Binding]
public class Hooks(IObjectContainer objectContainer, ScenarioContext scenarioContext)
{
    private const string OutputSeparator = "=======================================================";
    private const int StepMaxTime = 20;
    private static DateTime _stepTimer;

    private IObjectContainer _objectContainer = objectContainer;
    private readonly ScenarioContext _scenarioContext = scenarioContext;
    private readonly DateTime _scenarioStartTime = DateTime.Now;
    private WebDriver _driver;


    [BeforeTestRun]
    public static void BeforeTestRun()
    {
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        Test.SetupEnv(_scenarioContext.ScenarioInfo.Title);

        Console.WriteLine(OutputSeparator);
        Console.WriteLine(_scenarioContext.ScenarioInfo.Title);
        Console.WriteLine(_scenarioStartTime);
        Console.WriteLine(OutputSeparator);
        
        // Initialize the webdriver
        _driver = DriverFactory.CreateDriver();
        StepDefinitionsBase.Driver = _driver;
        _objectContainer.RegisterInstanceAs(_driver); // required to allow teardown
    }
    
    [BeforeStep]
    public void BeforeStep()
    {
        _stepTimer = DateTime.Now;
    }
    
    [AfterStep]
    public void AfterStep()
    {
        var diff = DateTime.Now - _stepTimer;
        if (diff.TotalSeconds > StepMaxTime)
        {
            Console.WriteLine($"WARNING: Step took longer than {StepMaxTime} seconds: {diff.TotalSeconds:0.##}");
        }
    }

    [AfterScenario]
    public void AfterScenario(ScenarioContext context)
    {
        try
        {
            if (context.TestError != null)
                Console.WriteLine("Test failed: " + context.TestError);
        }
        finally
        {
            _driver.Quit();
        }
        
        Console.WriteLine(OutputSeparator);
    }
}