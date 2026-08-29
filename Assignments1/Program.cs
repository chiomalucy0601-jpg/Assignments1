namespace Assignments1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] groceries = { "Spaghetti", "Indomie", "Garri and Groundnut", "Egusi", "Abacha" };

            int[] satisfied = { 5, 3, 4, 2, 5 };
            Console.WriteLine("The food I had on Monday was " + groceries[3] + " and it was " + satisfied[4] + " stars.");

            string[,] library =
            {
                { "The Great Gatsby", "F. Scott Fitzgerald", "1900", "Classic" },
                { "To Kill a Mockingbird", "Harper Lee", "1056", "Drama" },
                { "The Shining", "Stephen King", "1234", "Horror" }
            };

            Console.WriteLine(library[1, 3]);
            Console.WriteLine(library[2, 2]);
        }
    }
}
