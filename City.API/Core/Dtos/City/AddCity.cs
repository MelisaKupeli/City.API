namespace City.API.Core.Dtos.City
{
    public class AddCity
    {
        public string Name { get; set; } = "İstanbul";
        public int Population { get; set; } = 15029231;
        public RgbCity Region { get; set; } = RgbCity.Marmara;
    }

}