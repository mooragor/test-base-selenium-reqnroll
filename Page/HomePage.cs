using OpenQA.Selenium;

namespace waracle.Page;

public class HomePage : BasePage
{

    public HomePage(WebDriver driver)
    {
        Driver = driver;
    }

    public bool LoadedSuccessfully()
    {
        try
        {
            Driver.FindElement(By.Id("react-burger-menu-btn"));
            // and whatever other elements you want to verify
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        return true;
    }
    
}