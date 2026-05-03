using Microsoft.AspNetCore.Mvc;
using FilmLibrary;

[ApiController]
[Route("api/[controller]")]
public class FilmController : ControllerBase
{
    private static FilmService service = new FilmService();

    // GET semua film
    [HttpGet]
    public ActionResult GetAll()
    {
        return Ok(service.GetAll());
    }

    // GET berdasarkan index
    [HttpGet("{index}")]
    public ActionResult GetByIndex(int index)
    {
        var film = service.GetById(index);

        if (film == null)
            return NotFound();

        return Ok(film);
    }

    // POST tambah film
    [HttpPost]
    public ActionResult AddFilm(Film film)
    {
        if (film == null)
            return BadRequest();

        service.AddFilm(film);
        return Ok();
    }

    // DELETE film
    [HttpDelete("{index}")]
    public ActionResult DeleteFilm(int index)
    {
        var result = service.DeleteFilm(index);

        if (!result)
            return NotFound();

        return Ok();
    }
}