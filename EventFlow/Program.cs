namespace EventFlow;

class Program
{
    static void Main(string[] args)
    {
        List<EventDetail> eventDetails = new List<EventDetail>
        {
            new EventDetail("Jazz", "Sundsvall", "Music", "A great jazz concert", new DateTime(2027, 6, 15)),

        };

        foreach (var eventdetails in eventDetails)
        {
            Console.WriteLine(eventdetails.GetEventDetail());
        }
     }
}
