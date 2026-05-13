using System;

public class GuessValidator{
    public void Validate(string guess)
    {

        if(string.IsNullOrEmpty(guess))
        {
            throw new InvalidGuessException("guess cant be empty");
        }

        if(guess.Length != 5)
        {
            throw new InvalidGuessException("guess has to be 5 letters long");
        }

        

        foreach(char c in guess)
        {
            if(char.IsDigit(c)) throw new InvalidGuessException("guess cant have numbers in it");
            if(!char.IsLetter(c)) throw new InvalidGuessException("guess cant contain special characters");
        }
        
    }
}