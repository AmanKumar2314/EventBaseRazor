using System.Net;

var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5008";
using var client = new HttpClient();

Console.WriteLine($"Running smoke tests against {baseUrl}");

async Task DoGet(string path)
{
    var res = await client.GetAsync(baseUrl + path);
    Console.WriteLine($"GET {path} -> {(int)res.StatusCode} {res.StatusCode}");
}

async Task DoPostRegistration(int eventId)
{
    var get = await client.GetAsync(baseUrl + $"/Register?eventId={eventId}");
    if (!get.IsSuccessStatusCode) { Console.WriteLine("Cannot load register page"); return; }

    // naive POST without antiforgery token — server will still accept if validate skipped, but we use a simple form post that may fail.
    var form = new Dictionary<string, string>
    {
        ["Registration.EventId"] = eventId.ToString(),
        ["Registration.Name"] = "Smoke Tester",
        ["Registration.Email"] = $"smoke{eventId}@example.com"
    };

    var post = await client.PostAsync(baseUrl + "/Register", new FormUrlEncodedContent(form));
    Console.WriteLine($"POST /Register -> {(int)post.StatusCode} {post.StatusCode}");
}

await DoGet("/");
await DoGet($"/Events/Details?eventId=1");
await DoPostRegistration(1);

Console.WriteLine("Smoke tests complete.");
