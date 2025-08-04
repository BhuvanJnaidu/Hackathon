using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using System;
using System.Collections.Generic;

class LibraryHelper
{
    public static List<string> SortTitles(List<string> books)
    {
        
        List<(string author, string title)> bookDetails = new List<(string, string)>();

        foreach (string entry in books)
        {
           
            string[] parts = entry.Split(new[] { " by " }, StringSplitOptions.None);
            if (parts.Length == 2)
            {
                string title = parts[0].Trim('"'); 
                string author = parts[1].Split(new[] { " and " }, StringSplitOptions.None)[0].Trim(); 
                bookDetails.Add((author, title));
            }
        }

       
        bookDetails.Sort((a, b) =>
        {
            int authorCompare = string.Compare(a.author, b.author, StringComparison.OrdinalIgnoreCase);
            if (authorCompare == 0)
                return string.Compare(a.title, b.title, StringComparison.OrdinalIgnoreCase);
            return authorCompare;
        });

        
        List<string> sortedTitles = new List<string>();
        foreach (var item in bookDetails)
        {
            sortedTitles.Add(item.title);
        }

        return sortedTitles;
    }

    static void Main()
    {
        
        List<string> books = new List<string>();
        Console.WriteLine("Enter number of books:");
        int count = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter book entries in format \"Title\" by Author:");
        for (int i = 0; i < count; i++)
        {
            string entry = Console.ReadLine();
            books.Add(entry);
        }

        
        List<string> sorted = SortTitles(books);

       
        Console.WriteLine("\nSorted Book Titles:");
        foreach (string title in sorted)
        {
            Console.WriteLine(title);
        }
    }
}

