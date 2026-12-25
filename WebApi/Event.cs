namespace WebApi
{
    public record Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
    }
}
