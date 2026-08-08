using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Models
{
      public class Book
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Author { get; set; }

        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        public int AvailableCopies { get; set; }
    }
}
