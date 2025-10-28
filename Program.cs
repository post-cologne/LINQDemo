using System.Text.Json;

List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"));
// deserialize mario json from file into list <Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"));


// combine both lists into one
List<Character> characters = [];
characters.AddRange(dks);
characters.AddRange(marios);


// //display all characters
// foreach (Character character in characters)
// {
//     Console.WriteLine(character.Display());
// }

Console.Clear();

//display first charcater
// Console.WriteLine(characters.First().Display());

//display first 5 characters
// foreach (Character character in characters.Take(5))
// {
//     Console.WriteLine(character.Display());
// }

//display every character except the first five
// foreach (Character character in characters.Skip(5))
// {
//     Console.WriteLine(character.Display());
// }

//display characters 6-10
foreach (Character character in characters.Skip(5).Take(5))
{
    Console.WriteLine(character.Display());
}