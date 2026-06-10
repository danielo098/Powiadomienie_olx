/*1
pobieranie strony,
odczyt ogłoszeń,
filtrowanie,
zapis do pliku,
alert na telefon.
 */
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Text.Json;

HttpClient client = new HttpClient();
decimal maxPrice = 150000;
string token = "8685937855:AAHiJ1JvsR4Z04f0wBVRtmqY6arq8soEc-s";
string chatId = "8400772982";

string html = await client.GetStringAsync(
    "https://www.olx.pl/nieruchomosci/dzialki/sprzedaz/nasielsk/q-dzia%C5%82ka-budowlana/");

var matches = Regex.Matches(
    html,
    @"""name"":""([^""]+)""[^}]*?""price"":(\d+)[^}]*?""url"":""([^""]+)"""
);
List<Offer> offers = new();

string filePath = "knownOffers.json";

List<string> knownUrls = new();

if (File.Exists(filePath))
{
    string json = File.ReadAllText(filePath);

    knownUrls = JsonSerializer.Deserialize<List<string>>(json)
                ?? new List<string>();
}
foreach (Match match in matches)
{
    offers.Add(new Offer
    {
        Title = match.Groups[1].Value,
        Price = decimal.Parse(match.Groups[2].Value),
        Url = match.Groups[3].Value
    });
}
Console.WriteLine($"DZIAŁKI DO {maxPrice:N0} zł");
Console.WriteLine();

foreach (var offer in offers)
{
    if (
        offer.Price <= maxPrice
        && offer.Title.Contains("budowl", StringComparison.OrdinalIgnoreCase)
        && !offer.Title.Contains("ROD", StringComparison.OrdinalIgnoreCase)
        && !offer.Title.Contains("rekreacyjna", StringComparison.OrdinalIgnoreCase)
    )
    {
        if (!knownUrls.Contains(offer.Url))
        {
            Console.WriteLine("NOWA OFERTA!");
            Console.WriteLine(offer.Title);
            Console.WriteLine($"{offer.Price} zł");
            Console.WriteLine(offer.Url);
            Console.WriteLine();

            string message =
            $"🏡 NOWA OFERTA\n\n" +
            $"{offer.Title}\n" +
            $"{offer.Price} zł\n\n" +
            $"{offer.Url}";

            string telegramUrl =
            $"https://api.telegram.org/bot{token}/sendMessage" +
            $"?chat_id={chatId}" +
            $"&text={Uri.EscapeDataString(message)}";

            await client.GetAsync(telegramUrl);

        }
    }
}
var allUrls = offers.Select(x => x.Url).ToList();

string outputJson = JsonSerializer.Serialize(
    allUrls,
    new JsonSerializerOptions
    {
        WriteIndented = true
    });

File.WriteAllText(filePath, outputJson);


public class Offer
{
    public string Title { get; set; }

    public decimal Price { get; set; }

    public string Url { get; set; }

}

