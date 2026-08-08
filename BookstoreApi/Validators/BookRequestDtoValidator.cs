using FluentValidation;
using Microsoft.EntityFrameworkCore;
using BookstoreApi.Data;
using BookstoreApi.DTOs;

namespace BookstoreApi.Validators
{
    public class BookRequestDtoValidator : AbstractValidator<BookRequestDto>
    {
        private readonly AppDbContext _context;

        public int? BookIdBeingEdited { get; set; }

        public BookRequestDtoValidator(AppDbContext context)
        {
            _context = context;

            RuleFor(b => b.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

            RuleFor(b => b.ISBN)
                .NotEmpty().WithMessage("ISBN is required.")
                .MaximumLength(20).WithMessage("ISBN cannot exceed 20 characters.")
                .MustAsync(BeUniqueIsbn).WithMessage("ISBN must be unique.");

            RuleFor(b => b.Author)
                .MaximumLength(150).WithMessage("Author cannot exceed 150 characters.");

            RuleFor(b => b.Category)
                .MaximumLength(100).WithMessage("Category cannot exceed 100 characters.");

            RuleFor(b => b.AvailableCopies)
                .GreaterThanOrEqualTo(0).WithMessage("Available copies cannot be negative.");
        }

        private async Task<bool> BeUniqueIsbn(string isbn, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(isbn)) return true; 

            var query = _context.Books.Where(b => b.ISBN == isbn); 

            if (BookIdBeingEdited.HasValue)
            {
                query = query.Where(b => b.Id != BookIdBeingEdited.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }
    }
}
