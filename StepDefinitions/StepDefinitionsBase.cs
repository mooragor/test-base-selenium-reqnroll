using mphillips.Page;
using OpenQA.Selenium;
using mphillips.Support;

namespace mphillips.StepDefinitions;

public class StepDefinitionsBase
{
    public static WebDriver Driver;

    private LoginPage _loginPage;
    private HomePage _homePage;
    
    public LoginPage LoginPage()
    {
        return _loginPage ??= new LoginPage(Driver);
    }
    public HomePage HomePage()
    {
        return _homePage ??= new HomePage(Driver);
    }
}