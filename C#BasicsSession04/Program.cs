namespace C_BasicsSession04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01 - One Dimensional Array

            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);

            //------------------------------------------------------------

            // Q02 - Multidimensional Array

            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };

            Console.WriteLine(shelfCopies[1, 0]);

            //------------------------------------------------------------

            // Q03 - Method Without Parameters

            PrintWelcomeMessage();

            //------------------------------------------------------------

            // Q04 - Method With String Parameter

            PrintBookTitle("Clean Code");

            //------------------------------------------------------------

            // Q05 - Passing Value Type By Value

            int pages = 400;

            AddBonusPages(pages);

            Console.WriteLine(pages);

            //------------------------------------------------------------

            // Q06 - Passing Array By Value (Reference Type)

            double[] bookPrices = { 25.5, 40.0 };

            ApplyDiscount(bookPrices);

            Console.WriteLine(bookPrices[0]);

            //------------------------------------------------------------

            // Q07 - Passing Value Type By Reference (ref)

            AddBonusPagesByRef(ref pages);

            Console.WriteLine(pages);

            //------------------------------------------------------------

            // Q08 - Replace Array Using ref

            ReplaceArray(ref bookPrices);

            Console.WriteLine(bookPrices.Length);

            //------------------------------------------------------------

            // Q09 - Out Parameter

            bool found = TryGetPrice("Clean Code", out double price);

            if (found)
            {
                Console.WriteLine(price);
            }

            //------------------------------------------------------------

            // Q10 - Optional Parameters

            PrintBookInfo("Clean Code");

            PrintBookInfo("Refactoring", 450);

            //------------------------------------------------------------

            // Q11 - Named Arguments

            PrintBookInfo(pages: 464, title: "The Pragmatic Programmer");

            //------------------------------------------------------------

            // Q12 - Params Parameter

            PrintAllTitles(
                "Clean Code",
                "The Pragmatic Programmer",
                "Refactoring"
            );
        }

        //------------------------------------------------------------

        // Q03

        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        //------------------------------------------------------------

        // Q04

        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        //------------------------------------------------------------

        // Q05

        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        //------------------------------------------------------------

        // Q06

        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        //------------------------------------------------------------

        // Q07

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        //------------------------------------------------------------

        // Q08

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        //------------------------------------------------------------

        // Q09

        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        //------------------------------------------------------------

        // Q10 & Q11

        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book: {title}, Pages: {pages}");
        }

        //------------------------------------------------------------

        // Q12

        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}

