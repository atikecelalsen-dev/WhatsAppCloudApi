using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppCloudApi
{
    public static class WhatsAppHelper
    {
        public static string AccessToken { get; set; }
        public static string PhoneNumberId { get; set; }
        public static string ApiVersion { get; set; } = "v22.0";

        public static async Task<WhatsAppResult> Send(
            string GsmNo,
            string Mesaj,
            string GonderilecekDosyaUrl = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AccessToken))
                    throw new Exception("AccessToken boş.");

                if (string.IsNullOrWhiteSpace(PhoneNumberId))
                    throw new Exception("PhoneNumberId boş.");

                GsmNo = GsmNo
                    .Replace("+", "")
                    .Replace(" ", "")
                    .Replace("-", "")
                    .Trim();

                string finalMesaj = Mesaj ?? "";

                if (!string.IsNullOrWhiteSpace(GonderilecekDosyaUrl))
                {
                    //finalMesaj += "\n\nAşağıdaki linkimizi kontrol edebilirsiniz:\n";
                    finalMesaj += "\n"+GonderilecekDosyaUrl;
                }

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", AccessToken);

                    var body = new
                    {
                        messaging_product = "whatsapp",
                        to = GsmNo,
                        type = "text",
                        text = new
                        {
                            preview_url = true,
                            body = finalMesaj
                        }
                    };

                    string json =
                        JsonConvert.SerializeObject(body);

                    HttpResponseMessage response =
                        await client.PostAsync(
                            $"https://graph.facebook.com/{ApiVersion}/{PhoneNumberId}/messages",
                            new StringContent(
                                json,
                                Encoding.UTF8,
                                "application/json"));

                    string result =
                        await response.Content.ReadAsStringAsync();

                    return new WhatsAppResult
                    {
                        Success = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode.ToString(),
                        ResponseText = result
                    };
                }
            }
            catch (Exception ex)
            {
                return new WhatsAppResult
                {
                    Success = false,
                    ErrorMessage = ex.ToString()
                };
            }
        }
    }
}