namespace QueueLess.Models
{
    public enum Status
    {
        Waiting,
        Serving,
        Completed, 
        Cancelled
    }

    // null! in C# is called the null-forgiving operator. It tells the C# compiler:
    // "I'm aware this value could be null, but trust me, I'll make sure it gets a value before it's used."
    public class QueueTicket
    {
        public int TicketId {get; set;}

        public required string TicketNum {get; set;}

        // foreign key
        public int UserId {get; set;}

        // navigation property
        public User User {get; set;} = null!;

        public int ServiceId {get; set;}

        public Service Service {get; set;} = null!;

        public Status TicketStatus {get; set;} = Status.Waiting;

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        // in here ? mean optional
        public DateTime? CalledAt {get; set;} 

        public DateTime? CompletedAt {get; set;}


    }
}