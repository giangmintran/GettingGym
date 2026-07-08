using System.Text.Json.Serialization;

namespace GettingGym.Contracts.Profiles
{

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProfileType { Admin, Trainer, Participant }
}
