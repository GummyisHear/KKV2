using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting;

[TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
public class LecturerFrontendTests
{
    //unikaalne Guid mida hoitakse perekonnanime väljas, selle järgi leitakse test-objekt üles
    public static string thisRunGuid { get; set; } = string.Empty;

    private const string BaseUrl = "http://localhost:5117";
    private const string LecturersUrl = BaseUrl + "/Lecturers";

    // ---------------------------------------------------------------
    // CRUD testid (loomine, vaatamine, muutmine, kustutamine)
    // ---------------------------------------------------------------

    /// <summary>
    /// Test mis loob uue õpetaja unikaalse perekonnanimega ning kontrollib, et õpetaja ilmub Index tabelisse õigete andmetega.
    /// </summary>
    [Fact]
    [Order(1)]
    public void Should_CreateLecturer_FromFrontend()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            // tegevus
            driver.FindElement(By.Id("IndexCreateNewLecturer_BTN")).Click();
            WaitForElement(driver, "CU_Lecturer_FirstName");
            thisRunGuid = DataEntry_Lecturer(driver, "Mari", "Inglise keele õpetaja");
            driver.FindElement(By.Id("CU_Save_BTN")).Click();

            // kontroll
            WaitForElement(driver, "IndexTable");
            IWebElement? row = FindLecturerRow(driver, thisRunGuid);
            Assert.NotNull(row);
            Assert.Equal("Mari", row.FindElement(By.Id("IndexTableLecturerFirstName")).Text);
            Assert.Equal(thisRunGuid, row.FindElement(By.Id("IndexTableLecturerLastName")).Text);
            Assert.Equal("Inglise keele õpetaja", row.FindElement(By.Id("IndexTableLecturerQualifications")).Text);
            Assert.DoesNotContain("/Create", driver.Url);
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis avab varem loodud õpetaja andmete lehe ning kontrollib, et kõik väljad vastavad sisestatud andmetele.
    /// </summary>
    [Fact]
    [Order(2)]
    public void Should_ShowLecturerDetails_FromFrontend()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            // tegevus
            ClickRowAction(driver, thisRunGuid, "IndexTableLecturerDetails_BTN");
            WaitForElement(driver, "DD_Lecturer_FirstName");

            // kontroll
            Assert.Equal("Lecturer Details", driver.FindElement(By.TagName("h1")).Text);
            Assert.Equal("Mari", driver.FindElement(By.Id("DD_Lecturer_FirstName")).Text);
            Assert.Equal(thisRunGuid, driver.FindElement(By.Id("DD_Lecturer_LastName")).Text);
            Assert.Equal("Inglise keele õpetaja", driver.FindElement(By.Id("DD_Lecturer_Qualifications")).Text);
            Assert.Contains("/Lecturers/Details", driver.Url);
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis muudab varem loodud õpetaja eesnime ja kvalifikatsiooni ning kontrollib, et muudatused salvestati.
    /// Perekonnanimi (Guid) jääb samaks, et õpetajat saaks edasi leida.
    /// </summary>
    [Fact]
    [Order(3)]
    public void Should_UpdateLecturer_FromFrontend()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            ClickRowAction(driver, thisRunGuid, "IndexTableLecturerUpdate_BTN");
            WaitForElement(driver, "CU_Lecturer_FirstName");

            // tegevus
            ReplaceText(driver, "CU_Lecturer_FirstName", "Kati");
            ReplaceText(driver, "CU_Lecturer_Qualifications", "Saksa keele õpetaja");
            driver.FindElement(By.Id("CU_Save_BTN")).Click();

            // kontroll
            WaitForElement(driver, "IndexTable");
            IWebElement? row = FindLecturerRow(driver, thisRunGuid);
            Assert.NotNull(row);
            Assert.Equal("Kati", row.FindElement(By.Id("IndexTableLecturerFirstName")).Text);
            Assert.Equal("Saksa keele õpetaja", row.FindElement(By.Id("IndexTableLecturerQualifications")).Text);
            Assert.DoesNotContain("/Update", driver.Url);
        }
        finally
        {
            driver.Quit();
        }
    }

    // ---------------------------------------------------------------
    // Originaalsed kasutajaliidese testid
    // ---------------------------------------------------------------

    /// <summary>
    /// Test mis avab muutmise vaate, muudab välja väärtust, aga vajutab "Back" nuppu salvestamise asemel.
    /// Kontrollitakse, et õpetaja andmed jäid muutmata.
    /// </summary>
    [Fact]
    [Order(4)]
    public void Should_KeepLecturerUnchanged_WhenBackIsClickedInUpdateView()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            ClickRowAction(driver, thisRunGuid, "IndexTableLecturerUpdate_BTN");
            WaitForElement(driver, "CU_Lecturer_FirstName");

            // tegevus
            ReplaceText(driver, "CU_Lecturer_FirstName", "SeeNimiEiTohiSalvestuda");
            driver.FindElement(By.Id("CU_Cancel_BTN")).Click();

            // kontroll
            WaitForElement(driver, "IndexTable");
            IWebElement? row = FindLecturerRow(driver, thisRunGuid);
            Assert.NotNull(row);
            Assert.Equal("Kati", row.FindElement(By.Id("IndexTableLecturerFirstName")).Text);
            Assert.DoesNotContain("SeeNimiEiTohiSalvestuda", driver.PageSource);
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis avab avalehe ja liigub navigatsiooniribal oleva lingi "Õpetajad" kaudu õpetajate lehele.
    /// </summary>
    [Fact]
    [Order(5)]
    public void Should_OpenLecturersPage_FromNavbar()
    {
        // ülesseade
        IWebDriver driver = new FirefoxDriver();
        try
        {
            driver.Url = BaseUrl;
            WaitForElement(driver, "NavLecturers_BTN");

            // tegevus
            driver.FindElement(By.Id("NavLecturers_BTN")).Click();

            // kontroll
            WaitForElement(driver, "IndexTable");
            Assert.Contains("/Lecturers", driver.Url);
            Assert.Equal("Lecturers", driver.FindElement(By.TagName("h1")).Text);
            Assert.True(driver.FindElement(By.Id("IndexCreateNewLecturer_BTN")).Displayed);
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis proovib salvestada tühja vormi. Kontrollitakse, et kasutaja jääb loomise lehele,
    /// kohustuslike väljade juures kuvatakse veateated ja tabelisse ei lisandu uut rida.
    /// </summary>
    [Fact]
    [Order(6)]
    public void Should_NotCreateLecturer_WhenRequiredFieldsAreEmpty()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            int rowCountBefore = driver.FindElements(By.CssSelector("#IndexTable tbody tr")).Count;

            // tegevus
            driver.FindElement(By.Id("IndexCreateNewLecturer_BTN")).Click();
            WaitForElement(driver, "CU_Save_BTN");
            driver.FindElement(By.Id("CU_Save_BTN")).Click();

            // kontroll (veateated peavad ilmuma)
            new WebDriverWait(driver, TimeSpan.FromSeconds(10))
                .Until(d => d.FindElement(By.Id("CU_Lecturer_FirstName_Error")).Text.Length > 0);

            Assert.Equal("Create Lecturer", driver.FindElement(By.Id("CU_Lecturer_Title")).Text);
            Assert.NotEmpty(driver.FindElement(By.Id("CU_Lecturer_FirstName_Error")).Text);
            Assert.NotEmpty(driver.FindElement(By.Id("CU_Lecturer_LastName_Error")).Text);
            Assert.NotEmpty(driver.FindElement(By.Id("CU_Lecturer_Qualifications_Error")).Text);

            // kontroll (uut rida ei lisatud)
            driver.Url = LecturersUrl;
            WaitForElement(driver, "IndexTable");
            int rowCountAfter = driver.FindElements(By.CssSelector("#IndexTable tbody tr")).Count;
            Assert.Equal(rowCountBefore, rowCountAfter);
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis loob õpetaja eesti täpitähtede ja sidekriipsuga nimega ning kontrollib,
    /// et andmete lehel kuvatakse tähed täpselt samamoodi. Lõpuks test-objekt kustutatakse.
    /// </summary>
    [Fact]
    [Order(7)]
    public void Should_SaveEstonianCharacters_Correctly()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        string uniqueLastName = $"Šõškin-Ülemaa {Guid.NewGuid()}";
        try
        {
            // tegevus
            driver.FindElement(By.Id("IndexCreateNewLecturer_BTN")).Click();
            WaitForElement(driver, "CU_Lecturer_FirstName");
            driver.FindElement(By.Id("CU_Lecturer_FirstName")).SendKeys("Õie-Ärni");
            driver.FindElement(By.Id("CU_Lecturer_LastName")).SendKeys(uniqueLastName);
            driver.FindElement(By.Id("CU_Lecturer_Qualifications")).SendKeys("Eesti keel, ÄÖÜÕ");
            driver.FindElement(By.Id("CU_Save_BTN")).Click();
            WaitForElement(driver, "IndexTable");

            ClickRowAction(driver, uniqueLastName, "IndexTableLecturerDetails_BTN");
            WaitForElement(driver, "DD_Lecturer_FirstName");

            // kontroll
            Assert.Equal("Õie-Ärni", driver.FindElement(By.Id("DD_Lecturer_FirstName")).Text);
            Assert.Equal(uniqueLastName, driver.FindElement(By.Id("DD_Lecturer_LastName")).Text);
            Assert.Equal("Eesti keel, ÄÖÜÕ", driver.FindElement(By.Id("DD_Lecturer_Qualifications")).Text);
        }
        finally
        {
            DeleteLecturerIfExists(driver, uniqueLastName);
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis loob õpetaja koos mittekohustusliku UserID väärtusega ning kontrollib,
    /// et see väärtus salvestatakse ja kuvatakse andmete lehel.
    /// </summary>
    [Fact]
    [Order(8)]
    public void Should_ShowUserID_InDetailsView_WhenUserIDIsEntered()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        string uniqueLastName = Guid.NewGuid().ToString();
        string userId = $"user-{Guid.NewGuid():N}";
        try
        {
            // tegevus
            driver.FindElement(By.Id("IndexCreateNewLecturer_BTN")).Click();
            WaitForElement(driver, "CU_Lecturer_FirstName");
            driver.FindElement(By.Id("CU_Lecturer_FirstName")).SendKeys("Jaan");
            driver.FindElement(By.Id("CU_Lecturer_LastName")).SendKeys(uniqueLastName);
            driver.FindElement(By.Id("CU_Lecturer_Qualifications")).SendKeys("Vene keele õpetaja");
            driver.FindElement(By.Id("CU_Lecturer_UserID")).SendKeys(userId);
            driver.FindElement(By.Id("CU_Save_BTN")).Click();
            WaitForElement(driver, "IndexTable");

            ClickRowAction(driver, uniqueLastName, "IndexTableLecturerDetails_BTN");
            WaitForElement(driver, "DD_Lecturer_UserID");

            // kontroll
            Assert.Equal(userId, driver.FindElement(By.Id("DD_Lecturer_UserID")).Text);

            // kontroll (muutmise vorm on sama väärtusega eeltäidetud)
            driver.FindElement(By.Id("DetailsBack_BTN")).Click();
            WaitForElement(driver, "IndexTable");
            ClickRowAction(driver, uniqueLastName, "IndexTableLecturerUpdate_BTN");
            WaitForElement(driver, "CU_Lecturer_UserID");
            Assert.Equal(userId, driver.FindElement(By.Id("CU_Lecturer_UserID")).GetDomProperty("value"));
            Assert.Equal("Update Lecturer", driver.FindElement(By.Id("CU_Lecturer_Title")).Text);
        }
        finally
        {
            DeleteLecturerIfExists(driver, uniqueLastName);
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis avab olematu õpetaja Details, Update ja Delete lehe (juhuslik Guid).
    /// Kontrollitakse, et ühtegi neist vaadetest ei kuvata.
    /// </summary>
    [Fact]
    [Order(9)]
    public void Should_NotShowLecturerViews_ForNonExistingId()
    {
        // ülesseade
        IWebDriver driver = new FirefoxDriver();
        string missingId = Guid.NewGuid().ToString();
        try
        {
            // tegevus + kontroll
            driver.Url = $"{LecturersUrl}/Details/{missingId}";
            Assert.Empty(driver.FindElements(By.Id("DD_Lecturer_FirstName")));

            driver.Url = $"{LecturersUrl}/Update/{missingId}";
            Assert.Empty(driver.FindElements(By.Id("CU_Lecturer_FirstName")));

            driver.Url = $"{LecturersUrl}/Delete/{missingId}";
            Assert.Empty(driver.FindElements(By.Id("DeleteDelete_BTN")));
        }
        finally
        {
            driver.Quit();
        }
    }

    /// <summary>
    /// Test mis kustutab varem loodud õpetaja kustutamise vaate kaudu ning kontrollib,
    /// et kustutamise lehel on õige õpetaja ja pärast kustutamist teda tabelis enam ei ole.
    /// </summary>
    [Fact]
    [Order(10)]
    public void Should_DeleteLecturer_FromFrontend()
    {
        // ülesseade
        IWebDriver driver = TestSetup_NavigateToIndex();
        try
        {
            bool isObjectFoundBefore = FindLecturerRow(driver, thisRunGuid) != null;

            // tegevus
            ClickRowAction(driver, thisRunGuid, "IndexTableLecturerDelete_BTN");
            WaitForElement(driver, "DeleteDelete_BTN");
            Assert.Equal("Delete Lecturer", driver.FindElement(By.TagName("h1")).Text);
            Assert.Contains(thisRunGuid, driver.PageSource);
            driver.FindElement(By.Id("DeleteDelete_BTN")).Click();

            // kontroll
            WaitForElement(driver, "IndexTable");
            bool isObjectFoundAfter = FindLecturerRow(driver, thisRunGuid) != null;

            Assert.True(isObjectFoundBefore);
            Assert.False(isObjectFoundAfter);
        }
        finally
        {
            driver.Quit();
        }
    }

    //eof

    /// <summary>
    /// Otsib Index tabelist rea, mille perekonnanime veerus (id IndexTableLecturerLastName) on antud väärtus.
    /// </summary>
    /// <returns>Leitud tabeli rida või null kui rida ei leitud</returns>
    private static IWebElement? FindLecturerRow(IWebDriver driver, string lastName)
    {
        var rows = driver.FindElements(By.CssSelector("#IndexTable tbody tr"));
        foreach (var row in rows)
        {
            if (row.FindElement(By.Id("IndexTableLecturerLastName")).Text == lastName)
            {
                return row;
            }
        }
        return null;
    }

    /// <summary>
    /// Leiab õpetaja rea ning vajutab selles real antud id-ga tegevusnuppu (Details / Update / Delete).
    /// </summary>
    private static void ClickRowAction(IWebDriver driver, string lastName, string buttonId)
    {
        IWebElement? row = FindLecturerRow(driver, lastName);
        Assert.NotNull(row); //kui rida ei leita, ebaõnnestub test selge põhjusega
        row.FindElement(By.Id("IndexTableLecturerActions"))
            .FindElement(By.Id(buttonId)).Click();
    }

    /// <summary>
    /// Ootab (kuni 10 sekundit) kuni antud id-ga element on lehel olemas.
    /// </summary>
    private static void WaitForElement(IWebDriver driver, string id)
    {
        new WebDriverWait(driver, TimeSpan.FromSeconds(10))
            .Until(d => d.FindElements(By.Id(id)).Count > 0);
    }

    /// <summary>
    /// Tühjendab antud id-ga välja ja sisestab sinna uue väärtuse.
    /// </summary>
    private static void ReplaceText(IWebDriver driver, string id, string value)
    {
        IWebElement input = driver.FindElement(By.Id(id));
        input.Clear();
        input.SendKeys(value);
    }

    /// <summary>
    /// Sisestab loomise vormi õpetaja andmed, perekonnanimeks pannakse unikaalne Guid.
    /// </summary>
    /// <returns>Perekonnanime väljale sisestatud Guid stringina</returns>
    private static string DataEntry_Lecturer(IWebDriver driver, string firstName, string qualifications)
    {
        string generatedId = Guid.NewGuid().ToString();
        driver.FindElement(By.Id("CU_Lecturer_FirstName")).SendKeys(firstName);
        driver.FindElement(By.Id("CU_Lecturer_LastName")).SendKeys(generatedId);
        driver.FindElement(By.Id("CU_Lecturer_Qualifications")).SendKeys(qualifications);
        return generatedId;
    }

    /// <summary>
    /// Koristamiseks: kustutab testi käigus loodud õpetaja, kui see on tabelis olemas.
    /// </summary>
    private static void DeleteLecturerIfExists(IWebDriver driver, string lastName)
    {
        try
        {
            driver.Url = LecturersUrl;
            WaitForElement(driver, "IndexTable");
            if (FindLecturerRow(driver, lastName) == null)
            {
                return;
            }
            ClickRowAction(driver, lastName, "IndexTableLecturerDelete_BTN");
            WaitForElement(driver, "DeleteDelete_BTN");
            driver.FindElement(By.Id("DeleteDelete_BTN")).Click();
        }
        catch (WebDriverException)
        {
            //koristamise viga ei tohi testi tulemust muuta
        }
    }

    /// <summary>
    /// Ülesseade meetod mis tekitab draiveri ja navigeerib õpetajate Index lehele.
    /// </summary>
    private static IWebDriver TestSetup_NavigateToIndex()
    {
        IWebDriver driver = new FirefoxDriver();
        driver.Url = LecturersUrl;
        WaitForElement(driver, "IndexTable");
        return driver;
    }
}
