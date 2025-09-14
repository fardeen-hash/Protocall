using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Books.Commands;
using Domain.Entities;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IMediator _mediator;

    public BooksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookCommand command)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _mediator.Send(command);
            return CreatedAtAction(nameof(Create), new { id = book.Id }, book);

        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An internal server error occurred while creating the book" });
        }
    }
    }
