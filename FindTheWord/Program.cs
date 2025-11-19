using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string filePath = "text.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string text = File.ReadAllText(filePath);

        Console.Write("Enter word: ");
        string searchWord = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(searchWord))
        {
            Console.WriteLine("Wrong input.");
            return;
        }

        var words = text.Split(new[] { ' ', '\r', '\n', '\t', '.', ',', '!', '?', ';', ':', '(', ')', '[', ']', '{', '}', '"', '-' }, StringSplitOptions.RemoveEmptyEntries);

        int count = words.Count(word => string.Equals(word, searchWord, StringComparison.OrdinalIgnoreCase));

        Console.WriteLine($"Word - \"{searchWord}\" found {count} times.");

        Console.WriteLine("\nPress anything..");
        Console.ReadKey();
    }
}