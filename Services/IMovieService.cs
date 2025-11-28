using MovieSearchApp.Models;
namespace MovieSearchApp.Services;
public interface IMovieService
{
    Task<MovieSearchResponse?> SearchMoviesAsync(string searchTerm);
    Task<MovieDetail?> GetMovieDetailsAsync(string imdbId);
}