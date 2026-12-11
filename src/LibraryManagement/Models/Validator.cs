using System;

namespace LibraryManagement.Models
{
    /// <summary>
    /// Small helper used by the model classes to validate text values.
    /// </summary>
    internal static class Validator
    {
        /// <summary>Trims the text and throws ArgumentException if it is empty or too long.</summary>
        public static string RequireText(string value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(fieldName + " is required.");

            string text = value.Trim();
            if (text.Length > maxLength)
                throw new ArgumentException(fieldName + " cannot be longer than " + maxLength + " characters.");

            return text;
        }
    }
}
