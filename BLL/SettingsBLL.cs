using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Only the 6 allowed platform settings can be saved.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class SettingsBLL
    {
        public const string PlatformName = "PlatformName";
        public const string PlatformTagline = "PlatformTagline";
        public const string ContactEmail = "ContactEmail";
        public const string ContactPhone = "ContactPhone";
        public const string ContactAddress = "ContactAddress";
        public const string FooterCopyright = "FooterCopyright";

        private static readonly string[] KnownKeys =
        {
            PlatformName,
            PlatformTagline,
            ContactEmail,
            ContactPhone,
            ContactAddress,
            FooterCopyright
        };

        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Gets settings.
        public static Dictionary<string, string> GetSettings()
        {
            Dictionary<string, string> values = new Dictionary<string, string>();
            foreach (SystemSetting setting in SettingsDAL.GetAllSettings())
            {
                values[setting.SettingKey] = setting.SettingValue;
            }
            return values;
        }

        // Gets value.
        public static string GetValue(string settingKey, string fallback)
        {
            if (Array.IndexOf(KnownKeys, settingKey) < 0)
            {
                return fallback;
            }

            string value = SettingsDAL.GetSettingValue(settingKey);
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback;
            }
            return value;
        }

        // Creates a new settings.
        public static void SaveSettings(string platformName, string platformTagline, string contactEmail, string contactPhone, string contactAddress, string footerCopyright)
        {
            string name = ValidateRequired(platformName, 80, "Platform name is required.");
            string tagline = ValidateLength(platformTagline, 200, "Please keep the tagline under 200 characters.");
            string email = ValidateEmail(contactEmail);
            string phone = ValidateLength(contactPhone, 40, "Please keep the phone number under 40 characters.");
            string address = ValidateLength(contactAddress, 200, "Please keep the address under 200 characters.");
            string footer = ValidateLength(footerCopyright, 200, "Please keep the footer text under 200 characters.");

            // Explicit mapping only: unknown keys can never be written.
            SettingsDAL.UpdateSetting(PlatformName, name);
            SettingsDAL.UpdateSetting(PlatformTagline, tagline);
            SettingsDAL.UpdateSetting(ContactEmail, email);
            SettingsDAL.UpdateSetting(ContactPhone, phone);
            SettingsDAL.UpdateSetting(ContactAddress, address);
            SettingsDAL.UpdateSetting(FooterCopyright, footer);
        }

        // Makes sure required is valid.
        private static string ValidateRequired(string value, int maxLength, string requiredMessage)
        {
            string clean = value == null ? string.Empty : value.Trim();
            if (string.IsNullOrWhiteSpace(clean))
            {
                throw new ArgumentException(requiredMessage);
            }
            if (clean.Length > maxLength)
            {
                throw new ArgumentException(requiredMessage);
            }
            return clean;
        }

        // Makes sure length is valid.
        private static string ValidateLength(string value, int maxLength, string message)
        {
            string clean = value == null ? string.Empty : value.Trim();
            if (clean.Length > maxLength)
            {
                throw new ArgumentException(message);
            }
            return clean;
        }

        // Makes sure email is valid.
        private static string ValidateEmail(string value)
        {
            string clean = value == null ? string.Empty : value.Trim();
            if (string.IsNullOrWhiteSpace(clean))
            {
                return clean;
            }
            if (clean.Length > 254 || !EmailPattern.IsMatch(clean))
            {
                throw new ArgumentException("Please enter a valid contact email address.");
            }
            return clean;
        }
    }
}
