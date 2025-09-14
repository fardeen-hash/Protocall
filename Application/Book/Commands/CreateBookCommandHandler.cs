using MediatR;
using Domain.Entities;
using Application.Common.Interfaces;

namespace Application.Books.Commands;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, Domain.Entities.Book>
{
    private readonly IApplicationDbContext _context;

    public CreateBookCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var book = new Domain.Entities.Book
        {
            Title = request.Title,
            Author = request.Author,
            Year = request.Year
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync(cancellationToken);

        return book;
    }
}
