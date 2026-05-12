using System;

public class Feedback
{
    public char[] GenerateFeedback(string word, string guess)
    {
        char[] feedback = new char[5];
        bool[] hidden = new bool[5];
        bool[] match = new bool[5];

        for(int i = 0; i < 5; i++)
        {
            if(guess[i] == word[i])
            {
                feedback[i] = 'G';
                hidden[i] = true;
                match[i] = true;
            }
        }

        for(int i = 0; i < 5; i++)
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

    public bool CorrectGuess(char[] feedback)
    {
        for(int i = 0; i < 5; i++)
        {
            if(feedback[i] != 'G') { return false; }
        }
        return true;
    }
}