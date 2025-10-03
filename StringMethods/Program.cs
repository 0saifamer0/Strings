namespace StringMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //RunCopyTo();

            //RunStringFound();

            //RunStringIsNullOrEmpty();

            //RunStringIsNullOrWhiteSpace();

            //RunStringModify();

            //RunToCase();

            //RunTrim();

            //RunToCharArray();

            //RunSplit();

            //RunJoin();

            Console.ReadKey();
        }

        static void RunCopyTo()
        {
            string s1 = "metigator";

            char[] characters = { 'f', 'u', 'l', 'l', ' ', 's', 't', 'a', 'c', 'k', ' ',
                '?', '?', '?', '?', '?', '?', '?', '?', '?'};

            Console.WriteLine(characters);

            s1.CopyTo(0, characters, 11, s1.Length);

            Console.WriteLine(characters);
        }

        static void RunStringFound()
        {
            string s1 = "metigator";

            // Returns a value indicating whether a specified substring occurs within this string.
            Console.WriteLine(s1.Contains("gato")); // True

            // Determines whether the beginning of this string instance matches the specified string.
            Console.WriteLine(s1.StartsWith("meti")); // True

            // Determines whether the end of this string instance matches the specified string.
            Console.WriteLine(s1.EndsWith("torx")); // False

            // Reports the zero-based index of the first occurrence of the specified string in this instance.
            Console.WriteLine(s1.IndexOf("tig")); // 2
        }

        static void RunStringIsNullOrEmpty()
        {
            string s1 = "metigator";
            string s2 = "";
            string s3 = "   ";
            string s4 = null;
            string s5 = String.Empty;

            // Indicates whether the specified string is null or an empty string (""). 
            Console.WriteLine(String.IsNullOrEmpty(s1)); // False

            Console.WriteLine(String.IsNullOrEmpty(s2)); // True

            Console.WriteLine(String.IsNullOrEmpty(s3)); // False

            Console.WriteLine(String.IsNullOrEmpty(s4)); // True

            Console.WriteLine(String.IsNullOrEmpty(s5)); // True
        }

        static void RunStringIsNullOrWhiteSpace()
        {
            string s1 = "metigator";
            string s2 = "";
            string s3 = "   ";
            string s4 = null;
            string s5 = String.Empty;

            // Indicates whether a specified string is null, empty, or consists only of white-space characters.
            Console.WriteLine(String.IsNullOrWhiteSpace(s1)); // False

            Console.WriteLine(String.IsNullOrWhiteSpace(s2)); // True

            Console.WriteLine(String.IsNullOrWhiteSpace(s3)); // True

            Console.WriteLine(String.IsNullOrWhiteSpace(s4)); // True

            Console.WriteLine(String.IsNullOrWhiteSpace(s5)); // True
        }

        static void RunStringModify()
        {
            string s1 = "metior";
            string s2 = "metizanor";
            string s3 = "metixyzgator";

            s1 = s1.Insert(4, "gat");
            Console.WriteLine(s1); // metigator

            s2 = s2.Replace("zan", "gat");
            Console.WriteLine(s2); // metigator

            s3 = s3.Remove(4, 3);
            Console.WriteLine(s3); // metigator
        }

        static void RunToCase()
        {
            string s1 = "Metigator";

            Console.WriteLine(s1.ToUpper()); // METIGATOR

            Console.WriteLine(s1.ToLower()); // metigator
        }

        static void RunTrim()
        {
            string s1 = "   Metigator   ";
            string s2 = "...Metigator....";

            // Removes all leading and trailing occurrences
            Console.WriteLine("Trim(), Trim(char)");
            Console.WriteLine(s1.Trim());    // "Metigator"
            Console.WriteLine(s2.Trim('.')); // "Metigator"

            // Removes all leading occurrences
            Console.WriteLine("TrimStart(), TrimStart(char)");
            Console.WriteLine(s1.TrimStart()); // "Metigator   "
            Console.WriteLine(s2.TrimStart('.'));// "Metigator...."

            //Removes all trailing occurrences
            Console.WriteLine("TrimEnd(), TrimEnd(char)");
            Console.WriteLine(s1.TrimEnd());//  "   Metigator"
            Console.WriteLine(s2.TrimEnd('.')); // "...Metigator"
        }

        static void RunToCharArray()
        {
            string s1 = "metigator";

            char[] characters = s1.ToCharArray();

            foreach (var ch in characters)
                Console.Write($"{ch} ");
        }

        static void RunSplit()
        {
            string s1 = "I love her a lot";

            string[] words = s1.Split(" ");

            foreach (var word in words)
                Console.WriteLine(word);
        }

        static void RunJoin()
        {
            string[] values = { "Los Angeles", "1st Jan 1940", "15M" };

            string result = string.Join(',', values);

            Console.WriteLine(result); // Los Angeles,1st Jan 1940,15M 
        }
    }
}
