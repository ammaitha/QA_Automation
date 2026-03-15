using OpenQA.Selenium;
using QA_Automation.Core.Utilities;

namespace QA_Automation.Tests.Pages
{
    public class EventPage : BasePage
    {
        // Locators
        private readonly By _addNewEventButton = By.XPath("//button[contains(text(),'Add New Event')]");
        private readonly By _titleInput = By.Id("event-title-input");
        private readonly By _descriptionTextarea = By.CssSelector("#admin-event-form textarea");
        private readonly By _categorySelect = By.Id("category");
        private readonly By _cityInput = By.Id("city");
        private readonly By _venueInput = By.Id("venue");
        private readonly By _eventDateTimeInput = By.CssSelector("input[type='datetime-local']");
        private readonly By _priceInput = By.CssSelector("[id='price-($)']");
        private readonly By _totalSeatsInput = By.Id("total-seats");
        private readonly By _imageUrlInput = By.CssSelector("[id='image-url-(optional)']");
        private readonly By _addEventSubmitButton = By.Id("add-event-btn");
        private readonly By _successToast = By.CssSelector("[role='alert'], .toast-success, [data-testid='toast-success']");

        public void ClickAddNewEvent() => Click(_addNewEventButton);

        public EventPage EnterTitle(string title)
        {
            EnterText(_titleInput, title);
            return this;
        }

        public EventPage EnterDescription(string description)
        {
            EnterText(_descriptionTextarea, description);
            return this;
        }

        public EventPage SelectCategory(string category)
        {
            SelectByText(_categorySelect, category);
            return this;
        }

        public EventPage EnterCity(string city)
        {
            EnterText(_cityInput, city);
            return this;
        }

        public EventPage EnterVenue(string venue)
        {
            EnterText(_venueInput, venue);
            return this;
        }

        public EventPage EnterEventDateTime(string dateTime)
        {
            EnterText(_eventDateTimeInput, dateTime);
            return this;
        }

        public EventPage EnterPrice(string price)
        {
            EnterText(_priceInput, price);
            return this;
        }

        public EventPage EnterTotalSeats(string seats)
        {
            EnterText(_totalSeatsInput, seats);
            return this;
        }

        public EventPage EnterImageUrl(string url)
        {
            EnterText(_imageUrlInput, url);
            return this;
        }

        public void ClickAddEvent() => Click(_addEventSubmitButton);

        public string GetSuccessMessage()
        {
            var element = WaitHelper.WaitForElementVisible(_successToast, timeoutSeconds: 10);
            return element.Text;
        }

        public bool IsSuccessMessageDisplayed() => IsElementDisplayed(_successToast);

        public bool IsEventDisplayedInList(string eventTitle)
        {
            var eventLocator = By.XPath($"//h3[contains(text(),'{eventTitle}')] | //td[contains(text(),'{eventTitle}')] | //*[contains(@class,'event') and contains(text(),'{eventTitle}')]");
            return IsElementDisplayed(eventLocator);
        }
    }
}
