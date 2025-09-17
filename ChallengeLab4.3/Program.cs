/* Write a function that reverses a string. The input string is given as an array 
 * of characters s.
You must do this by modifying the input array in-place. (Problem 344 in leetcode)
Example 1:
Input: s = ["h","e","l","l","o"]
Output: ["o","l","l","e","h"]
Example 2:
Input: s = ["H","a","n","n","a","h"]
Output: ["h","a","n","n","a","H"]
*/


public class FunWithStrings
{

    public void ReverseString(char[] userWord)
    {
        int begin = 0;
        int end = userWord.Length - 1;

        while (begin < end)
        {
            char temp = userWord[begin];
            userWord[begin] = userWord[end];
            userWord[end] = temp;

            begin++;
            end--;
        }

    }
}

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Input a word: ");
        string userWord = Console.ReadLine();

        char[] charArray = userWord.ToCharArray();

        new FunWithStrings().ReverseString(charArray);

        Console.WriteLine("Output: " + new string(charArray));
    }
}
