namespace Pizza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pizza p1 = new Pizza(13, "københavner", 78, PizzaSize.Medium);
            Console.WriteLine(p1.ToString());
        }
    }
}
