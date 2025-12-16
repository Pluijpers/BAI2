namespace App.BAI2.Constants
{
    /// <summary>
    /// BAI2 Funds Type Codes indicating availability of funds
    /// </summary>
    public static class Bai2FundsType
    {
        /// <summary>
        /// 0 - Immediate availability
        /// </summary>
        public const string IMMEDIATE = "0";

        /// <summary>
        /// 1 - One-day availability
        /// </summary>
        public const string ONE_DAY = "1";

        /// <summary>
        /// 2 - Two-day availability
        /// </summary>
        public const string TWO_DAY = "2";

        /// <summary>
        /// S - Same day availability
        /// </summary>
        public const string SAME_DAY = "S";

        /// <summary>
        /// V - Value dated
        /// </summary>
        public const string VALUE_DATED = "V";

        /// <summary>
        /// Z - More than two days availability
        /// </summary>
        public const string MORE_THAN_TWO_DAYS = "Z";

        /// <summary>
        /// Gets a description for a given funds type code
        /// </summary>
        public static string GetDescription(string fundsType)
        {
            return fundsType switch
            {
                IMMEDIATE => "Immediate Availability",
                ONE_DAY => "One-Day Availability",
                TWO_DAY => "Two-Day Availability",
                SAME_DAY => "Same Day Availability",
                VALUE_DATED => "Value Dated",
                MORE_THAN_TWO_DAYS => "More Than Two Days Availability",
                "" => "Not Specified",
                _ => $"Unknown Funds Type ({fundsType})"
            };
        }

        /// <summary>
        /// Gets the number of days until funds are available (0 for immediate)
        /// Returns null for unknown types
        /// </summary>
        public static int? GetAvailabilityDays(string fundsType)
        {
            return fundsType switch
            {
                IMMEDIATE or SAME_DAY => 0,
                ONE_DAY => 1,
                TWO_DAY => 2,
                MORE_THAN_TWO_DAYS => 3,
                VALUE_DATED => null, // Depends on value date
                _ => null
            };
        }
    }
}