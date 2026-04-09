using System.Collections;
namespace NightCoding;

public class EventLog : IEnumerable<PartyActions>
{
    private List<PartyActions> _actions = new List<PartyActions>();
    public int Count => _actions.Count;
    
    public void Add(PartyActions action) => _actions.Add(action);
    
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerator<PartyActions> GetEnumerator()
    {
        List<PartyActions> chronology = new List<PartyActions>(_actions);
        chronology.Sort((a, b) => a.MoveNumber.CompareTo(b.MoveNumber));
        foreach (var action in chronology)
        {
            yield return action;
        }
    }

    public IEnumerable<PartyActions> GetActionsByType(TypeEvent type)
    {
        foreach (var action in _actions)
        {
            if (action.Event == type)
            {
                yield return action;
            }
        }
    }

    public IEnumerable<PartyActions> GetLastActions(int n)
    {
        List<PartyActions> actions = new List<PartyActions>(_actions);
        actions.Sort((a, b) => a.MoveNumber.CompareTo(b.MoveNumber));
        
        int firstNumber = actions.Count - n;
        if (firstNumber < 0)
        {
            firstNumber = 0;
        }

        for (int i = firstNumber; i < actions.Count; i++)
        {
            yield return actions[i];
        }
    }
}