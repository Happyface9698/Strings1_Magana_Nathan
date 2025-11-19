namespace Strings_Magana_Nathan
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("Please input a character:"); // Prompt user for input
            
            char myChar = Console.ReadKey().KeyChar; // Read a single character from user input

            bool isLetter = char.IsLetter(myChar); // Check if the character is a letter

            Console.WriteLine($"\nIs {myChar} a letter: {isLetter}"); // Output the result

            Console.WriteLine("Enter a string of words:"); // Prompt user for a string input

            string myString1 = Console.ReadLine(); // Read the string input from user

            Console.WriteLine("Enter a word to search for:"); // Prompt user for a word to search

            string myString2 = Console.ReadLine(); // Read the word to search from user

            bool containsWord = myString1.Contains(myString2); // Check if the first string contains the second string

            Console.WriteLine($"\"{myString2}\" exists \"{myString1}\": {containsWord}"); // Output the result

            //Writing code is extremelly frusterating! 




        }
    }
}
