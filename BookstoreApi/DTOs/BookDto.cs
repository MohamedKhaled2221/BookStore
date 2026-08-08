namespace BookstoreApi.DTOs
{

    public class BookRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int AvailableCopies { get; set; }
    }

    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int AvailableCopies { get; set; }
    }
}
