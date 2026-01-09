using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class PokemonController : ControllerBase{
    private static readonly List<Pokemon> pokemons= new List<Pokemon>();
    [HttpGet]
    public ActionResult GetAll() => Ok(pokemons);
    [HttpGet("{name}")]
    public ActionResult GetByName(string name){
        var pokemon = pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
       if(pokemon != null){
        return Ok(pokemon);
       } else {
        return NotFound();
       }
    }
    [HttpPost]
    public ActionResult Create(Pokemon newPokemon){
        pokemons.Add(newPokemon);
        return CreatedAtAction(nameof(GetByName), new { name = newPokemon.Name }, newPokemon);
    }
    [HttpDelete("{name}")]
    public ActionResult Delete(string name){
        var PokemonToDelete = pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if(PokemonToDelete is not null){
            pokemons.Remove(PokemonToDelete);
            return Ok(pokemons);
        }
        return NotFound();
    }
    [HttpPost("{name}/train/{amount}")]
    public IActionResult Train(string name, int amount){
        var pokemon= pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if(pokemon is not null){
            pokemon.GainExperience(amount);
            return Ok(pokemon);
        }
        return NotFound();
    }




}