using System.Text.Json.Serialization;

namespace GettingGym.Contracts.Subscriptions
{

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SubscriptionType
    {
        Free,
        Starter,
        Pro
    }
}
