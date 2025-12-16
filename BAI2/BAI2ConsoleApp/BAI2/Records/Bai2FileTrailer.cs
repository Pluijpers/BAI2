namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 File Trailer (Record Type 99)
    /// End of file indicator. Each file contains exactly one file trailer.
    /// </summary>
    public class Bai2FileTrailer
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "99"
        /// </summary>
        public string RecordCode { get; } = "99";

        /// <summary>
        /// Field 2: File Control Total
        /// Sum of all Group Control Totals (from all 98 records) in the file
        /// </summary>
        public decimal? FileControlTotal { get; set; }

        /// <summary>
        /// Field 3: Number of Groups
        /// The number of 02 (Group Header) records in this file
        /// </summary>
        public int? NumberOfGroups { get; set; }

        /// <summary>
        /// Field 4: Number of Records
        /// Total number of records in this file, including:
        /// - The 01 record (File Header)
        /// - All 02 records (Group Headers)
        /// - All 03 records (Account Identifiers)
        /// - All 16 records (Transaction Details)
        /// - All 49 records (Account Trailers)
        /// - All 88 records (Continuations)
        /// - All 98 records (Group Trailers)
        /// - This 99 record
        /// </summary>
        public int? NumberOfRecords { get; set; }

        /// <summary>
        /// Gets the control total with decimal places (divides by 100)
        /// </summary>
        public decimal? GetControlTotalWithDecimals()
        {
            return FileControlTotal.HasValue ? FileControlTotal.Value / 100m : null;
        }
    }
}