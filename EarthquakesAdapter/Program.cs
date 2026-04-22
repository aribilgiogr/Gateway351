using HtmlAgilityPack;
using System.Globalization;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("koeri", cfg =>
{
    cfg.BaseAddress = new Uri("http://www.koeri.boun.edu.tr/scripts/sondepremler.asp");
});

builder.Services.AddSingleton<IEarthquakeAdapter, EarthquakeAdapter>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/", async (IEarthquakeAdapter adapter) => await adapter.GetAsync());

app.Run();

public record EarthquakeModel
{
    public DateTime OccuredAt { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public double Depth { get; init; }
    public double Magnitude { get; init; }
    public string Location { get; init; } = null!;
}

public interface IEarthquakeAdapter
{
    Task<IEnumerable<EarthquakeModel>> GetAsync();
}

public class EarthquakeAdapter(IHttpClientFactory factory) : IEarthquakeAdapter
{
    private readonly HttpClient client = factory.CreateClient("koeri");

    public async Task<IEnumerable<EarthquakeModel>> GetAsync()
    {
        var response = await client.GetAsync("");
        if (response.IsSuccessStatusCode)
        {
            var response_string = await response.Content.ReadAsStringAsync();
            var doc = new HtmlDocument();
            doc.LoadHtml(response_string);
            string pre = doc.DocumentNode.SelectSingleNode("//pre").InnerText.Trim();
            if (!string.IsNullOrEmpty(pre))
            {
                var lines = pre.Split('\n').Skip(6);
                var earthquakes = new List<EarthquakeModel>();
                foreach (var line in lines)
                {
                    var parts = Regex.Split(line, @"\s{2,}");
                    earthquakes.Add(new()
                    {
                        OccuredAt = DateTime.Parse(parts[0]),
                        Latitude = double.Parse(parts[1], CultureInfo.InvariantCulture),
                        Longitude = double.Parse(parts[2], CultureInfo.InvariantCulture),
                        Depth = double.Parse(parts[3], CultureInfo.InvariantCulture),
                        Magnitude = double.Parse(parts[5], CultureInfo.InvariantCulture),
                        Location = parts[7]
                    });
                }
                return earthquakes;
            }
        }
        return [];
    }
}