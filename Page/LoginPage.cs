using System.Linq;
using OpenQA.Selenium;
using waracle.Support;

namespace waracle.Page;

public class LoginPage : BasePage
{
    private readonly By _userField = By.Id("user-name");
    private readonly By _passwordField = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    
    public LoginPage(WebDriver driver)
    {
        Driver = driver;
    }
    public void NavigateTo()
    {
        Driver.Navigate().GoToUrl(Test.Env[Test.BaseUrl]);
    }

    public void SetUsername(string username)
    {
        Driver.FindElement(_userField).SendKeys(username);
    }
    
    public void SetPassword(string password)
    {
        Driver.FindElement(_passwordField).SendKeys(password);
    }

    public void ClickLogin()
    {
        Driver.FindElement(_loginButton).Click();
    }

    public bool HasError(string text)
    {
        var errors = Driver.FindElements(By.CssSelector("h3[data-test=\"error\"]"));
        return errors.Any(x => x.Text.Contains(text));
    }
    
    public bool Loaded()
    {
        try
        {
            Driver.FindElement(_userField);
            Driver.FindElement(_passwordField);
            Driver.FindElement(_loginButton);
            // and whatever other elements you want to verify
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        return true;
    }    
}




