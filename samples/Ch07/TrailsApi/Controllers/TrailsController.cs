using Microsoft.AspNetCore.Mvc;
using TrailsApi.Models;
using TrailsApi.Services;

namespace TrailsApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TrailsController(TrailStore store) : ControllerBase
{
    // GET: api/trails  vagy  api/trails?region=Mátra
    [HttpGet]
    public ActionResult<List<Trail>> GetTrails(string? region)
    {
        return store.GetAll(region);
    }

    // GET: api/trails/5
    [HttpGet("{id:int}")]
    public ActionResult<Trail> GetTrail(int id)
    {
        Trail? trail = store.GetById(id);
        if (trail is null)
        {
            return NotFound();
        }

        return trail;
    }

    // POST: api/trails
    [HttpPost]
    public ActionResult<Trail> CreateTrail(CreateTrailDto dto)
    {
        Trail trail = store.Add(dto);
        return CreatedAtAction(nameof(GetTrail), new { id = trail.Id }, trail);
    }
}
