using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace mphillips.Support;

public class DriverFactory
{
    public static WebDriver CreateDriver()
    {
        switch (Test.Env[Test.BROWSER])
        {
            
        }
        return new ChromeDriver();
    }
}