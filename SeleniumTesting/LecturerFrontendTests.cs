using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting
{
    [TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
    public class LecturerFrontendTests
    {
        public static string thisRunGuid { get; set; }


        /// <summary>
        /// Test mis loob uue õpetaja, kelle perekonnanime väljas hoitakse unikaalset Guidi
        /// </summary>
        [Fact]
        [Order(1)]
        public void Should_NavigateToIndex_AddLecturerWithUniqueData_ReturnToIndex()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();

            /* tegevus */
            IWebElement indexCreateButton = driver.FindElement(By.Id("IndexCreateNewLecturer_BTN"));
            indexCreateButton.Click(); //vajutame loomise nuppu
            Thread.Sleep(1000);

            string uniqueId = DataEntry_Lecturer(driver); //sisestame andmed
            thisRunGuid = uniqueId;

            IWebElement createSaveButton = driver.FindElement(By.Id("CU_Save_BTN"));
            createSaveButton.Click(); //vajutame loomise vaates salvestamise nuppu
            Thread.Sleep(1000);

            /* kontroll */

            //kogume andmed
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            string lecturerLastNameData = "";
            string lecturerFirstNameData = "";
            string lecturerQualificationsData = "";
            foreach (var row in rowsOfTable)
            {
                if (row.FindElement(By.Id("IndexTableLecturerLastName")).Text == thisRunGuid)
                {
                    lecturerLastNameData = thisRunGuid;
                    lecturerFirstNameData = row.FindElement(By.Id("IndexTableLecturerFirstName")).Text;
                    lecturerQualificationsData = row.FindElement(By.Id("IndexTableLecturerQualifications")).Text;
                }
            }
            //sulgeme akna
            Thread.Sleep(500);
            driver.Quit();
            //assertime
            Assert.Equal(uniqueId, lecturerLastNameData);
            Assert.Equal("Mari", lecturerFirstNameData);
            Assert.Equal("Inglise keel, B2 tase", lecturerQualificationsData);
        }


        /// <summary>
        /// Test mis navigeerib varem lisatud õpetaja andmete lehele
        /// </summary>
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfALecturer_WithPreviouslyUniqueData()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;

            /* tegevus */
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerDetails_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            //leiame andmed
            string details_title = driver.FindElement(By.TagName("h1")).Text;
            string details_firstName = driver.FindElement(By.Id("DD_Lecturer_FirstName")).Text;
            string details_lastName = driver.FindElement(By.Id("DD_Lecturer_LastName")).Text; //unikaalne id
            string details_qualifications = driver.FindElement(By.Id("DD_Lecturer_Qualifications")).Text;
            IWebElement goBack = driver.FindElement(By.Id("DetailsBack_BTN"));
            goBack.Click();
            Thread.Sleep(1000);
            driver.Quit();

            /* Kontroll */
            Assert.True(isObjectFound);
            Assert.Equal("Lecturer Details", details_title);
            Assert.NotEmpty(details_firstName);
            Assert.NotEmpty(details_lastName);
            Assert.NotEmpty(details_qualifications);
            Assert.Equal("Mari", details_firstName);
            Assert.Equal(thisRunGuid, details_lastName);
            Assert.Equal("Inglise keel, B2 tase", details_qualifications);
        }


        /// <summary>
        /// Test mis uuendab varem lisatud õpetaja andmeid uute andmetega
        /// </summary>
        [Fact]
        [Order(3)]
        public void Should_UpdateDetailsOfUniqueLecturer_WithNewData()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;

            /* tegevus */
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerUpdate_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            DataClear_CreateUpdate_SaveLastName(driver);
            DataEntry_Lecturer(driver, true, false);
            IWebElement updateClick = driver.FindElement(By.Id("CU_Save_BTN"));
            updateClick.Click();
            Thread.Sleep(1000);

            /* kontroll */
            //otsime objekti üles
            tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            isObjectFound = false;
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerDetails_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            //leiame andmed
            string details_firstName = driver.FindElement(By.Id("DD_Lecturer_FirstName")).Text;
            string details_lastName = driver.FindElement(By.Id("DD_Lecturer_LastName")).Text; //unikaalne id
            string details_qualifications = driver.FindElement(By.Id("DD_Lecturer_Qualifications")).Text;
            Thread.Sleep(500);
            driver.Quit();

            Assert.True(isObjectFound);
            Assert.Equal(thisRunGuid, details_lastName);
            Assert.Equal("Kati", details_firstName);
            Assert.Equal("Saksa keel, C1 tase", details_qualifications);
            Assert.NotEqual("Mari", details_firstName);
            Assert.NotEqual("Inglise keel, B2 tase", details_qualifications);
        }


        /// <summary>
        /// Test mis avab muutmise vaate, sisestab uued andmed, aga vajutab salvestamise asemel "Back" nuppu.
        /// Õpetaja andmed peavad jääma samaks.
        /// </summary>
        [Fact]
        [Order(4)]
        public void Should_KeepLecturerUnchanged_WhenBackIsClickedInUpdateView()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;

            /* tegevus */
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerUpdate_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            DataClear_CreateUpdate_SaveLastName(driver);
            DataEntry_Lecturer(driver, false, false); //sisestame vanad andmed tagasi, aga ei salvesta
            IWebElement goBack = driver.FindElement(By.Id("CU_Cancel_BTN"));
            goBack.Click();
            Thread.Sleep(1000);

            /* kontroll */
            tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            string lecturerFirstNameData = "";
            string lecturerQualificationsData = "";
            foreach (var row in rowsOfTable)
            {
                if (row.FindElement(By.Id("IndexTableLecturerLastName")).Text == thisRunGuid)
                {
                    lecturerFirstNameData = row.FindElement(By.Id("IndexTableLecturerFirstName")).Text;
                    lecturerQualificationsData = row.FindElement(By.Id("IndexTableLecturerQualifications")).Text;
                }
            }
            Thread.Sleep(500);
            driver.Quit();

            Assert.True(isObjectFound);
            Assert.Equal("Kati", lecturerFirstNameData);
            Assert.Equal("Saksa keel, C1 tase", lecturerQualificationsData);
        }


        /// <summary>
        /// Test mis kontrollib, et navigatsiooniribal olev link "Õpetajad" viib õpetajate lehele
        /// </summary>
        [Fact]
        [Order(5)]
        public void Should_OpenLecturersPage_FromNavbar()
        {
            /* Ülesseade */
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5117/";
            Thread.Sleep(3000);

            /* tegevus */
            IWebElement navigateToLecturers = driver.FindElement(By.LinkText("Õpetajad"));
            navigateToLecturers.Click();
            Thread.Sleep(1000);

            /* kontroll */
            string url = driver.Url;
            string title = driver.FindElement(By.TagName("h1")).Text;
            bool isTableFound = driver.FindElements(By.Id("IndexTable")).Count > 0;
            bool isCreateButtonFound = driver.FindElements(By.Id("IndexCreateNewLecturer_BTN")).Count > 0;
            driver.Quit();

            Assert.Contains("/Lecturers", url);
            Assert.Equal("Lecturers", title);
            Assert.True(isTableFound);
            Assert.True(isCreateButtonFound);
        }


        /// <summary>
        /// Test mis proovib salvestada tühja vormi. Õpetajat ei tohi luua ja väljade juures peavad olema veateated.
        /// </summary>
        [Fact]
        [Order(6)]
        public void Should_NotCreateLecturer_WhenRequiredFieldsAreEmpty()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            int rowCountBefore = tableOfIndex.FindElements(By.TagName("tr")).Count;

            /* tegevus */
            IWebElement indexCreateButton = driver.FindElement(By.Id("IndexCreateNewLecturer_BTN"));
            indexCreateButton.Click();
            Thread.Sleep(1000);
            IWebElement createSaveButton = driver.FindElement(By.Id("CU_Save_BTN"));
            createSaveButton.Click(); //vajutame salvestamist ilma andmeteta
            Thread.Sleep(1000);

            /* kontroll */
            //kogume veateated
            string title = driver.FindElement(By.Id("CU_Lecturer_Title")).Text;
            string firstNameError = driver.FindElement(By.Id("CU_Lecturer_FirstName_Error")).Text;
            string lastNameError = driver.FindElement(By.Id("CU_Lecturer_LastName_Error")).Text;
            string qualificationsError = driver.FindElement(By.Id("CU_Lecturer_Qualifications_Error")).Text;

            //läheme tagasi ja loeme read uuesti üle
            IWebElement goBack = driver.FindElement(By.Id("CU_Cancel_BTN"));
            goBack.Click();
            Thread.Sleep(1000);
            tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            int rowCountAfter = tableOfIndex.FindElements(By.TagName("tr")).Count;
            driver.Quit();

            Assert.Equal("Create Lecturer", title);
            Assert.NotEmpty(firstNameError);
            Assert.NotEmpty(lastNameError);
            Assert.NotEmpty(qualificationsError);
            Assert.Equal(rowCountBefore, rowCountAfter);
        }


        /// <summary>
        /// Test mis loob õpetaja eesti täpitähtedega ning kontrollib, et andmete lehel kuvatakse need õigesti
        /// </summary>
        [Fact]
        [Order(7)]
        public void Should_SaveEstonianCharacters_Correctly()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string uniqueLastName = "Šõškin-Ülemaa " + Guid.NewGuid().ToString();

            /* tegevus */
            IWebElement indexCreateButton = driver.FindElement(By.Id("IndexCreateNewLecturer_BTN"));
            indexCreateButton.Click();
            Thread.Sleep(1000);
            IWebElement createEntryFirstName = driver.FindElement(By.Id("CU_Lecturer_FirstName"));
            createEntryFirstName.SendKeys("Õie-Ärni");
            IWebElement createEntryLastName = driver.FindElement(By.Id("CU_Lecturer_LastName"));
            createEntryLastName.SendKeys(uniqueLastName);
            IWebElement createEntryQualifications = driver.FindElement(By.Id("CU_Lecturer_Qualifications"));
            createEntryQualifications.SendKeys("Eesti keel, ÄÖÜÕ");
            IWebElement createSaveButton = driver.FindElement(By.Id("CU_Save_BTN"));
            createSaveButton.Click();
            Thread.Sleep(1000);

            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == uniqueLastName)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerDetails_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);

            /* kontroll */
            string details_firstName = driver.FindElement(By.Id("DD_Lecturer_FirstName")).Text;
            string details_lastName = driver.FindElement(By.Id("DD_Lecturer_LastName")).Text;
            string details_qualifications = driver.FindElement(By.Id("DD_Lecturer_Qualifications")).Text;
            driver.Quit();

            Assert.True(isObjectFound);
            Assert.Equal("Õie-Ärni", details_firstName);
            Assert.Equal(uniqueLastName, details_lastName);
            Assert.Equal("Eesti keel, ÄÖÜÕ", details_qualifications);
        }


        /// <summary>
        /// Test mis loob õpetaja koos UserID väärtusega ning kontrollib, et see kuvatakse andmete lehel
        /// ja on muutmise vaates eeltäidetud
        /// </summary>
        [Fact]
        [Order(8)]
        public void Should_ShowUserID_InDetailsView_WhenUserIDIsEntered()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string uniqueLastName = Guid.NewGuid().ToString();
            string userId = "user-" + Guid.NewGuid().ToString("N");

            /* tegevus */
            IWebElement indexCreateButton = driver.FindElement(By.Id("IndexCreateNewLecturer_BTN"));
            indexCreateButton.Click();
            Thread.Sleep(1000);
            IWebElement createEntryFirstName = driver.FindElement(By.Id("CU_Lecturer_FirstName"));
            createEntryFirstName.SendKeys("Jaan");
            IWebElement createEntryLastName = driver.FindElement(By.Id("CU_Lecturer_LastName"));
            createEntryLastName.SendKeys(uniqueLastName);
            IWebElement createEntryQualifications = driver.FindElement(By.Id("CU_Lecturer_Qualifications"));
            createEntryQualifications.SendKeys("Vene keel, A2 tase");
            IWebElement createEntryUserID = driver.FindElement(By.Id("CU_Lecturer_UserID"));
            createEntryUserID.SendKeys(userId);
            IWebElement createSaveButton = driver.FindElement(By.Id("CU_Save_BTN"));
            createSaveButton.Click();
            Thread.Sleep(1000);

            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == uniqueLastName)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerUpdate_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            //muutmise vaates
            string update_title = driver.FindElement(By.Id("CU_Lecturer_Title")).Text;
            string update_userId = driver.FindElement(By.Id("CU_Lecturer_UserID")).GetAttribute("value");
            IWebElement goBack = driver.FindElement(By.Id("CU_Cancel_BTN"));
            goBack.Click();
            Thread.Sleep(1000);

            tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == uniqueLastName)
                {
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerDetails_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);

            /* kontroll */
            string details_userId = driver.FindElement(By.Id("DD_Lecturer_UserID")).Text;
            driver.Quit();

            Assert.True(isObjectFound);
            Assert.Equal("Update Lecturer", update_title);
            Assert.Equal(userId, update_userId);
            Assert.Equal(userId, details_userId);
        }


        /// <summary>
        /// Test mis avab olematu õpetaja andmete, muutmise ja kustutamise lehe. Ühtegi neist ei tohi kuvada.
        /// </summary>
        [Fact]
        [Order(9)]
        public void Should_NotShowLecturerViews_ForNonExistingId()
        {
            /* Ülesseade */
            IWebDriver driver = new FirefoxDriver();
            string missingId = Guid.NewGuid().ToString(); //sellist õpetajat andmebaasis ei ole

            /* tegevus */
            driver.Url = "http://localhost:5117/Lecturers/Details/" + missingId;
            Thread.Sleep(1000);
            bool isDetailsShown = driver.FindElements(By.Id("DD_Lecturer_FirstName")).Count > 0;

            driver.Url = "http://localhost:5117/Lecturers/Update/" + missingId;
            Thread.Sleep(1000);
            bool isUpdateShown = driver.FindElements(By.Id("CU_Lecturer_FirstName")).Count > 0;

            driver.Url = "http://localhost:5117/Lecturers/Delete/" + missingId;
            Thread.Sleep(1000);
            bool isDeleteShown = driver.FindElements(By.Id("DeleteDelete_BTN")).Count > 0;
            driver.Quit();

            /* kontroll */
            Assert.False(isDetailsShown);
            Assert.False(isUpdateShown);
            Assert.False(isDeleteShown);
        }


        /// <summary>
        /// Test mis kustutab varem lisatud õpetaja kustutamise vaatest
        /// </summary>
        [Fact]
        [Order(10)]
        public void Should_DeleteUniqueLecturer_FromDeleteView()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            var tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            List<IWebElement> rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            bool isObjectFound = false;

            /* tegevus */
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFound = true;
                    var clickAction = row
                        .FindElement(By.Id("IndexTableLecturerActions"))
                        .FindElement(By.Id("IndexTableLecturerDelete_BTN"));
                    clickAction.Click();
                    break;
                }
            }
            Thread.Sleep(1000);
            bool isCorrectLecturerShown = driver.PageSource.Contains(thisRunGuid);
            IWebElement clickDelete = driver.FindElement(By.Id("DeleteDelete_BTN"));
            clickDelete.Click();
            Thread.Sleep(1000);

            //kontroll
            bool isObjectFoundAfter = false;
            tableOfIndex = driver.FindElement(By.Id("IndexTable"));
            rowsOfTable = tableOfIndex.FindElements(By.TagName("tr")).ToList();
            rowsOfTable.RemoveAt(0);
            foreach (var row in rowsOfTable)
            {
                var lastNameElement = row.FindElement(By.Id("IndexTableLecturerLastName")).Text;
                if (lastNameElement == thisRunGuid)
                {
                    isObjectFoundAfter = true;
                    break;
                }
            }
            driver.Quit();

            Assert.True(isObjectFound);
            Assert.True(isCorrectLecturerShown);
            Assert.False(isObjectFoundAfter);
        }

        //eof

        /// <summary>
        /// Puhastab andmeväljad meetodile kaasaantud draiveri sessioonis
        /// välja arvatud perekonnanime väli
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        private void DataClear_CreateUpdate_SaveLastName(IWebDriver driver)
        {
            IWebElement createEntryFirstName = driver.FindElement(By.Id("CU_Lecturer_FirstName"));
            createEntryFirstName.Clear();
            IWebElement createEntryQualifications = driver.FindElement(By.Id("CU_Lecturer_Qualifications"));
            createEntryQualifications.Clear();
        }

        /// <summary>
        /// Meetod mis testimise eesmärgil sisestab lehel õpetaja andmeid, on võimalik konfigureerida.
        /// </summary>
        /// <param name="driver">WebDriver mida hetkel test rakendab</param>
        /// <param name="isOneOrTwo">Muutuja mis valib kahe erineva andmekomplekti vahel</param>
        /// <param name="updateName">Muutuja mis ütleb kas perekonnanime on vaja muuta (seal hoitakse testimiseks vajalikku unikaalset Guidi)</param>
        /// <returns>Tagastab lisatud Guidi stringi kujul mis pandi perekonnanime välja (Kui on konfigureeritud nii)</returns>
        private static string DataEntry_Lecturer(IWebDriver driver, bool isOneOrTwo = false, bool updateName = true)
        {
            Guid generatedId = Guid.NewGuid();
            if (updateName)
            {
                IWebElement createEntryLastName = driver.FindElement(By.Id("CU_Lecturer_LastName"));
                createEntryLastName.SendKeys(generatedId.ToString());
            }

            if (!isOneOrTwo)
            {
                IWebElement createEntryFirstName = driver.FindElement(By.Id("CU_Lecturer_FirstName"));
                createEntryFirstName.SendKeys("Mari");
                IWebElement createEntryQualifications = driver.FindElement(By.Id("CU_Lecturer_Qualifications"));
                createEntryQualifications.SendKeys("Inglise keel, B2 tase");
            }
            else
            {
                IWebElement createEntryFirstName = driver.FindElement(By.Id("CU_Lecturer_FirstName"));
                createEntryFirstName.SendKeys("Kati");
                IWebElement createEntryQualifications = driver.FindElement(By.Id("CU_Lecturer_Qualifications"));
                createEntryQualifications.SendKeys("Saksa keel, C1 tase");
            }
            return generatedId.ToString();
        }

        /// <summary>
        /// Ülesseade meetod mis tekitab draiveri, navigeerib aadressile ja vajutab Õpetajate lingile.
        /// </summary>
        /// <returns>Tagastab testisiseselt kasutatava draiveri</returns>
        private static IWebDriver TestSetup_NavigateToIndex()
        {
            IWebDriver driver = new FirefoxDriver(); //brauserit juhtiv ja seal tegutsev draiver
            driver.Url = "http://localhost:5117/"; //navigeeritav aadress
            Thread.Sleep(3000);
            IWebElement navigateToLecturers = driver.FindElement(By.LinkText("Õpetajad"));//otsime testitava osa lingi
            navigateToLecturers.Click(); //simuleeritud tegevus elemendiga, antud juhul klikk
            Thread.Sleep(1000);
            return driver;
        }
    }
}
