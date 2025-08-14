using NUnit.Framework;
using Reqnroll;
using waracle.Support;

namespace waracle.StepDefinitions;

[Binding]
public class StepDefinitions : StepDefinitionsBase
{

    [StepDefinition("I log in with {string}")]
    public void LoginToSite(string user)
    {
        LoginToSiteWithPassword(user, Test.Env[Test.Password]);
    }
    
    [StepDefinition("I log in with {string} using password {string}")]
    public void LoginToSiteWithPassword(string user, string password)
    {
        LoginPage().NavigateTo();
        LoginPage().SetUsername(user);
        LoginPage().SetPassword(password);
        LoginPage().ClickLogin();
    }
    

    [StepDefinition("I am on the home page")]
    public void ValidateHomePageLoaded()
    {
        // check URL and page content?
        Assert.That(HomePage().Loaded(), Is.True);
    }

    [StepDefinition("I am on the login page")]
    public void ValidateOnLoginPage()
    {
        // check URL and page content?
        Assert.That(LoginPage().Loaded());
    }

    [StepDefinition("I can see the error message {string}")]
    public void CheckForErrorMessage(string error)
    {
        Assert.That(LoginPage().HasError(error),"Expected error not found");
    }


}
