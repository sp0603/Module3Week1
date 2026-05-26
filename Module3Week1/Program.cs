using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;

namespace ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Pokemon API endpoint
                    string url = "https://pokeapi.co/api/v2/pokemon";

                    HttpResponseMessage response = await client.GetAsync(url);

                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();

                    PokemonResponse data =
                        JsonSerializer.Deserialize<PokemonResponse>(responseBody);

                    foreach (var pokemon in data.results)
                    {
                        Console.WriteLine($"Pokemon Name: {pokemon.name}");
                        Console.WriteLine($"Pokemon URL: {pokemon.url}\n" );
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
    }

    public class PokemonResponse // my root function from module 2
    {
        public List<Pokemon> results { get; set; }
    }

    public class Pokemon
    {
        public string name { get; set; }
        public string url { get; set; }
    }
}