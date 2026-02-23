using System.Text.Json;
using LolApi.Modells;

namespace LolApi
{
    internal class Program
    {
        static string version = "1.0";
        static List<Champion> champions = new List<Champion>();

        static async Task Main(string[] args)
        {
            await LoadVersion();
            Console.WriteLine(version);
            await LoadChampions();

        }
        static async Task LoadChampions()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    string url = $"https://ddragon.leagueoflegends.com/cdn/{version}/data/en_US/champion.json";
                    var responseAPI = await client.GetStringAsync(url);
                    var response = JsonSerializer.Deserialize<ChampionData>(responseAPI);
                    champions = response.Data.Values.ToList();
                    

                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Kapcsolodasi hiba:{httpEx.Message}");
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Hiba a JSON feldolgozasa soran: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba tortent: {ex.Message}");
            }
        }
        static async Task LoadVersion()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    string url = "https://ddragon.leagueoflegends.com/api/versions.json";
                    var responseAPI = await client.GetStringAsync(url);
                    string[] response = JsonSerializer.Deserialize<string[]>(responseAPI);
                    version = response[0];

                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Kapcsolodasi hiba:{httpEx.Message}");
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Hiba a JSON feldolgozasa soran: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba tortent: {ex.Message}");
            }
        }
    }
}
