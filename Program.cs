using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ConsoleApp1
{


    public class Movie
    {
        private int _dur;
        private string _name;
        private int[] _rating;

        public string Name => _name;
        public int Dur => _dur;
        public int[] Rating => _rating;

        public Movie(string name, int dur)
        {
            _name = name;
            _dur = dur;
            _rating = new int[0];
        }
        public void Add(int rate)
        {
            Array.Resize(ref _rating, _rating.Length + 1);
            _rating[_rating.Length - 1] = rate;

        }
    }


    public class MovieDTO
    {
        public string Name { get; set; }
        public int Dur { get; set; }
        public int[] Rating { get; set; }

        public MovieDTO() { }
        public MovieDTO(string name, int dur) {
            Name = name;
            Dur = dur;
            Rating = Rating;
        }

        public MovieDTO(Movie movie)
        {
            Name = movie.Name;
            Dur = movie.Dur;
            Rating = movie.Rating;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string folderpath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filepath = Path.Combine(folderpath, "movie.xml");


            Movie mov1 = new Movie("Hohma", 1480);
            mov1.Add(2);
            mov1.Add(7);
            mov1.Add(6);
            MovieDTO moviedto1 = new MovieDTO(mov1);
            

            var serializer = new XmlSerializer(typeof(MovieDTO));

            using (var writer = new StreamWriter(filepath))
            {
                serializer.Serialize(writer, moviedto1);
            }



            MovieDTO moviedto2;
            using (var reader = new StreamReader(filepath))
            {
                moviedto2 = (MovieDTO)serializer.Deserialize(reader);
            }

            Movie mov2 = new Movie(moviedto2.Name, moviedto2.Dur);

            foreach (int val in moviedto2.Rating)
            {
                mov2.Add(val);
            }
            if (CompareMovies(mov1, mov2)) Console.WriteLine("Yep!!");
            else Console.WriteLine("Nuuuuh maan...");
        }


        public static bool CompareMovies(Movie m1, Movie m2)
        {
            if (m1.Name != m2.Name) return false;
            if (m1.Dur != m2.Dur) return false;
            if (m1.Rating.Length != m2.Rating.Length) return false;
            for (int i = 0; i < m1.Rating.Length; i++)
            {
                if (m1.Rating[i] != m2.Rating[i]) return false;
            }

            return true;
        }
    }
}
