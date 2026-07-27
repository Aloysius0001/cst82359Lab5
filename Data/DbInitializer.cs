using Lab5.Models;

namespace Lab5.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Tech Conference 2026",
                    Description = "A full-day technology conference featuring industry speakers and workshops.",
                    Date = DateTime.Today.AddDays(10),
                    Location = "Ottawa Convention Centre"
                },
                new Event
                {
                    Title = "Music Festival",
                    Description = "Outdoor music festival with live performances from local artists.",
                    Date = DateTime.Today.AddDays(20),
                    Location = "Toronto Waterfront"
                },
                new Event
                {
                    Title = "Spring Career Fair",
                    Description = "Networking event connecting students with employers across Ontario.",
                    Date = DateTime.Today.AddDays(30),
                    Location = "Algonquin College"
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();

            context.Attendees.AddRange(
                new Attendee { Name = "Aloysius Kiberu", Email = "aloy.kiberu@gmail.com", EventId = events[0].Id },
                new Attendee { Name = "Marcus Yamal", Email = "marcus.yamal@gmail.com", EventId = events[0].Id },
                new Attendee { Name = "Bob Smith", Email = "bob@test.com", EventId = events[1].Id },
                new Attendee { Name = "Mary Johnson", Email = "mary@test.com", EventId = events[1].Id },
                new Attendee { Name = "Tom Wilson", Email = "tom@test.com", EventId = events[2].Id },
                new Attendee { Name = "Lisa Brown", Email = "lisa@test.com", EventId = events[2].Id }
            );

            context.SaveChanges();
        }
    }
}
