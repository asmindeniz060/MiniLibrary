using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Application;
using MiniLibrary.Domain;

namespace MiniLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IUnitOfWork uow) : ControllerBase//should end with controller
{
    [HttpGet]
public async Task<IActionResult> Get()
{
    var books = await uow.Books.GetAllAsync(b => b.Author!);
    var result = books.Select(b => new
    {
        b.Id,
        b.Title,
        b.AuthorId,
        AuthorName = b.Author?.Name
    });
    return Ok(result);
}
    [HttpPost("with-author")]
    public async Task<IActionResult> AddBookWithAuthor(string authorName, string title, bool fail = false)
    {
        
        var author= new Author {Name=authorName};
        var book= new Book{Title=title, Author=author};
        await uow.Authors.AddAsync(author);
        await uow.Books.AddAsync(book);

        if (fail) throw new Exception("error nothing is saved.");

        await uow.SaveChangesAsync();
        return Ok(book.Id);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await uow.Books.GetByIdAsync(id);
        if (book == null) return NotFound();

        uow.Books.Delete(book);
        await uow.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost]
public async Task<IActionResult> AddToExistingAuthor(int authorId, string title)
{
    var author = await uow.Authors.GetByIdAsync(authorId);   
    if (author is null) return NotFound("Author not found");

    var book = new Book { Title = title, AuthorId = authorId };
    await uow.Books.AddAsync(book);
    await uow.SaveChangesAsync();

    return Ok(book.Id);
}
}