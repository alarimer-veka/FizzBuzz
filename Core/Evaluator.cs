namespace FizzBuzz.Core;

public class Evaluator
{
    public static string Evaluate(int number)
    {
        string response = string.Empty;

        if (number % 3 == 0)
        {
            response = "Fizz";
        }

        if (number % 5 == 0)
        {
            response += "Buzz";
        }

        return response == string.Empty ? number.ToString() : response;
    }
}
