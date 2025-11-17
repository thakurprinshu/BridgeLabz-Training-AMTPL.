using System;
class Program
{
    static String RevString(string str)
    {
        char[] arr =  str.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
    static void Main()
    {
        String input = "Reverse";
        Console.WriteLine(RevString(input));
    }
}