namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);
            Movie comedy1 = new Movie("comedy 1", 123, 2025);
            Movie comedy2 = new Movie("comedy2", 98, 1994);
            Movie historicall = new Movie("Historical 1", 76, 2000);

            cinema puskas = new cinema("Puskas", 4);

            puskas.AddMovie(action1);
            puskas.AddMovie(action2);
            puskas.AddMovie(comedy1);
            puskas.AddMovie(comedy2);
            puskas.AddMovie(historicall);

            Console.WriteLine(puskas.Movies.Count);

            Console.WriteLine(puskas.Movies.Contains(action1));

            Console.WriteLine(puskas.Movies[1].Title);

            Movie pokember = new Movie("Pokember", 120, 2026);
            puskas.Movies.Insert(1, pokember);

            Console.WriteLine(puskas.Movies[1].Title);
            Console.WriteLine(puskas.Movies[3].Title);

            int maxhossz = 0;
            string maxname = "";
            int maxindex = 0;
            int index = 0;
            foreach (Movie movie in puskas.Movies)
            {
                if (movie.Length > maxhossz)
                {
                    maxhossz = movie.Length;
                    maxindex = index;
                    maxname = movie.Title;
                }
                index++;
            }

            Console.WriteLine($"leghosszabb film: {maxhossz}");
            Console.WriteLine($"leghosszabb film indexe: {maxindex}");
            Console.WriteLine($"leghosszabb film címe: {maxname}");

            int osszhossz = 0;

            foreach (Movie movie in puskas.Movies)
            {
                osszhossz += movie.Length; 
            }

            double atlag = osszhossz / puskas.Movies.Count;
            Console.WriteLine($"átlagos film hossz: {atlag}perc");

            puskas.Screenings[1] = action1;
            puskas.Screenings[2] = action2;
            puskas.Screenings[3] = comedy1;
            puskas.Screenings[4] = comedy2;

            Console.WriteLine($"dictionary elemek szama: {puskas.Screenings.Count}");

            foreach (int key in puskas.Screenings.Keys)
            {
                Console.WriteLine(key);
            }

            foreach (Movie value in puskas.Screenings.Values)
            {
                Console.WriteLine(value.Title);
            }

            Console.WriteLine($"van-e 2-es terem: {puskas.Screenings.ContainsKey(2)}");

            if (puskas.Screenings.ContainsKey(2))
            {
                Console.WriteLine($"2-es teremben vetitett film: {puskas.Screenings[2].Title}");
            }
    

        }
    }
}
