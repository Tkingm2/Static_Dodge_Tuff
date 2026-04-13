namespace Static_Dodge_Tuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Intgers
            Console.WriteLine("Integner Methods");// Writes to console
            Console.WriteLine("8 + 77 is " + Calculate.Add(8, 77));// calls and executes the add method 
            Console.WriteLine("88 - 7 is " + Calculate.Sub(88, 7));// calls and executes the Sub method 
            Console.WriteLine("5 x 8 is " + Calculate.Mult(5, 8));// calls and executes the Mult method 
            Console.WriteLine("40 / 20 is " + Calculate.Div(40, 20));// calls and executes the Div method

            //Floats
            Console.WriteLine("\nFloat Methods");// Writes to console 
            Console.WriteLine("8.42 + 77.7 is " + Calculate.Add(8.42f, 77.7f));// calls and executes the add method
            Console.WriteLine("88.8 - 7.53 is " + Calculate.Sub(88.8f, 7.53f));// calls and executes the Sub method
            Console.WriteLine("5.2 x 8.4 is " + Calculate.Mult(5.2f, 8.4f));// calls and executes the Mult method
            Console.WriteLine("40.20 / 20.10 is " + Calculate.Div(40.20f, 20.10f));// calls and executes the Div method
        }
    }
}
