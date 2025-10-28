using System.Text.Json;


// deserialize mario json from file into list <Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"));
List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"));

// combine both lists into one
List<Character> characters = [];
characters.AddRange(marios);
characters.AddRange(dks);

// //display all characters
// foreach (Character character in characters)
// {
//     Console.WriteLine(character.Display());
// }

Console.Clear();

//display first charcater
Console.WriteLine(characters.First().Display());