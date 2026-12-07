using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class cinema
    {
        private int nrOfRooms;
        public int NrOfRooms
        {
            get
            {
                return nrOfRooms; 
            }
            set 
            {
                if (value >= 0)
                {
                    nrOfRooms = value;
                }
            }
        }

        public string Name { get; private set; }

        public List<Movie> Movies { get; set;}

        public cinema(string name, int nrOfRooms, List<Movie> movies)
        {
            Name = name;
            NrOfRooms = nrOfRooms; 
            Movies = movies;
        }


        public cinema(string name, int nrOfRooms) 
        {
            Name = name;
            NrOfRooms = nrOfRooms;
            Movies = new List<Movie>();
        }


        public void AddMovie(Movie movie)
        {
            Movies.Add(movie);
        }

        public Dictionary<int, Movie> Screenings { get; set; }







    }
}
