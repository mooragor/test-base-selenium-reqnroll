using System;
using System.Linq;
using mphillips.Support;
using OpenQA.Selenium;

namespace mphillips.Page;

public class LoginPage : BasePage
{
    private readonly By _userField = By.Id("username");
    private readonly By _passwordField = By.Id("password");
    private readonly By _loginButton = By.Id("submit");
    private readonly By _errorMessages = By.CssSelector(".note--error li");
    
    public LoginPage(WebDriver driver)
    {
        Driver = driver;
    }
    public void NavigateTo()
    {
        Driver.Navigate().GoToUrl(Test.Env[Test.BASE_URL]);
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
        var errors = Driver.FindElements(_errorMessages);
        return errors.Any(x => x.Text.Contains(text));
    }
    
    public bool OnPage()
    {
        try
        {
            // Logic to check the page has loaded
            Driver.FindElement(_loginButton);
            Driver.FindElement(_userField);
            Driver.FindElement(_passwordField);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }

        return true;
    }

}




