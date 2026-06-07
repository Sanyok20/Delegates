namespace Delegates4
{
    internal class Program4
    {
        delegate int StringOperation(string text);

        static void Main(string[] args)
        {
            string str = "Hello World";

            StringOperation vowels = CountVowels;
            StringOperation consonants = CountConsonants;
            StringOperation length = GetLength;

            Console.WriteLine($"Vowels = {vowels(str)}");
            Console.WriteLine($"Consonants =  {consonants(str)}");
            Console.WriteLine($"Length = {length(str)}");
        }

        static int CountVowels(string text)
        {
            int count = 0;

            foreach (char c in text.ToLower())
            {
                if ("aeiouy".Contains(c))
                    count++;
            }

            return count;
        }

        static int CountConsonants(string text)
        {
            int count = 0;

            foreach (char c in text.ToLower())
            {
                if (char.IsLetter(c) && !"aeiouy".Contains(c))
                    count++;
            }

            return count;
        }

        static int GetLength(string text)
        {
            return text.Length;
        }
    }
}