using System;
using System.Collections.Generic;
using System.Text;

namespace EventFlow
{
    public class EventDetail
    {
        public string Title { get; }
        public string Location { get; }
        public string Category { get; }
        public string Description { get; }
        public DateTime StartsAt { get; }

        public EventDetail(string title, string location, string category, string description, DateTime startsAt)
        {
            Title = title;
            Location = location;
            Category = category;
            Description = description;
            StartsAt = startsAt;
        }

        public string GetEventDetail()
        {
            return $"Title: {Title}\nLocation: {Location}\nCategory: {Category}\nDescription: {Description}\nStarts At: {StartsAt}";
        }
    }
}
