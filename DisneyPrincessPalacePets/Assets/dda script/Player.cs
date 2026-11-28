using UnityEngine;

// Plain Old Data Object (PODO)
public class Player
{
    public string name;
    public string character;
    public Vector3 position;
    public Player(string name, string character, Vector3 position)
    {
        this.name = name;
        this.character = character;
        this.position = position; 
    }
}
