using System;
using System.Collections.Generic;

namespace MovieManagerConsoleUI
{
    enum MovieGenre { Action, Comedy, Drama, Horror, Romance, Thriller, Animation, SciFi};
    class Movie
    {
        //Auto Implemented Properties
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Rating { get; set; }

    }
    internal class Program
    {
        static List<Movie> movie_list = new List<Movie>();
        //Creating a method - AddMovie
        static void AddMovie()
        {
            Console.Write("Enter the Movie Id : ");
            int Movie_Id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the Title : ");
            string Movie_Title = Console.ReadLine();
            Console.Write("Enter the Movie Genre : ");
            string MovieGenre = Console.ReadLine();
            Console.Write("Enter the Rating : ");
            int Movie_Rating = Convert.ToInt32(Console.ReadLine());

            bool b = false;
            foreach (Movie m in movie_list)
            {
                if (m.MovieId == Movie_Id)
                {
                    Console.WriteLine("Movie already existes");
                    b = true;
                }
            }
            if(b == false)
            {
                Movie new_movie = new Movie();
                new_movie.MovieId = Movie_Id;
                new_movie.Title = Movie_Title;
                new_movie.Genre = MovieGenre;
                new_movie.Rating = Movie_Rating;
                movie_list.Add(new_movie);
             }
        }

        //Creating a method DisplayAllMovies
        static void DisplayAllMovies()
        {
            Console.WriteLine("{0,5} {1,8} {2,8} {3,8}", "MovieId", "MovieTitle", "MovieGenre", "MovieRating");

            foreach (var m in movie_list)
            {
                Console.WriteLine("{0,5} {1,10} {2,10} {3,10}", m.MovieId, m.Title, m.Genre, m.Rating);
            }
        }
        //Creating a method UpdateRating
        static void UpdateRating(int movieId, int rating)
        {
            bool b = false;
            foreach (Movie m in movie_list)
            {
                if(m.MovieId == movieId)
                {
                    Console.WriteLine(m.Rating = rating);
                    b = true;
                    break;
                }
            }
            if(b == false)
            {
                Console.WriteLine("Movie not found");

            }
        }

        //Creating a method DeleteMovie
        static void DeleteMovie(int movieId)
        {
            bool b = false;
            foreach (Movie m in movie_list)
            {
                if (m.MovieId == movieId)
                {
                    movie_list.Remove(m);
                    b = true;
                    break;
                }
                
            }
            if(b == false)
            {
                Console.WriteLine("Movie Not Found");
            }
        }

        //Creating a Method Search By Title
        static void SearchByTitle(string movieTitle)
        {
            bool moviefound = false;
            foreach(Movie m in movie_list)
            {
                if(m.Title == movieTitle)
                {
                    Console.WriteLine("Movie Title Found");
                    Console.WriteLine("{0,5} {1,10} {2,10} {3,10}", m.MovieId, m.Title, m.Genre, m.Rating);
                    moviefound = true;
                    break;
                }
            }
            if(moviefound == false)
            {
                Console.WriteLine("Movie Not Found");
            }
        }

        //Creating a method DisplayMoviesByGenre
        static void DisplayMoviesByGenre(string movieGenre)
        {
            bool moviefound = false;
            foreach (Movie m in movie_list)
            {
                if (m.Genre == movieGenre)
                {
                    Console.WriteLine("{0,5} {1,10} {2,10} {3,10}", m.MovieId, m.Title, m.Genre, m.Rating);
                    moviefound = true;
                    break;
                }
            }
            if (moviefound == false)
            {
                Console.WriteLine("Movie not found");
            }
        }

        //Creating a method Sort Movies By Rating
        static void SortMoviesByRating()
        {
            movie_list.Sort((m1, m2) => m2.Rating.CompareTo(m1.Rating));
            Console.WriteLine("Movies Sorted by Rating from Highest to Lowest");

            Console.WriteLine("{0,5} {1,10} {2,10} {3,10}", "Movie Id", "Movie Title", "Movie Genre", "Movie Rating");
            foreach(Movie m in movie_list)
            {
                Console.WriteLine("{0,5} {1,10} {2,10} {3,10}", m.MovieId, m.Title, m.Genre, m.Rating);
            }
        }
        
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("**************  Main Menu **************");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("1. Add Movie");
                Console.WriteLine("2. Display All Movies");
                Console.WriteLine("3. Update Movie Rating");
                Console.WriteLine("4. Delete Movie");
                Console.WriteLine("5. Search Movie by Title");
                Console.WriteLine("6. Display Movies by Genre");
                Console.WriteLine("7. Sort Movies by Rating");
                Console.WriteLine("0. Exit");

                Console.WriteLine("\n");
                Console.Write("Enter the choice : ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddMovie();
                        Console.WriteLine("Movie Added Successfully");
                        Console.WriteLine("---------------------------");
                        break;
                    case 2:
                        Console.WriteLine("-----------------------------");
                        //Calling the Display Method to Print Movies
                        DisplayAllMovies();
                        break;
                    case 3:
                        Console.WriteLine("------------------------------");
                        //Taking the input from user
                        Console.Write("Enter the Movie Id : ");
                        int movieId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter the Rating : ");
                        int rating = Convert.ToInt32(Console.ReadLine());

                        //Calling the Update Movie Method
                        UpdateRating(movieId, rating);
                        Console.WriteLine("Movie Updated Successfully");

                        break;

                    case 4:
                        Console.WriteLine("--------------------------------");
                        Console.Write("Enter the Movie Id : ");
                        movieId = Convert.ToInt32(Console.ReadLine());

                        //Calling the Delete Movie Method
                        DeleteMovie(movieId);
                        Console.WriteLine("Movie Deleted Successfully");
                        break;
                    case 5:
                        Console.Write("Enter the Movie Title : ");
                        string movieTitle = Console.ReadLine();

                        //Calling the Search By Title Method
                        SearchByTitle(movieTitle);
                        break;

                    case 6:
                        Console.Write("Enter the Movie Genre : ");
                        string movieGenre = Console.ReadLine();

                        DisplayMoviesByGenre(movieGenre);
                        break;
                    case 7:
                        SortMoviesByRating();
                        break;
                }
            }
            while (choice != 0);
        }
    }
}
