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
        LoginPage().NavigateTo();
        LoginPage().setUsername(user);
        LoginPage().setPassword(Test.Env[Test.Password]);
        LoginPage().clickLogin();
    }

    [StepDefinition("I am on the home page")]
    public void ValidateHomePageLoaded()
    {
        Assert.That(HomePage().LoadedSuccessfully(),  Is.True);
    }

}
