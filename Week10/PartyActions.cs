namespace NightCoding;

public class PartyActions
{
    public int MoveNumber { get; set; }
    public string Description { get; set; }
    public TypeEvent Event { get; set; }
    public int StatChange { get; set; }

    public PartyActions(int moveNumber, string description, TypeEvent eventType, int statChange)
    {
        MoveNumber = moveNumber;
        Description = description;
        Event = eventType;
        StatChange = statChange;
    }

    public override string ToString()
    {
        return $"[{MoveNumber}] Event: {Event} | Change: {StatChange} | {Description}";
    }
}