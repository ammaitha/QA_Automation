namespace QA_Automation.Tests.TestData
{
    public class SampleTestData
    {
        public List<UserData> Users { get; set; } = new();
    }

    public class UserData
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class EventData
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public string EventDateTime { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string TotalSeats { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
