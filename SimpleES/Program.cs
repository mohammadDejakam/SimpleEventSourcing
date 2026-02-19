using SimpleES.Application.Events;
//------------load and replay event
var userRegistered = new UserRegistered
{
    UserName = "Admin",
    FirstName = "Ali",
    LastName = "Rahmati"
};
var user = new User();
user.Apply(userRegistered);

//---------- call user method
user.Activate();

//--------- save events into database
var events = user.GetUncommitedEvent;
//AppendEventsIntoEventStore(events)

Console.ReadLine();