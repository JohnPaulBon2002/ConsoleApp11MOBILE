using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace MobileBankingApp.Validators
{
    public static class InputValidator
    {
        public static bool IsValidFullName(string input, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Error: Name cannot be empty.";
                return false;
            }

            input = input.Trim();

            if (input.Any(char.IsDigit))
            {
                errorMessage = "Error: Name cannot contain numbers. Please use letters only.";
                return false;
            }

            if (!Regex.IsMatch(input, @"^[a-zA-Z]+( [a-zA-Z]+)+$"))
            {
                if (Regex.IsMatch(input, @"[^a-zA-Z\s]"))
                {
                    errorMessage = "Error: Name contains special characters. Use letters and spaces only.";
                    return false;
                }

                if (input.Contains("  "))
                {
                    errorMessage = "Error: Name contains multiple consecutive spaces.";
                    return false;
                }

                if (input.StartsWith(" "))
                {
                    errorMessage = "Error: Name starts with a space.";
                    return false;
                }

                if (input.EndsWith(" "))
                {
                    errorMessage = "Error: Name ends with a space (incomplete). Please complete your full name.";
                    return false;
                }

                errorMessage = "Error: Invalid name format. Use letters only (e.g., Juan Dela Cruz).";
                return false;
            }

            string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length < 2)
            {
                errorMessage = "Error: Please enter your complete name (First and Last name required).";
                return false;
            }

            foreach (var word in words)
            {
                if (word.Length < 2)
                {
                    errorMessage = $"Error: '{word}' is too short. Each name must be at least 2 letters.";
                    return false;
                }

                if (word.Any(char.IsDigit))
                {
                    errorMessage = $"Error: '{word}' contains numbers. Names must contain letters only.";
                    return false;
                }
            }

            if (words.Any(w => w.Length == 1))
            {
                errorMessage = "Error: Initials are not allowed. Please enter your complete full name.";
                return false;
            }

            return true;
        }

        public static bool IsValidMobileNumber(string input, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Error: Mobile number cannot be empty.";
                return false;
            }

            input = input.Trim();

            if (input.Any(char.IsLetter))
            {
                errorMessage = "Error: Mobile number cannot contain letters. Use numbers only.";
                return false;
            }

            if (input.Contains(" "))
            {
                errorMessage = "Error: Mobile number cannot contain spaces.";
                return false;
            }

            if (!Regex.IsMatch(input, @"^\d+$"))
            {
                errorMessage = "Error: Mobile number must contain only numbers (0-9).";
                return false;
            }

            if (input.Length != 11)
            {
                errorMessage = $"Error: Mobile number must be exactly 11 digits (you entered {input.Length}).";
                return false;
            }

            if (!input.StartsWith("09"))
            {
                errorMessage = "Error: Mobile number must start with '09' (e.g., 09123456789).";
                return false;
            }

            return true;
        }

        public static bool IsValidPIN(string input, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Error: PIN cannot be empty.";
                return false;
            }

            if (input.Any(char.IsLetter))
            {
                errorMessage = "Error: PIN cannot contain letters. Use numbers only.";
                return false;
            }

            if (input.Contains(" "))
            {
                errorMessage = "Error: PIN cannot contain spaces.";
                return false;
            }

            if (!Regex.IsMatch(input, @"^\d{4}$"))
            {
                errorMessage = "Error: PIN must be exactly 4 digits (e.g., 1234).";
                return false;
            }

            return true;
        }

        public static bool IsValidAmount(string input, out decimal amount, out string errorMessage)
        {
            errorMessage = string.Empty;
            amount = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Error: Amount cannot be empty.";
                return false;
            }

            input = input.Trim();

            if (input.Any(char.IsLetter))
            {
                errorMessage = "Error: Amount cannot contain letters. Use numbers only.";
                return false;
            }

            if (input.Contains(" "))
            {
                errorMessage = "Error: Amount cannot contain spaces.";
                return false;
            }

            if (!Regex.IsMatch(input, @"^\d+(\.\d{1,2})?$"))
            {
                errorMessage = "Error: Amount must be a valid number (e.g., 100 or 100.50).";
                return false;
            }

            if (!decimal.TryParse(input, out amount))
            {
                errorMessage = "Error: Invalid amount format.";
                return false;
            }

            if (amount <= 0)
            {
                errorMessage = "Error: Amount must be greater than zero.";
                return false;
            }

            return true;
        }
    }
}