using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class PokemonController : ControllerBase
{
    private readonly PokemonService _service;

    public PokemonController(PokemonService service)
    {
        _service = service;
    }

    [HttpGet] public IActionResult GetAll() => Ok(_service.GetAll());
    
    [HttpGet("{name}")] 
    public IActionResult GetByName(string name) 
    {
        var pokemon = _service.GetByName(name);
        return pokemon != null ? Ok(pokemon) : NotFound();
    }
    
    [HttpPost] 
    public IActionResult Create([FromBody] Pokemon newPokemon)
    {
        _service.Add(newPokemon);
        return CreatedAtAction(nameof(GetByName), new { name = newPokemon.Name }, newPokemon);
    }
    
    [HttpDelete("{name}")] 
    public IActionResult Delete(string name)
    {
        _service.Delete(name);
        return Ok(_service.GetAll());
    }
    
    [HttpPost("{name}/train/{amount}")]
    public IActionResult Train(string name, int amount)
    {
        _service.Train(name, amount);
        var pokemon = _service.GetByName(name);
        return pokemon != null ? Ok(pokemon) : NotFound();
    }
}