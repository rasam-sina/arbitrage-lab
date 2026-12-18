namespace ArbitrageLab;

public record Level(decimal Price, int Units);
public record Request(Level[] Asks, Level[] Bids, decimal FeeBps, decimal Cash, int Inventory);
public record Fill(decimal Buy, decimal Sell, int Units, decimal Net);
public record Quote(int Units, decimal Cost, decimal Gross, decimal Fees, decimal Net, List<Fill> Fills);

public static class OrderBook
{
    // One fee rate per leg. The seller already holds inventory at the second venue.
    public static Quote Match(Request input)
    {
        if (input.FeeBps is < 0 or > 1000 || input.Cash is < 0 or > 100_000_000 ||
            input.Inventory is < 0 or > 1_000_000 || !Valid(input.Asks) || !Valid(input.Bids))
            throw new ArgumentException("Check prices, whole-unit quantities, funding and fees.");

        var asks = input.Asks.OrderBy(x => x.Price).ToArray();
        var bids = input.Bids.OrderByDescending(x => x.Price).ToArray();
        int a = 0, b = 0, units = 0;
        decimal cost = 0, gross = 0, fees = 0;
        decimal rate = input.FeeBps / 10_000m;
        var fills = new List<Fill>();
        while (a < asks.Length && b < bids.Length && units < input.Inventory)
        {
            var ask = asks[a];
            var bid = bids[b];
            var fee = rate * (ask.Price + bid.Price);
            var net = bid.Price - ask.Price - fee;
            // Sorted books guarantee every later price pair is at least as expensive.
            if (net <= 0) break;

            var limit = Math.Min(input.Inventory - units, Math.Min(ask.Units, bid.Units));
            var affordable = decimal.Floor((input.Cash - cost) / (ask.Price * (1 + rate)));
            var take = (int)Math.Min(limit, affordable);
            if (take == 0) break;
            fills.Add(new(ask.Price, bid.Price, take, net * take));
            cost += take * ask.Price * (1 + rate);
            fees += take * fee;
            gross += take * (bid.Price - ask.Price);
            units += take;
            if (take == ask.Units) a++;
            else asks[a] = ask with { Units = ask.Units - take };
            if (take == bid.Units) b++;
            else bids[b] = bid with { Units = bid.Units - take };
        }
        return new(units, cost, gross, fees, gross - fees, fills);
    }

    private static bool Valid(Level[] levels) => levels is { Length: > 0 and <= 100 } &&
        levels.All(x => x is { Price: >= 0.01m and <= 1_000_000, Units: > 0 and <= 1_000_000 }
            && decimal.Round(x.Price, 4) == x.Price);
}
