using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for settings (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class SettingsDAL
    {
        // Gets all settings.
        public static List<SystemSetting> GetAllSettings()
        {
            List<SystemSetting> settings = new List<SystemSetting>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT SettingId, SettingKey, SettingValue, UpdatedAt FROM SystemSettings ORDER BY SettingKey"))
            {
                while (reader.Read())
                {
                    SystemSetting setting = new SystemSetting();
                    setting.SettingId = DbHelper.GetInt32(reader, "SettingId");
                    setting.SettingKey = DbHelper.GetString(reader, "SettingKey");
                    setting.SettingValue = DbHelper.GetString(reader, "SettingValue");
                    setting.UpdatedAt = DbHelper.GetDateTime(reader, "UpdatedAt");
                    settings.Add(setting);
                }
            }
            return settings;
        }

        // Gets setting value.
        public static string GetSettingValue(string settingKey)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT SettingValue FROM SystemSettings WHERE SettingKey = @SettingKey",
                DbHelper.MakeParam("@SettingKey", settingKey));
            if (result == null || result == System.DBNull.Value)
            {
                return null;
            }
            return (string)result;
        }

        // Updates setting.
        public static void UpdateSetting(string settingKey, string settingValue)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE SystemSettings SET SettingValue = @SettingValue, UpdatedAt = GETUTCDATE() WHERE SettingKey = @SettingKey",
                DbHelper.MakeParam("@SettingValue", (object)settingValue),
                DbHelper.MakeParam("@SettingKey", settingKey));
        }
    }
}
