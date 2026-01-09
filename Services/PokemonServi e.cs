public class PokemonService
{
    private static readonly List<Pokemon> _pokemons = new();

    public List<Pokemon> GetAll() => _pokemons;

    public Pokemon? GetByName(string name) => 
        _pokemons.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public void Add(Pokemon pokemon) => _pokemons.Add(pokemon);

    public void Delete(string name)
    {
        var pokemon = GetByName(name);
        if (pokemon != null) _pokemons.Remove(pokemon);
    }

    public void Train(string name, int amount)
    {
        var pokemon = GetByName(name);
        pokemon?.GainExperience(amount);
    }
}