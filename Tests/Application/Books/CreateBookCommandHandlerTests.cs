using Xunit;
using Application.Books.Commands;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Tests.Application.Books;

public class CreateBookCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateBook()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;

        var context = new ApplicationDbContext(options);
        var handler = new CreateBookCommandHandler(context);

        var command = new CreateBookCommand
        {
            Title = "Test Book",
            Author = "Author",
            Year = 2025
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Test Book", result.Title);
        Assert.Single(context.Books);
    }
}
