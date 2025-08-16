using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace City.API.Core
{
    [JsonConverter(typeof(JsonStringEnumConverter))] // Converts enum to string in JSON
    public enum RgbCity
    {
        Marmara = 1,
        Anadolu = 2,
        ege = 3,
        Karadeniz = 4,
    }

}