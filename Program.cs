using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or ArithmeticException or IndexOutOfRangeException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement data)
{
    var players = data.GetProperty("players").EnumerateArray()
        .Select(player => player.GetString()?.Trim() ?? "").ToArray();
    int seats = data.GetProperty("seats_per_game").GetInt32();
    int rounds = data.GetProperty("rounds").GetInt32();
    if (players.Length < 2 || players.Length > 64 || players.Any(string.IsNullOrWhiteSpace)
        || new HashSet<string>(players, StringComparer.OrdinalIgnoreCase).Count != players.Length)
        throw new ArgumentException("Supply 2 to 64 distinct, nonempty player names.");
    if (seats < 2 || seats > players.Length || rounds < 1 || rounds > 1000)
        throw new ArgumentException("Choose at least two seats, no more seats than players, and 1 to 1,000 rounds.");

    var counts = players.Select(_ => new int[seats]).ToArray();
    var schedule = new List<object>(rounds);
    for (int r = 0; r < rounds; r++)
    {
        var active = new string[seats];
        var byes = new string[players.Length - seats];
        for (int i = 0; i < players.Length; i++)
        {
            int index = (r + i) % players.Length;
            if (i < seats)
            {
                active[i] = players[index];
                counts[index][i]++;
            }
            else
            {
                byes[i - seats] = players[index];
            }
        }
        schedule.Add(new { round = r + 1, seats = active, byes });
    }

    var audit = players.Select((player, i) =>
    {
        int games = counts[i].Sum();
        return new { player, first_seats = counts[i][0], games, byes = rounds - games, seat_counts = counts[i] };
    }).ToArray();
    return new { rounds, seats_per_game = seats, schedule, audit,
        first_seat_spread = audit.Max(row => row.first_seats) - audit.Min(row => row.first_seats) };
}
