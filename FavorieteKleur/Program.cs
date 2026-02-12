namespace FavorieteKleur
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Wat is je naam?");
            string name = Console.ReadLine();
            Console.WriteLine($"Wat is je favoriete kleur {name}?");
            string color = Console.ReadLine();
            Console.WriteLine($"Hallo {name} Leuk om je te leren kennen, {color} is een mooie kleur.");


        }
    }
}
