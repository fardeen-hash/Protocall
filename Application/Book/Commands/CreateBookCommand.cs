using MediatR;
using Domain.Entities;
namespace Application.Books.Commands;

public class CreateBookCommand : IRequest<Domain.Entities.Book>
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
}
