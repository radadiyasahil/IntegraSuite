using Microsoft.Extensions.Configuration;
using OneSignalApi.Api;
using OneSignalApi.Client;
using OneSignalApi.Model;

namespace IntegraSuite.Services
{
    public class OneSignalService
    {
        private readonly string _oneSignalAppId;
        private readonly DefaultApi _oneSignalApi;
        public OneSignalService(IConfiguration config)
        {
            _oneSignalAppId = config["OneSignal:appId"];
            var apiKey = config["OneSignal:apiKey"];

            var configuration = new Configuration();
            configuration.BasePath = "https://onesignal.com/api/v1";
            configuration.AccessToken = apiKey;
            configuration.ApiKey.Add("Authorization", $"Basic {apiKey}");
            _oneSignalApi = new DefaultApi(configuration);
        }

        public string SendOneSignalNotificationToAll(string title, string content, string players)
        {
            var notification = new Notification(appId: _oneSignalAppId)
            {
                Contents = new StringMap(en: content),
                Headings = new StringMap(en: title),
                IncludePlayerIds = new List<string> { players },
                //IncludedSegments = new List<string> { "All" }
            };
            try
            {
                var result = _oneSignalApi.CreateNotification(notification);
                return result.ToString();
            }
            catch (Exception ex)
            {
                return "Exception : " + ex.Message;
            }
        }
    }
}

