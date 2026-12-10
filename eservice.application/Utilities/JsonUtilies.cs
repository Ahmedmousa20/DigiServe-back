using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace services.Utilities;

public static class JsonUtilies
{
    public static string SerializeObject<TValue>(this TValue jsonValue)
    {
        return JsonConvert.SerializeObject(
            jsonValue,
            new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
            }
        );
    }
}
