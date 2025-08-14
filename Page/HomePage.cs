using OpenQA.Selenium;

namespace waracle.Page;

public class HomePage : BasePage
{

    private readonly By _burgerMenu = By.Id("react-burger-menu-btn");
    
    public HomePage(WebDriver driver)
    {
        Driver = driver;
    }

    public bool Loaded()
    {
        try
        {
            Driver.FindElement(_burgerMenu);
            // and whatever other elements you want to verify
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        return true;
    }
    
}