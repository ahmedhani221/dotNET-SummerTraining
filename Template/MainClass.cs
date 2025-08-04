namespace SummerTraining_Session1.CLASSES;

public class MainClass
{
    public static void Main(string[] args)
    {
        Context context = new Context();
        
        
        // Question 1: Get a list of all movie titles that contain the word "The" and sort them alphabetically
        var moviesContainsThe =  context.movies.Where(m => m.title.Contains("The")).OrderBy(m => m.title).Select(m => m.title);
        
        // Question 2: Retrieve a list of movies with a title length greater than 10 characters, and project only the title and ID
        var titleMoreThan10 = context.movies.Where(m => m.title.Length > 10).OrderBy(m=> m.title).Select(m => new {m.title, m.id});
        
        // Question 3: Find the first movie(alphabetically) whose title starts with the letter "I"
        var firstMovieStartsWithI = context.movies.OrderBy(m => m.title).FirstOrDefault(m => m.title.StartsWith('I'));
        
        // Question 4: Join the movies with their respective directors and return a list of anonymous objects with movie title and director name
        var movieDirector = context.movies.Join(context.directors, m => m.directorId, d => d.id,
            (m, d) => new { m.title, d.name });

        // Question 5: Find all movies directed by British directors by joining the Movie, Director, and Nationality collections
        var britishDirectors = context.movies
            .Join(context.directors, m => m.directorId, d => d.id, (m, d) => new { movieTitle = m.title, directorNationality = d.nationalityId })
            .Join(context.nationalities, md => md.directorNationality, n => n.id, (md, n) => new { md.movieTitle, n.name })
            .Where(res => res.name.Equals("British"));

        // foreach (var movie in britishDirectors)
        // {
        //     Console.WriteLine(movie.movieTitle + " " + movie.name);
        // }
        
        // Question 6: Group movies by director and list each director's name along with the number of movies they directed
        var movieGroupedbyDirector = context.directors
            .Join(context.movies, d => d.id, m => m.directorId, (d, m) => new { directorName = d.name })
            .GroupBy(d => d.directorName).Select(res => new { directorName = res.Key, moviesCount = res.Count() });


        // foreach (var director in movieGroupedbyDirector)
        // {
        //     Console.WriteLine(director);
        // }

        // Question 7: Group all movies by their director’s nationality and calculate how many movies each nationality produced
        var moviesProducedBy = context.movies.Join(context.directors, m => m.directorId, d => d.id, (m, d) => new { m, directorNationality = d.nationalityId })
            .Join(context.nationalities, md => md.directorNationality, n => n.id, (md, n) => new {movies = md.m, nationalityName = n.name })
            .GroupBy(n => n.nationalityName).Select(res => new {nationality = res.Key, moviesCount = res.Count()});

        //foreach (var nation in moviesProducedBy)
        //{
        //    Console.WriteLine(nation);
        //}


        // Question 8: Calculate the average movie ID for each director (group by director name, then average their movie IDs)
        var avgMovieID = context.directors
            .Join(context.movies, d => d.id, m => m.directorId, (d, m) => new { directorName = d.name, movieID = m.id })
            .GroupBy(md => md.directorName)
            .Select(res => new { directorName = res.Key, avgMoviesID = res.Average(id => id.movieID) });

        // foreach (var direc in avgMovieID)
        // {
        //     Console.WriteLine(direc.directorName + ' ' + direc.avgMoviesID);
        // }
        
        // Question 9: Aggregate all movie titles into a single comma , separated string(use Aggregate)
        var aggMovieTitles = context.movies.Select(m => m.title).Aggregate((title1, title2) => title1 + ", " + title2);
        
        // Question 10: Skip the first 2 movies(ordered by title) and take the next 3.Return only their titles
        var orderedMoviesTitle = context.movies.OrderBy(m => m.title).Skip(2).Take(3).Select(m => m.title);
        
        // Question 11: Get the top 2 directors(by number of movies directed) and list their names and counts
        var top2Directors = movieGroupedbyDirector.OrderByDescending(m => m.moviesCount).Take(2);

        // foreach (var direc in top2Directors)
        // {
        //     Console.WriteLine(direc);
        // }
        
        // Question 12: Take all movies except those directed by Quentin Tarantino and return their titles
        var notDirectedByQuen = context.movies
            .Join(context.directors, m => m.directorId, d => d.id, (m, d) => new { movie = m, directorName = d.name })
            .Where(md => !md.directorName.Equals("Quentin Tarantino")).Select(md => md.movie.title);

        // foreach (var movie in notDirectedByQuen)
        // {
        //     Console.WriteLine(movie);
        // }
        
        // Question 13: Check if there are any movies directed by Wes Anderson
        var moviesByWes = context.movies
            .Join(context.directors, m => m.directorId, d => d.id, (m, d) => new { m.title, d.name })
            .Any(md => md.name == "Wes Anderson");


        //Console.WriteLine(moviesByWes);

        // Question 14: Find the single movie(using Single) with the title "Inception" and throw an error if not exactly one match
        try
        {
            var movie = context.movies.Single(m => m.title == "Inception");
            Console.WriteLine($"Found movie: {movie.title}");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Error: There is not exactly one movie titled 'Inception'.");
        }


        // Question 15: Use GroupJoin to produce a list of directors, each with their corresponding list of movie titles
        var directorsMovieTitles = context.directors
            .GroupJoin(context.movies, d => d.id, m => m.directorId, 
            (d, m) => new { DirectorName = d.name, MoviesTitle = m.Select(mtitle => mtitle.title) });

        //foreach (var director in directorsMovieTitles)
        //{
        //    Console.Write(director.DirectorName + ": ");
        //    Console.WriteLine(string.Join(", ", director.MoviesTitle));
        //}

        // Question 16: Create a list of all combinations of directors and movie titles using SelectMany
        var selDirectorsMovieTitles = context.directors.SelectMany(m => context.movies, (d, m) => new { m.title, d.name }).ToList();

        //foreach (var selDirector in selDirectorsMovieTitles) 
        //{
        //    Console.WriteLine(selDirector);
        //}

        // Question 17: Join all movies with their directors and nationalities and return an object with: Title, DirectorName, NationalityName
        var allMoviesTitleDirectorNationality = context.movies
            .Join(context.directors, m => m.directorId, d => d.id,
                (m, d) => new { movieTitle = m.title, directorName = d.name, directorNationality = d.nationalityId })
            .Join(context.nationalities, md => md.directorNationality, n => n.id,
                (md, n) => new { Title = md.movieTitle, DirectorName = md.directorName, NationalityName = n.name });

        //foreach (var line in allMoviesTitleDirectorNationality)
        //{
        //    Console.WriteLine(line);
        //}

        // Question 18: Count the total number of unique directors who have made at least one movie
        var totalOfUniqueDirectors = context.movies.Select(m => m.directorId).Distinct().Count();

        // Question 19: Create a dictionary of movie ID as key and "Title by DirectorName" as value
        var movieDict = context.movies.Join(context.directors, m => m.directorId, d => d.id, (m, d) => new { movieID = m.id, Value = $"{m.title} by {d.name}"}).ToDictionary(m => m.movieID, m => m.Value);
        //Console.WriteLine(movieDict[1]);
    }

}