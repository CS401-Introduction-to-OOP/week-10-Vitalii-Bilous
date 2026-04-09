namespace NightCoding;

class Program
{
   static void Main(string[] args)
   {
      Party party = new Party();
      EventLog eventLog = new EventLog();

      party.Add(new Character("Vitalii", "Zanuda", 8, 100, 67, 1000, CharacterStatus.Active));
      party.Add(new Character("Arina", "Zauchka", 10, 100, 52, 520, CharacterStatus.Active));
      party.Add(new Character("Ihor", "Botan", 6, 100, 29, 900, CharacterStatus.Wounded));
      party.Add(new Character("Kira", "Demon", 7, 100, 17, 210, CharacterStatus.Wounded));
      
      eventLog.Add(new PartyActions(1, "Party entered the KSE", TypeEvent.Loot, statChange: 100));
      eventLog.Add(new PartyActions(2, "First assignment with algorithms", TypeEvent.Battle, statChange: -18));
      eventLog.Add(new PartyActions(3, "Have dinner in Vesna", TypeEvent.Heal, statChange: +30));
      eventLog.Add(new PartyActions(4, "Night train", TypeEvent.Rest, statChange: 20));

      foreach (var character in party)
      {
         Console.WriteLine(character);
      }

      Console.WriteLine();
      foreach (var character in party.GetActiveCharacters())
      {
         Console.WriteLine(character);
      }
      
      Console.WriteLine();
      foreach (var character in party.GetCharactersUnderThreshold(40))
      {
         Console.WriteLine(character);
      }
      
      Console.WriteLine();
      foreach (var action in eventLog)
      {
         Console.WriteLine(action);
      }
      
      Console.WriteLine();
      foreach (var action in eventLog.GetActionsByType(TypeEvent.Battle))
      {
         Console.WriteLine(action);
      }
      
      Console.WriteLine();
      foreach (var action in eventLog.GetLastActions(2))
      {
         Console.WriteLine(action);
      }
      
      Console.WriteLine();
      var topLevel = party.Where(character => character.Level > 6);
      foreach (var character in topLevel)
      {
         Console.WriteLine(character);
      }
      
      Console.WriteLine();
      var charactersByHP = party.OrderBy(character => character.HP);
      foreach (var character in charactersByHP)
      {
         Console.WriteLine(character);
      }
      
      Console.WriteLine();
      var names = party.Select(c => c.Name);
      foreach (var name in names)
      {
         Console.WriteLine(name);
      }
      
      int maxGold = party.Max(c => c.Gold);
      Character richCharacter = party.OrderByDescending(c => c.Gold).First();
      int woundedCount = party.Count(c => c.Status == CharacterStatus.Wounded);
      double avgHP = party.Average(c => c.HP);
      
      Console.WriteLine();
      Console.WriteLine($"Wounded count: {woundedCount}");
      Console.WriteLine($"Average hp: {avgHP:F1}");
      Console.WriteLine($"Max gold: {maxGold}");
      Console.WriteLine($"Richest character: {richCharacter}");
      
      Console.WriteLine();
      var groupedByRole = party.GroupBy(c => c.Role);
      foreach (var group in groupedByRole)
      {
         Console.WriteLine(group.Key);
         foreach (var character in group)
         {
            Console.WriteLine(character.Name);
         }
      }
   }
}