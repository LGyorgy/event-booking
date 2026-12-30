namespace WebApi
{
    public record Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public int Capacity { get; set; }
    }
}
