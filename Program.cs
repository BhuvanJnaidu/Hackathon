using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class WordFrequencyCounter
{
    public static List<(string word, int frequency)> GetWordFrequencies(string input)
    {
        if (!Regex.IsMatch(input ?? "", "[a-zA-Z]"))
        {
            return new List<(string, int)>(); 
        }

       
        string cleanedInput = Regex.Replace(input, "[^a-zA-Z ]", "").ToLower();

       
        string[] words = cleanedInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        
        Dictionary<string, int> wordFreq = new Dictionary<string, int>();
        foreach (string word in words)
        {
            if (wordFreq.ContainsKey(word))
                wordFreq[word]++;
            else
                wordFreq[word] = 1;
        }

        
        List<(string word, int frequency)> freqList = new List<(string, int)>();
        foreach (var kvp in wordFreq)
        {
            freqList.Add((kvp.Key, kvp.Value));
        }

        
        freqList.Sort((a, b) =>
        {
            int freqCompare = b.frequency.CompareTo(a.frequency);
            if (freqCompare == 0)
            {
                return string.Compare(b.word, a.word);
            }
            return freqCompare;
        });

        return freqList;
    }

    static void Main()
    {
        Console.WriteLine("Enter your text:");
        string input = Console.ReadLine();

        
        List<(string word, int frequency)> frequencies = GetWordFrequencies(input);

        
        if (frequencies.Count == 0)
        {
            Console.WriteLine("0");
        }
        else
        {
            foreach (var item in frequencies)
            {
                Console.WriteLine($"{item.frequency} {item.word}");
            }
        }
    }
}
