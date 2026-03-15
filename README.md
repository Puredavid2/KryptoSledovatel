# KryptoSledovatel 🕵️‍♂️📈

A robust, automated .NET Worker Service that continuously tracks cryptocurrency prices and logs them into a local database. Built as a portfolio project to demonstrate backend development, API integration, and database management skills.

## ✨ Features
- **Background Processing:** Utilizes .NET `BackgroundService` to run a continuous, non-blocking tracking loop.
- **Live API Integration:** Fetches real-time cryptocurrency data from the [CoinGecko API](https://www.coingecko.com/en/api).
- **Database Logging:** Uses Entity Framework Core to store tracked coins and their historical price logs in an SQLite database.
- **Resilient & Polite:** Implements `try-catch` blocks for network errors, obeys API rate limits with delayed intervals, and uses a custom `User-Agent` header to bypass basic bot-protections.
- **Data Seed:** Automatically seeds the database with initial tracking targets (e.g., Bitcoin) upon the first run.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET (Worker Service template)
- **Database:** SQLite
- **ORM:** Entity Framework Core (EF Core)
- **Networking:** `IHttpClientFactory`
- **Data Parsing:** `System.Text.Json` (`JsonDocument`)

## ⚙️ How it works
1. The service connects to the SQLite database (`krypto.db`).
2. It queries the `TrackedCoins` table for active cryptocurrencies.
3. For each active coin, it sends an HTTP GET request to the CoinGecko API.
4. It parses the incoming JSON response to extract the current USD price.
5. It saves the result (or the error message, if the request failed) into the `CoinPriceLogs` table with an exact timestamp.
6. The thread sleeps for 15 seconds before starting the next cycle to respect API rate limits.

## 🚀 Getting Started

To run this project locally:

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Open the **Package Manager Console** and run `Update-Database` to create the local SQLite database and apply migrations.
4. Press **F5** to run the application. The terminal will show the live price updates, and the data will be logged into your local `.db` file.

---
*Developed by [Puredavid2]*
