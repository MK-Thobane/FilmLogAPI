namespace FilmLogAPI.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        public int UserId { get; set; } // FK
        public string Title { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string Poster { get; set; } = string.Empty;
        public string Actors { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
    }
}
