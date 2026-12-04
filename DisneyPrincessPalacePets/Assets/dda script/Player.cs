using UnityEngine;

// Plain Old Data Object (PODO)
public class Player
{
    public string name;
    public string character;
    public Vector3 position;
    public int XPlevel;
    public int XP;
    public Player(string name, string character, Vector3 position, int level)
    {
        this.name = name;
        this.character = character;
        this.position = position;
        this.XPlevel = level;
    }

    public void AddXP(int amount)
    {
        XP += amount;
        if (XP >= 100)
        {
            XP -= 100;
            XPlevel++;
        }

        CalculateXPLevel();
    }

    void CalculateXPLevel()
    {
        XPlevel = XP / 100;
    }
}
