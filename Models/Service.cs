namespace QueueLess.Models
{
    public class Service
    {
        public int Id {get; set;}

        public required string ServiceName {get; set;}

        public string Description {get; set;} = string.Empty;

        public bool IsActive {get; set;} = true;

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    }
}