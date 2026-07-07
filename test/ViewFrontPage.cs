using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace test;

public class ViewFrontPage
{
    private static IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
    }

    [TearDown]
    public void Teardown()
    {
        driver.Quit();
    }

    [Test]
    public void TestFrontPage()
    {
        //  Open the nopCommerce home page
        driver.Navigate().GoToUrl("http://localhost:90");

        //  Verify the page title
        Assert.That(driver.Title, Does.Contain("nopCommerce demo store"));

        //  Verify the logo alt text
        IWebElement logo = driver.FindElement(By.CssSelector("img.logo"));
        Assert.That(logo.GetAttribute("alt"), Is.EqualTo("Your store name"));
    }
}