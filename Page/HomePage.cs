using OpenQA.Selenium;

namespace mphillips.Page;

public class HomePage : BasePage
{

    public HomePage(WebDriver driver)
    {
        Driver = driver;
    }

    public bool OnPage()
    {
        // Logic to check the page has loaded
        return false;
    }
}