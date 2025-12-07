using CsvHelper.Configuration;

namespace MidtermTravel
{
    public sealed class TripMap : ClassMap<Trip>
    {
        public TripMap()
        {
            Map(m => m.TravellerName).Index(0).Name("Traveler Name");
            Map(m => m.TravellerPassport).Index(1).Name("Passport");
            Map(m => m.Destination).Index(2).Name("Destination");
            Map(m => m.DepartureDate).Index(3).Name("DepartureTime").TypeConverterOption.Format("d");
            Map(m => m.ReturnDate).Index(4).Name("Return Time").TypeConverterOption.Format("d");
        }
    }
}