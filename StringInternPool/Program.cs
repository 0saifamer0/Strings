namespace StringInternPool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //StringLiteralVsStringObject();

            //StringLiteral();

            //StringIntern();

            Console.ReadKey();
        }

        static void StringLiteralVsStringObject()
        {
            string s1 = "saif"; // string literal

            string s2 = new string("saif"); // string object

            Console.WriteLine(s1 == s2); // True same content
            Console.WriteLine(s1.Equals(s2)); // True same content

            Console.WriteLine((Object)s1 == (Object)s2); // False two different references
            Console.WriteLine(ReferenceEquals(s1, s2)); // False two different references
        }

        static void StringLiteral()
        {
            string s1 = "saif"; // string literal
            string s2 = "fatma"; // string literal
            string s3 = "saif"; // string literal

            Console.WriteLine(s1 == s2); // False different content
            Console.WriteLine(ReferenceEquals(s1, s2)); // False different reference

            Console.WriteLine(s1 == s3); // True same content
            Console.WriteLine(ReferenceEquals(s1, s3)); // True same reference
        }

        static void StringIntern()
        {
            string s1 = "saif"; // string literal

            string s2 = new string("saif"); // string object

            string s3 = String.Intern(s2); // string literal

            Console.WriteLine(s1 == s2); // True same content
            Console.WriteLine(ReferenceEquals(s1, s2)); // False different reference

            Console.WriteLine(s2 == s3); // True same content
            Console.WriteLine(ReferenceEquals(s2, s3)); // False different reference

            Console.WriteLine(s1 == s3); // True same content
            Console.WriteLine(ReferenceEquals(s1, s3)); // True same reference
        }
    }
}
