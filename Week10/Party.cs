using System.Collections;
namespace NightCoding;

public class Party : IEnumerable<Character>
{
    private List<Character> _characters = new List<Character>();
    
    public int Count => _characters.Count;

    public void Add(Character character)
    {
        _characters.Add(character);
    }
    public void Remove(Character character)
    {
        _characters.Remove(character);
    }

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var character in _characters)
        {
            yield return character;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.Status == CharacterStatus.Active)
            {
                yield return character;
            }
        }
    }

    public IEnumerable<Character> GetCharactersUnderThreshold(int threshold)
    {
        foreach (var character in _characters)
        {
            if (character.HP <= threshold)
            {
                yield return character;
            }
        }
    }
}