namespace NightCoding;

public class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int Level { get; set; }
    public int MaxHP { get; set; }
    public int HP { get; set; }
    public int Gold { get; set; }
    public CharacterStatus Status { get; set; }
    
    public Character(string name,  string role, int level, int maxHP, int hp, int gold, CharacterStatus status)
    {
        Name = name;
        Role = role;
        Level = level;
        MaxHP = maxHP;
        HP = hp;
        Gold = gold;
        Status = status;
    }
    
    public void StatusChange()
    {
        if (HP <= 0)
        {
            Status = CharacterStatus.Dead;
        }
        else if (HP < MaxHP * 0.4)
        {
            Status = CharacterStatus.Wounded;
        }
        else
        {
            Status = CharacterStatus.Active;
        }
    }

    public override string ToString()
    {
        return $"[{Role}] {Name} | Level: {Level} | HP: {HP}/{MaxHP} | Gold: {Gold} | Status: {Status}";
    }
    
}