// Task4
public class Player
{
    // Instance fields
    public String playerName;
    public int level;
    public int health;

    // default constructor
    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

    // parameter constructor
    public Player(String playerName, int level, int health)
    {
        this.playerName = playerName;
        this.level = level;
        this.health = health;
    }

}