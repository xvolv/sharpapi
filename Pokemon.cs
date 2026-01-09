public class Pokemon
{
    public string Name { get; set; }
    public int Level { get; private set; } = 1;
    public event Action<int>? LeveledUp;
    public Pokemon(string name)
    {
        Name = name;
    }
    public void GainExperience(int amount)
    {
        Level += amount;
        LeveledUp?.Invoke(Level);
    }
}