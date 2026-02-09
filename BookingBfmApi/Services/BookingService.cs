using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static BookingBfmApi.DTOs.BookingModels;

namespace BookingBfmApi.Services
{
    public class BookingService
    {
        private readonly HttpClient _httpClient;

        public BookingService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<string> CreatePnrAsync(string accessToken, BookingRequest requestData)
        {
            // api 網址
            string apiUrl = "https://stdp.sabretn.com.tw/function/pnr/create";

            // Json 內容
            var jsonContent = JsonSerializer.Serialize(requestData, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase // 轉成小寫駝峰 (firstName)
            });

            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // 設定 Headers
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // 發送 Post 請求
            var response = await _httpClient.PostAsync(apiUrl, httpContent);

            if (response.IsSuccessStatusCode)
            {
                var resultJson = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<BookingResponse>(resultJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // 回傳 PNR 代號 (例如: XT8K2M)
                return result.PnrCode;
            }
            else
            {
                // 處理錯誤 (例如 Token 過期或資料有誤)
                throw new Exception($"Booking Failed: {response.StatusCode}");
            }
        }
    }
}
