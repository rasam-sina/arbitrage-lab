# Arbitrage Lab

A deterministic two-venue order book simulator. Find out how much of a displayed spread survives fees, limited depth and pre-funded inventory.

![Five bid and ask levels, matched fills and net proceeds after fees](docs/demo.png)

[Mobile preview](docs/mobile.png) · [C# source](src/) · [Tests](tests/) · [CI workflow](.github/workflows/test.yml)

## Run locally

Install the **.NET 10 SDK**. The browser UI uses plain HTML, CSS and JavaScript. No database, credentials or separate frontend build is required.

```sh
git clone https://github.com/rasam-sina/arbitrage-lab.git
cd arbitrage-lab
dotnet run --project src -- --urls http://127.0.0.1:5212
```

Open [the local demo](http://127.0.0.1:5212) in your browser. The app keeps no saved sessions.

## Try it

Start with a fee of 15 basis points on each leg. The first four units buy at 100.00 and sell at 101.40. The next unit must buy at 100.20 because the first ask has been exhausted.

- Raise the fee to 120 basis points. Even the best pair becomes unprofitable.
- Reset, then reduce sell inventory to one. Only the best unit fills.
- Set buying power to 100. The first offer costs 100.15 including the fee, so it cannot fill.

## How it works

[OrderBook.Match](src/OrderBook.cs) sorts asks ascending and bids descending, then advances across both books. Each step takes the smallest available quantity across the two levels, remaining inventory and affordable units.

```text
rate      = fee in basis points / 10000
net/unit  = bid − ask − (bid + ask) × rate
cash/unit = ask × (1 + rate)
```

A nonpositive marginal result ends the walk. The best remaining bid can only fall and the best remaining ask can only rise. Sorting costs O(n log n + m log m). The walk is linear in the combined number of levels.

[POST /quote](src/Program.cs) accepts the books, cash, inventory and fee rate. The response includes every fill. Tests check both fees, balance limits, partial depth and input immutability.

## Run the tests

```sh
dotnet test tests --configuration Release
```

The xUnit suite uses synthetic inputs and runs without a server. The first restore downloads test packages from NuGet.

## Scope

North and South are fictional venues. The simulator uses whole units and decimal prices. It omits latency, transfer costs and market impact outside the supplied levels. It cannot place orders.

## Usage

Published for portfolio review and local evaluation. See [LICENSE](LICENSE) for terms.
