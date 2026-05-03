using Microsoft.AspNetCore.Mvc;
using FilmLibrary;

[ApiController]
[Route("api/[controller]")]
public class FilmController : ControllerBase
{
    private static FilmService service = new FilmService();

    [HttpGet]
    public ActionResult GetAll()
    {
        return Ok(service.GetAll());
    }

    [HttpGet("{index}")]
    public ActionResult GetByIndex(int index)
    {
        var film = service.GetById(index);

        if (film == null)
            return NotFound();

        return Ok(film);
    }

    [HttpPost]
    public ActionResult AddFilm(Film film)
    {
        if (film == null)
            return BadRequest();

        service.AddFilm(film);
        return Ok();
    }

    [HttpDelete("{index}")]
    public ActionResult DeleteFilm(int index)
    {
        var result = service.DeleteFilm(index);

        if (!result)
            return NotFound();

        return Ok();
    }
}