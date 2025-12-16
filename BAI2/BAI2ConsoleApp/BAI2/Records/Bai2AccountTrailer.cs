namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Account Trailer (Record Type 49)
    /// Indicates account control totals and marks the end of an account
    /// </summary>
    public class Bai2AccountTrailer
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "49"
        /// </summary>
        public string RecordCode { get; } = "49";

        /// <summary>
        /// Field 2: Account Control Total
        /// Sum of all Amount fields in the preceding 03 (Account Identifier)
        /// and all 16 (Transaction Detail) records for this account
        /// </summary>
        public decimal? AccountControlTotal { get; set; }

        /// <summary>
        /// Field 3: Number of Records
        /// Total number of records for this account, including:
        /// - The 03 record
        /// - All 16 records
        /// - All 88 records
        /// - This 49 record
        /// </summary>
        public int? NumberOfRecords { get; set; }

        /// <summary>
        /// Gets the control total with decimal places (divides by 100)
        /// </summary>
        public decimal? GetControlTotalWithDecimals()
        {
            return AccountControlTotal.HasValue ? AccountControlTotal.Value / 100m : null;
        }
    }
}