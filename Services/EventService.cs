using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        public List<EventModel> Events { get; set; } = new()
        {
            new EventModel
            {
                Id = 1,
                EventName = "Tech Conference",
                EventDate = DateTime.Now.AddDays(10),
                Location = "Chennai"
            },

            new EventModel
            {
                Id = 2,
                EventName = "Business Meetup",
                EventDate = DateTime.Now.AddDays(15),
                Location = "Coimbatore"
            },

            new EventModel
            {
                Id = 3,
                EventName = "AI Workshop",
                EventDate = DateTime.Now.AddDays(20),
                Location = "Bangalore"
            }
        };
    }
}