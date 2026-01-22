using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Pizzacase.Classes
{
    internal class InputValidation
    {
        // Function to validate name
        public static bool IsValidName(string name)
        {
            // You can define your own criteria for name validation
            // For example, ensuring it's not empty and contains only letters
            return !string.IsNullOrWhiteSpace(name) && Regex.IsMatch(name, @"^[a-zA-Z\s]+$");
        }

        // Function to validate address
        public static bool IsValidAddress(string address)
        {
            // You can define your own criteria for address validation
            // For example, ensuring it's not empty
            return !string.IsNullOrWhiteSpace(address);
        }

        // Function to validate city
        public static bool IsValidCity(string city)
        {
            // You can define your own criteria for city validation
            // For example, ensuring it's not empty and contains only letters
            return !string.IsNullOrWhiteSpace(city) && Regex.IsMatch(city, @"^[a-zA-Z\s]+$");
        }

        // Function to validate postal code
        public static bool IsValidPostalCode(string postalCode)
        {
            // You can define your own criteria for postal code validation
            // For example, ensuring it's not empty and follows a specific format
            return !string.IsNullOrWhiteSpace(postalCode) && Regex.IsMatch(postalCode, @"^\d{4}\s?[A-Z]{2}$");
        }
    }
}

