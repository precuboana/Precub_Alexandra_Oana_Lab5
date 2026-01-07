using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Precub_Alexandra_Oana_Lab5.Models;
namespace Precub_Alexandra_Oana_Lab5.Services
{
    public class RiskPredictionService: IRiskPredictionService
    {
        //        private readonly HttpClient _httpClient;
        //        public RiskPredictionService(HttpClient httpClient)
        //        {
        //            _httpClient = httpClient;
        //        }
        //        public async Task<string> PredictRiskAsync(RiskInput input)
        //        {
        //            // POST către /predict
        //            var response = await _httpClient.PostAsJsonAsync("/predict", input);
        //            response.EnsureSuccessStatusCode();
        //            // Structura exactă a răspunsului depinde de API.
        //            // De obicei, Model Builder generează un JSON de forma:
        //            // { "Prediction": "Moderate Risk", ... }
        //            var result = await response.Content.ReadFromJsonAsync<RiskApiResponse>();
        //            return result?.predictedLabel;
        //        }
        //        // clasă internă pentru maparea răspunsului
        //        private class RiskApiResponse
        //        {
        //            public string predictedLabel { get; set; }
        //        }
        //    }
        //}
        private readonly HttpClient _httpClient;
        public RiskPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> PredictRiskAsync(RiskInput input)
        {
            // 1. trimite cerere
            var response = await _httpClient.PostAsJsonAsync("/predict", input);

            // (RAW JSON)
            var jsonString = await response.Content.ReadAsStringAsync();

            // 2. returneaza eroarea direct
            if (!response.IsSuccessStatusCode)
            {
                return $"ERROR STATUS {response.StatusCode}: {jsonString}";
            }

            // 3. incearca deserealizarea
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                var result = System.Text.Json.JsonSerializer.Deserialize<RiskApiResponse>(jsonString, options);

                // vezi daca ob. e gol sau prop. e goala
                if (result == null || string.IsNullOrEmpty(result.predictedLabel))
                {
                    //json brut ca sa vedem numele campurilor
                    return $"DEBUG_JSON_MISMATCH: {jsonString}";
                }

                return result.predictedLabel;
            }
            catch (Exception ex)
            {
                return $"DEBUG_EXCEPTION: {ex.Message} || JSON: {jsonString}";
            }
        }
        // mapam rasp
        private class RiskApiResponse
        {
            public string predictedLabel { get; set; }
        }
    }
}
