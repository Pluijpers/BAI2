namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Group Trailer (Record Type 98)
    /// Indicates group control totals and marks the end of a group
    /// </summary>
    public class Bai2GroupTrailer
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "98"
        /// </summary>
        public string RecordCode { get; } = "98";

        /// <summary>
        /// Field 2: Group Control Total
        /// Sum of all Account Control Totals (from all 49 records) in this group
        /// </summary>
        public decimal? GroupControlTotal { get; set; }

        /// <summary>
        /// Field 3: Number of Accounts
        /// The number of 03 (Account Identifier) records in this group
        /// </summary>
        public int? NumberOfAccounts { get; set; }

        /// <summary>
        /// Field 4: Number of Records
        /// Total number of records in this group, including:
        /// - The 02 record (Group Header)
        /// - All 03 records (Account Identifiers)
        /// - All 16 records (Transaction Details)
        /// - All 49 records (Account Trailers)
        /// - All 88 records (Continuations)
        /// - This 98 record
        /// </summary>
        public int? NumberOfRecords { get; set; }

        /// <summary>
        /// Gets the control total with decimal places (divides by 100)
        /// </summary>
        public decimal? GetControlTotalWithDecimals()
        {
            return GroupControlTotal.HasValue ? GroupControlTotal.Value / 100m : null;
        }
    }
}