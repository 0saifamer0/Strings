namespace StringCreation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //UsingStringLiterals();

            //UsingArrayOfCharacter();

            //UsingRepeatingCharacter();

            //UsingPointerToSignedByteArray();

            //UsingPointerToCharacterArray();

            //UsingConcatenation();

            //UsingFormattedString();

            //UsingVerbatimWithStringInterpolation();

            //UsingRawString();

            Console.ReadKey();
        }

        static void UsingStringLiterals()
        {
            string str = "saif";

            Console.WriteLine(str);
        }

        static void UsingArrayOfCharacter()
        {
            char[] letters = { 's', 'a', 'i', 'f' };

            string str = new string(letters);

            Console.WriteLine(str);
        }

        static void UsingRepeatingCharacter()
        {
            string str = new string('s', 5);

            Console.WriteLine(str);
        }

        static void UsingPointerToSignedByteArray()
        {
            //                's'   'a'   'i'   'f'        
            sbyte[] bytes = { 0x73, 0x61, 0x69, 0x66 };

            string str = null;

            unsafe
            {
                fixed (sbyte* ptr = bytes)
                {
                    str = new string(ptr);

                    Console.WriteLine(str);
                }
            }
        }

        static void UsingPointerToCharacterArray()
        {
            char[] letters = { 's', 'a', 'i', 'f' };

            string str = null;

            unsafe
            {
                fixed (char* ptr = letters)
                {
                    str = new string(ptr);

                    Console.WriteLine(str);
                }
            }
        }

        static void UsingConcatenation()
        {
            string str1 = "sai" + "ofy";

            string str2 = $"{"sai"}{"ofy"}"; // string interpolation

            Console.WriteLine(str1);
            Console.WriteLine(str2);
        }

        static void UsingFormattedString()
        {
            string customer = "Saif Amer";
            DateTime shippingDate = DateTime.Now;
            DateTime expectedDelivery = shippingDate.AddDays(7);
            double shippingCost = 29.5;

            string str = String.Format(
                "\nDear {0}," +
                "\n\nAt {1:t} on {1:D}, the order is on its way to you" +
                "\nIt's expected to be delivered at {2:t} on {2:D}" +
                "\nShipping cost is {3:C}" +
                "\n\n\t\t\tThanks for shopping with us!",

                customer, shippingDate, expectedDelivery, shippingCost
                // 0          1               2                 3
                );

            Console.WriteLine(str);
        }

        static void UsingVerbatimWithStringInterpolation()
        {
            string customer = "Saif Amer";
            DateTime shippingDate = DateTime.Now;
            DateTime expectedDelivery = shippingDate.AddDays(7);
            double shippingCost = 29.5;

            string str = $@"Dear {customer},

At {shippingDate:t} on {shippingDate:D}, the order is on its way to you
It's expected to be delivered at {expectedDelivery:t} on {expectedDelivery:D}
Shipping cost is {shippingCost:C} 
                      Thanks for shopping with us!";

            Console.WriteLine(str);
        }

        static void UsingRawString()
        {
            // Raw string starting from C# 11.0

            string str = """ 
                    <nav class="box">
                        <ul>
                            <a href="javascript:void(0)">"Home"</a>
                        <li>
                        <ul>
                            <a href="javascript:void(0)">About us</a>
                        <li>
                    </nav>                    <nav class="box">
                        <ul>
                            <a href="javascript:void(0)">"Home"</a>
                        <li>
                        <ul>
                            <a href="javascript:void(0)">About us</a>
                        <li>
                    </nav>
                    """;

            Console.WriteLine(str);
        }
    }
}
