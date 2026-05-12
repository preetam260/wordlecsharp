using System;
using System.Collections.Generic;

public class GenerateWord
{
    private List<string> words;
    private Random random;

    public GenerateWord()
    {
        random = new Random();
        words = new List<string>();
        words.Add("APPLE");
        words.Add("MANGO");
        words.Add("GRAPE");
        words.Add("TRAIN");
        words.Add("BRAIN");
    }

    public string ReturnRandomWord()
    {
        int index = random.Next(0, words.Count);
        return words[index];
    }
}