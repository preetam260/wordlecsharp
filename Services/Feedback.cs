using System;

public class Feedback
{
    public char[] GenerateFeedback(string word, string guess)
    {
        char[] feedback = new char[5]; 
        bool[] hidden = new bool[5]; // tracks which letters have matched
        bool[] match = new bool[5]; // tracks which letters are in exact position

        for(int i = 0; i < 5; i++) // to find G
        {
            if(guess[i] == word[i])
            {
                feedback[i] = 'G';
                hidden[i] = true;
                match[i] = true;
            }
        }

        for(int i = 0; i < 5; i++) // to find Y and X
        {
            if(match[i] == true) { continue; }

            bool found = false;

            for(int j = 0; j < 5; j++)
            {
                if(hidden[j] == false && guess[i] == word[j])
                {
                    feedback[i] = 'Y';
                    hidden[j] = true;
                    found = true;
                    break;
                }
            }
            if(found == false)
            {
                feedback[i] = 'X';
            }
        }

        return feedback;
    }

    public bool CorrectGuess(char[] feedback) // check if every char in feedback is G
    {
        for(int i = 0; i < 5; i++)
        {
            if(feedback[i] != 'G') { return false; }
        }
        return true;
    }
}