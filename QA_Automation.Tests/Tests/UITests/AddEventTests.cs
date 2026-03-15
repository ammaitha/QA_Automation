using System.Data;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using FluentAssertions;
using NUnit.Framework;
using QA_Automation.Core.Data;
using QA_Automation.Tests.Pages;
using QA_Automation.Tests.TestData;

namespace QA_Automation.Tests.Tests.UITests
{
    public class AddEventTests : BaseTest
    {
        private LoginPage _loginPage = null!;
        private HomePage _homePage = null!;
        private EventPage _eventPage = null!;
        private UserData _user = null!;
        private EventData _eventData = null!;

        private static readonly string ExcelFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", "EventData.xlsx");
        private const string SheetName = "Events";

        private static readonly string[] Categories = { "Conference", "Concert", "Sports", "Workshop", "Festival" };

        [SetUp]
        public void TestSetup()
        {
            var testData = JsonDataReader.Read<SampleTestData>("TestData/sampledata.json");
            _user = testData!.Users.First();
            _loginPage = new LoginPage();
            _homePage = new HomePage();
            _eventPage = new EventPage();

            // Generate random event data
            _eventData = GenerateRandomEventData();

            // Write to Excel
            WriteEventDataToExcel(_eventData);

            // Read back from Excel using existing utility
            _eventData = ReadEventDataFromExcel();
        }

        [Test]
        [AllureTag("smoke", "events")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("QA Team")]
        [Description("Verify user can add a new event with randomly generated data")]
        public void AddEvent_WithRandomData_ShouldCreateSuccessfully()
        {
            // Step 1: Login with credentials
            _loginPage.NavigateToLogin();
            _loginPage.LoginAs(_user.Email, _user.Password);
            _homePage.IsHomePageLoaded().Should().BeTrue("user should be logged in");

            // Step 2: Click on Events
            _homePage.ClickEvents();

            // Step 3: Click on Add New Event
            _eventPage.ClickAddNewEvent();

            // Step 4: Fill form with data read from Excel
            _eventPage
                .EnterTitle(_eventData.Title)
                .EnterDescription(_eventData.Description)
                .SelectCategory(_eventData.Category)
                .EnterCity(_eventData.City)
                .EnterVenue(_eventData.Venue)
                .EnterEventDateTime(_eventData.EventDateTime)
                .EnterPrice(_eventData.Price)
                .EnterTotalSeats(_eventData.TotalSeats);

            // Step 5: Submit and verify event is added
            _eventPage.ClickAddEvent();

            _eventPage.IsSuccessMessageDisplayed()
                .Should().BeTrue("a success message should appear after adding the event");

            _eventPage.IsEventDisplayedInList(_eventData.Title)
                .Should().BeTrue($"the newly created event '{_eventData.Title}' should be visible in the events list");
        }

        private static EventData GenerateRandomEventData()
        {
            var random = new Random();
            var uniqueId = Guid.NewGuid().ToString("N")[..8];
            var futureDate = DateTime.Now.AddDays(random.Next(10, 90));

            return new EventData
            {
                Title = $"Auto Event {uniqueId}",
                Description = $"Automated test event created with random data - {uniqueId}",
                Category = Categories[random.Next(Categories.Length)],
                City = $"City_{uniqueId}",
                Venue = $"Venue_{uniqueId}",
                EventDateTime = futureDate.ToString("yyyy-MM-ddTHH:mm"),
                Price = random.Next(10, 500).ToString(),
                TotalSeats = random.Next(50, 1000).ToString(),
                ImageUrl = string.Empty
            };
        }

        private static void WriteEventDataToExcel(EventData eventData)
        {
            var table = new DataTable(SheetName);
            table.Columns.Add("Title");
            table.Columns.Add("Description");
            table.Columns.Add("Category");
            table.Columns.Add("City");
            table.Columns.Add("Venue");
            table.Columns.Add("EventDateTime");
            table.Columns.Add("Price");
            table.Columns.Add("TotalSeats");
            table.Columns.Add("ImageUrl");

            var row = table.NewRow();
            row["Title"] = eventData.Title;
            row["Description"] = eventData.Description;
            row["Category"] = eventData.Category;
            row["City"] = eventData.City;
            row["Venue"] = eventData.Venue;
            row["EventDateTime"] = eventData.EventDateTime;
            row["Price"] = eventData.Price;
            row["TotalSeats"] = eventData.TotalSeats;
            row["ImageUrl"] = eventData.ImageUrl;
            table.Rows.Add(row);

            ExcelDataWriter.WriteSheet(ExcelFilePath, SheetName, table);
        }

        private static EventData ReadEventDataFromExcel()
        {
            var table = ExcelDataReader.ReadSheet("TestData/EventData.xlsx", SheetName);
            var row = table.Rows[0];

            return new EventData
            {
                Title = row["Title"].ToString()!,
                Description = row["Description"].ToString()!,
                Category = row["Category"].ToString()!,
                City = row["City"].ToString()!,
                Venue = row["Venue"].ToString()!,
                EventDateTime = row["EventDateTime"].ToString()!,
                Price = row["Price"].ToString()!,
                TotalSeats = row["TotalSeats"].ToString()!,
                ImageUrl = row["ImageUrl"].ToString()!
            };
        }
    }
}
