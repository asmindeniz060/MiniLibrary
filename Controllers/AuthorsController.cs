using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Application;
using MiniLibrary.Domain;

namespace MiniLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(IUnitOfWork uow) : ControllerBase//should end with controller
{

    [HttpGet]
public async Task<IActionResult> Get()
{
    var authors = await uow.Authors.GetAllAsync(a => a.Books);
    var result = authors.Select(a => new
    {
        a.Id,
        a.Name,
        Books = a.Books.Select(b => new { b.Id, b.Title })
    });
    return Ok(result);
}
    

    [HttpPost("with-book")]
    public async Task<IActionResult> AddWithBook(string name, string title, bool fail = false)
    {
        var author = new Author { Name = name };
        await uow.Authors.AddAsync(author);
        await uow.Books.AddAsync(new Book { Title = title, Author = author });

        if (fail) throw new Exception("error nothing is saved.");

        await uow.SaveChangesAsync();
        return Ok(author.Id);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await uow.Authors.GetByIdAsync(id);
        if (author == null) return NotFound();

        uow.Authors.Delete(author);
        await uow.SaveChangesAsync();
        return NoContent();
    }
}