using System;

namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Group Header (Record Type 02)
    /// A group header highlights accounts from the same originator with the same as-of date
    /// </summary>
    public class Bai2GroupHeader
    {
        // Group Status Constants
        public const string STATUS_UPDATE = "1";
        public const string STATUS_DELETION = "2";
        public const string STATUS_CORRECTION = "3";
        public const string STATUS_TEST = "4";

        // As of Date Modifier Constants
        public const string MODIFIER_INTERIM_PREVIOUS_DAY = "1";
        public const string MODIFIER_FINAL_PREVIOUS_DAY = "2";
        public const string MODIFIER_INTERIM_SAME_DAY = "3";
        public const string MODIFIER_FINAL_SAME_DAY = "4";

        /// <summary>
        /// Field 1: Record Code - Fixed value of "02"
        /// </summary>
        public string RecordCode { get; } = "02";

        /// <summary>
        /// Field 2: Ultimate Receiver Notification - Optional
        /// Normally banks put the same value as Receiver ID from File Header (Record 01)
        /// </summary>
        public string UltimateReceiverId { get; set; } = string.Empty;

        /// <summary>
        /// Field 3: Originator Identification - Bank code or SWIFT BIC
        /// Identifies the bank where the account being reported (in record 03) is held
        /// </summary>
        public string OriginatorId { get; set; } = string.Empty;

        /// <summary>
        /// Field 4: Group Status
        /// 1 = Update (most common for previous day and same day reporting)
        /// 2 = Deletion
        /// 3 = Correction
        /// 4 = Test Only
        /// </summary>
        public string GroupStatus { get; set; } = string.Empty;

        /// <summary>
        /// Field 5: As of Date - Format: YYMMDD
        /// As of date for all accounts within the group
        /// </summary>
        public string AsOfDate { get; set; } = string.Empty;

        /// <summary>
        /// Field 6: As of Time - Format: HHMM (military time, 0000-2359)
        /// </summary>
        public string AsOfTime { get; set; } = string.Empty;

        /// <summary>
        /// Field 7: Currency Code - ISO Currency Code (e.g., AUD, USD)
        /// </summary>
        public string CurrencyCode { get; set; } = string.Empty;

        /// <summary>
        /// Field 8: As of Date Modifier
        /// 1 = Interim previous day data
        /// 2 = Final previous day (most common for prior day reporting)
        /// 3 = Interim same day (most common for intra-day reporting)
        /// 4 = Final same day
        /// </summary>
        public string AsOfDateModifier { get; set; } = string.Empty;

        /// <summary>
        /// Gets the As of Date as a DateTime object
        /// </summary>
        public DateTime? GetAsOfDateTime()
        {
            if (string.IsNullOrEmpty(AsOfDate) || AsOfDate.Length != 6)
                return null;

            if (int.TryParse(AsOfDate.Substring(0, 2), out int year) &&
                int.TryParse(AsOfDate.Substring(2, 2), out int month) &&
                int.TryParse(AsOfDate.Substring(4, 2), out int day))
            {
                int fullYear = 2000 + year;

                if (!string.IsNullOrEmpty(AsOfTime) && AsOfTime.Length == 4 &&
                    int.TryParse(AsOfTime.Substring(0, 2), out int hour) &&
                    int.TryParse(AsOfTime.Substring(2, 2), out int minute))
                {
                    return new DateTime(fullYear, month, day, hour, minute, 0);
                }

                return new DateTime(fullYear, month, day);
            }

            return null;
        }

        /// <summary>
        /// Gets a human-readable description of the Group Status
        /// </summary>
        public string GetGroupStatusDescription()
        {
            return GroupStatus switch
            {
                STATUS_UPDATE => "Update",
                STATUS_DELETION => "Deletion",
                STATUS_CORRECTION => "Correction",
                STATUS_TEST => "Test Only",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Gets a human-readable description of the As of Date Modifier
        /// </summary>
        public string GetAsOfDateModifierDescription()
        {
            return AsOfDateModifier switch
            {
                MODIFIER_INTERIM_PREVIOUS_DAY => "Interim Previous Day",
                MODIFIER_FINAL_PREVIOUS_DAY => "Final Previous Day",
                MODIFIER_INTERIM_SAME_DAY => "Interim Same Day",
                MODIFIER_FINAL_SAME_DAY => "Final Same Day",
                _ => "Unknown"
            };
        }
    }
}