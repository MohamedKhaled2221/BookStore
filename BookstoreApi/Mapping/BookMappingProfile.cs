using AutoMapper;
using BookstoreApi.Models;
using BookstoreApi.DTOs;

namespace BookstoreApi.Mapping
{
    public class BookMappingProfile : Profile
    {
        public BookMappingProfile()
        {
            CreateMap<Book, BookResponseDto>();
            CreateMap<BookRequestDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
