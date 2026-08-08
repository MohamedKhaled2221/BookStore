using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using AutoMapper;
using BookstoreApi.Data;
using BookstoreApi.Models;
using BookstoreApi.DTOs;
using BookstoreApi.Validators;

namespace BookstoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IValidator<BookRequestDto> _validator;
        private readonly IMapper _mapper;

        public BooksController(AppDbContext context, IValidator<BookRequestDto> validator, IMapper mapper)
        {
            _context = context;
            _validator = validator;
            _mapper = mapper;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks()
        {
            var books = await _context.Books.ToListAsync();
            return Ok(_mapper.Map<List<BookResponseDto>>(books));
        }

        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookResponseDto>> GetBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound(new { message = $"Book with id {id} was not found." });
            }

            return Ok(_mapper.Map<BookResponseDto>(book));
        }

     
        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> CreateBook(BookRequestDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToErrorDictionary()));
            }

            var book = _mapper.Map<Book>(dto);

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, _mapper.Map<BookResponseDto>(book));
        }

     
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook(int id, BookRequestDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Book with id {id} was not found." });
            }

            if (_validator is BookRequestDtoValidator concreteValidator)
            {
                concreteValidator.BookIdBeingEdited = id;
            }

            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToErrorDictionary()));
            }

      
            _mapper.Map(dto, book);

            await _context.SaveChangesAsync();

            return NoContent();
        }

       
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Book with id {id} was not found." });
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
