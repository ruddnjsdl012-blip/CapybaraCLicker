using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace CitrusFarm.Infrastructure
{
    // C#의 RunEarned와 서버의 run_earned를 서로 바꿔 주는 JSON 변환기.
    public static class JsonFormat
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            // 건물 이름 같은 사전의 키는 바꾸지 않는다.
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new SnakeCaseNamingStrategy(processDictionaryKeys: false, overrideSpecifiedNames: false),
            },

            // 날짜는 글자 그대로 받는다.
            DateParseHandling = DateParseHandling.None,
        };

        public static string Write(object value)
        {
            // 보낼 객체를 JSON으로 바꾼다.
            return JsonConvert.SerializeObject(value, Settings);
        }

        public static T Read<T>(string json)
        {
            // 받은 JSON을 객체로 바꾼다.
            return JsonConvert.DeserializeObject<T>(json, Settings);
        }
    }
}
