namespace ClockProj.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
        public string Author { get; set; } = "ClockProj Blog";
        public string Category { get; set; } = "General";
    }
}

