using System.ComponentModel.DataAnnotations;

namespace City.API.Core
{
    public class CityEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "İstanbul";
        public int Population { get; set; } = 15029231;
        public RgbCity Region { get; set; } = RgbCity.Marmara;
    }

}