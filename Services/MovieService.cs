using System.Net.Http.Json;
using MovieSearchApp.Models;

namespace MovieSearchApp.Services
{
    public class MovieService : IMovieService
    {
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;

    public MovieService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OmdbApi:ApiKey"]?? string.Empty;
        _baseUrl = configuration["OmdbApi:BaseUrl"] ?? "http://www.omdbapi.com/";
    }

        public async Task<MovieSearchResponse?> SearchMoviesAsync(string searchTerm)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<MovieSearchResponse>(
                    $"{_baseUrl}?apikey={_apiKey}&s={searchTerm}");
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching movies: {ex.Message}");
                return null;
            }
        }

        public async Task<MovieDetail?> GetMovieDetailsAsync(string imdbId)
        {
            try
            {
            var response = await _httpClient.GetFromJsonAsync<MovieDetail>(
                $"{_baseUrl}?apikey={_apiKey}&i={imdbId}&plot=full");
            return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting movie details: {ex.Message}");
                return null;
            }
        }
    }
}