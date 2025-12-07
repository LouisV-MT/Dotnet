using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace MidtermTravel
{
    public class Trip
    {
        public int Id { get; set; }

        public string Destination { get; set; }

        public string TravellerName { get; set; }

        public string TravellerPassport { get; set; }

        public DateTime DepartureDate { get; private set; }

        public DateTime ReturnDate { get; private set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Destination) || Destination.Length < 2 || Destination.Length > 30)
            {
                throw new ArgumentException("Destination must be between 2 and 30 characters.");
            }

            if (string.IsNullOrWhiteSpace(TravellerName) || TravellerName.Length < 2 || TravellerName.Length > 30)
            {
                throw new ArgumentException("Traveler Name must be between 2 and 30 characters.");
            }

            if (string.IsNullOrWhiteSpace(TravellerPassport) ||
                !Regex.IsMatch(TravellerPassport, @"([A-Z])([0-9])"))
            {
                throw new ArgumentException("Passport must contain both letters and numbers.");
            }
        }

        public void SetDepartureReturnDates(DateTime dep, DateTime ret)
        {
            if (ret < dep)
            {
                throw new ArgumentException("The Return Date cannot be before the Departure Date.");
            }

            DepartureDate = dep;
            ReturnDate = ret;
        }
    }
}
