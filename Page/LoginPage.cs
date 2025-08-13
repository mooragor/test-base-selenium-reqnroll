using OpenQA.Selenium;
using waracle.Support;

namespace waracle.Page;

public class LoginPage : BasePage
{
    public LoginPage(WebDriver driver)
    {
        Driver = driver;
    }
    public void NavigateTo()
    {
        Driver.Navigate().GoToUrl(Test.Env[Test.BaseUrl]);
    }

    public void setUsername(string username)
    {
        Driver.FindElement(By.Id("user-name")).SendKeys(username);
    }
    
    public void setPassword(string password)
    {
        Driver.FindElement(By.Id("password")).SendKeys(password);
    }

    public void clickLogin()
    {
        Driver.FindElement(By.Id("login-button")).Click();
    }
}




