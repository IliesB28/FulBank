using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using fulbank.Models;

namespace fulbank.Services
{
    /// <summary>
    /// Service de récupération des cours crypto via FreeCryptoAPI.com
    /// Endpoint: https://api.freecryptoapi.com/v1
    /// Authentification: Bearer Token
    /// </summary>
    public static class CoinGeckoService
    {
        private static readonly HttpClient _httpClient;
        private static readonly string BASE_URL = "https://api.freecryptoapi.com/v1";
        private static readonly string API_KEY = "1wx4bmev7y00omfl18e2";

        // Taux de conversion USD → EUR (mis à jour dynamiquement)
        private static decimal _tauxEurUsd = 0.856m;
        private static DateTime _derniereMajTaux = DateTime.MinValue;

        private static readonly string[] SUPPORTED_CRYPTOS = { "BTC", "ETH", "USDT", "BNB" };

        static CoinGeckoService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", API_KEY);
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        /// <summary>
        /// Met à jour le taux USD→EUR via l'API gratuite open.er-api.com
        /// </summary>
        private static async Task RefreshTauxEurAsync()
        {
            if ((DateTime.Now - _derniereMajTaux).TotalMinutes < 5)
                return;

            try
            {
                var response = await _httpClient.GetStringAsync("https://open.er-api.com/v6/latest/USD");
                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty("rates", out var rates)
                    && rates.TryGetProperty("EUR", out var eurRate))
                {
                    _tauxEurUsd = eurRate.GetDecimal();
                    _derniereMajTaux = DateTime.Now;
                }
            }
            catch { /* fallback sur le taux statique 0.856 */ }
        }

        /// <summary>
        /// Parse les données d'un symbole depuis la réponse JSON
        /// </summary>
        private static Cours? ParseSymbolData(JsonElement symbolElement, decimal eurRate)
        {
            try
            {
                string symbol = symbolElement.GetProperty("symbol").GetString() ?? "";

                decimal lastUsd = 0;
                if (symbolElement.TryGetProperty("last", out var lastVal))
                    decimal.TryParse(lastVal.GetString(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out lastUsd);

                decimal change24h = 0;
                if (symbolElement.TryGetProperty("daily_change_percentage", out var changeVal))
                    decimal.TryParse(changeVal.GetString(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out change24h);

                decimal highUsd = 0;
                if (symbolElement.TryGetProperty("highest", out var highVal))
                    decimal.TryParse(highVal.GetString(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out highUsd);

                decimal lowUsd = 0;
                if (symbolElement.TryGetProperty("lowest", out var lowVal))
                    decimal.TryParse(lowVal.GetString(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out lowUsd);

                decimal volumeEstime = (highUsd - lowUsd) * lastUsd * 1000m;

                return new Cours
                {
                    Cryptomonnaie = symbol,
                    Taux = Math.Round(lastUsd * eurRate, 2),
                    Variation24h = Math.Round(change24h, 2),
                    Volume24h = Math.Round(volumeEstime * eurRate, 0),
                    DateHeure = DateTime.Now
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Récupère les prix actuels de BTC, ETH, USDT, BNB en EUR
        /// </summary>
        public static async Task<Dictionary<string, decimal>> GetCurrentPricesAsync()
        {
            var prices = new Dictionary<string, decimal>();

            try
            {
                await RefreshTauxEurAsync();

                var symbols = string.Join("+", SUPPORTED_CRYPTOS);
                var url = $"{BASE_URL}/getData?symbol={symbols}";
                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty("symbols", out var symbolsArray))
                {
                    foreach (var sym in symbolsArray.EnumerateArray())
                    {
                        var cours = ParseSymbolData(sym, _tauxEurUsd);
                        if (cours != null)
                            prices[cours.Cryptomonnaie] = cours.Taux;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur FreeCryptoAPI: {ex.Message}");
            }

            return prices;
        }

        /// <summary>
        /// Récupère les cours détaillés de toutes les cryptos
        /// </summary>
        public static async Task<List<Cours>> GetDetailedCoursAsync()
        {
            var coursList = new List<Cours>();

            try
            {
                await RefreshTauxEurAsync();

                var symbols = string.Join("+", SUPPORTED_CRYPTOS);
                var url = $"{BASE_URL}/getData?symbol={symbols}";
                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty("symbols", out var symbolsArray))
                {
                    foreach (var sym in symbolsArray.EnumerateArray())
                    {
                        var cours = ParseSymbolData(sym, _tauxEurUsd);
                        if (cours != null)
                            coursList.Add(cours);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur FreeCryptoAPI: {ex.Message}");
            }

            return coursList;
        }

        /// <summary>
        /// Récupère le cours d'une seule crypto en EUR
        /// </summary>
        public static async Task<Cours?> GetCryptoPriceAsync(string crypto)
        {
            try
            {
                await RefreshTauxEurAsync();

                var url = $"{BASE_URL}/getData?symbol={crypto}";
                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty("symbols", out var symbolsArray))
                {
                    foreach (var sym in symbolsArray.EnumerateArray())
                    {
                        return ParseSymbolData(sym, _tauxEurUsd);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur FreeCryptoAPI ({crypto}): {ex.Message}");
            }

            return null;
        }
    }
}
