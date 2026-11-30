using System.Collections.Concurrent;

namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dailyvisitors = {120, 180, 150, 240, 300};


            Dinosaur Rex = new Dinosaur("Rex", 12, 8000, true);
            Dinosaur Blue = new Dinosaur("Blue", 5, 150, true);
            Dinosaur Leafy = new Dinosaur("Leafy", 20, 6000, false);
            Dinosaur Spike = new Dinosaur("spkie", 15, 4000, false);
            Dinosaur Tiny = new Dinosaur("Tiny", 2, 3, true);
            Dinosaur Thunder = new Dinosaur("Thunder", 30, 25000, false);

            Dinosaur[] Dinok = { Rex, Blue, Leafy, Spike, Tiny, Thunder };
            int osszes_latogato = 0;
            

            int husevok = 0;

            Dinosaur maxtomeg = Dinok[0];

            for (int i = 0; i < dailyvisitors.Length; i++)
            {
                Console.WriteLine(dailyvisitors[i]);

                osszes_latogato += dailyvisitors[i];

            }
            double atlag = 0;
            atlag = osszes_latogato / 5;
            Console.WriteLine("1.2");
            Console.WriteLine(osszes_latogato);
            Console.WriteLine(atlag);

            foreach (var i in Dinok)
            {
                if (i.IsCarnivore == true)
                {
                    husevok++;
                }
            }
            Console.WriteLine("1.3");
            Console.WriteLine($"Tömb elemeinek a szama: {Dinok.Length}");
            Console.WriteLine($"elso dinuszaurusz neve: {Dinok[0].Name}");
            Console.WriteLine($"elso dinuszaurusz neve: {Dinok[Dinok.Length - 1].Name}");

            Console.WriteLine($"husevok szama: {husevok}");


            Console.WriteLine();
            foreach (var i in Dinok)
            {
                if (i.Weight > 1000)
                {
                    Console.WriteLine($"1000kg-nél nehezebb dinok: {i.Name}");
                }
            }

            foreach (var i in Dinok)
            {
                if (i.Weight > maxtomeg.Weight)
                {
                    maxtomeg = i;
                }
            }

            Console.WriteLine("1.8");
            Console.WriteLine($"a legnehezebb dino: {maxtomeg.Weight}kg, {maxtomeg.Name} ");


            List<Dinosaur> dinosaurlist = new List<Dinosaur>();

            Dinosaur Rocky = new Dinosaur("Rocky", 18, 5000, false); 
            Dinosaur Claw = new Dinosaur("Claw", 10, 2000, true); 
            Dinosaur Pip = new Dinosaur("Pip", 1, 2, true);

            dinosaurlist.Add(Rocky);
            dinosaurlist.Add(Claw);
            dinosaurlist.Add(Pip);

            Dinosaur Flash = new Dinosaur("Flash", 4, 200, false);
            dinosaurlist.Add(Flash);

            Console.WriteLine("2.3");
            Console.WriteLine($"Lista elem szama: {dinosaurlist.Count}");
        }
    }
}
