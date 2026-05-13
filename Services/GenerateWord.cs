using System;
using System.Collections.Generic;
using wordle.Repositories;

public class GenerateWord
{   
    public WordRepository wordRepository;

    public GenerateWord()
    {
        wordRepository = new WordRepository();
    }

    public string GetRandomWord()
    {
        return wordRepository.GetRandomWord().ToUpper();
    }

}