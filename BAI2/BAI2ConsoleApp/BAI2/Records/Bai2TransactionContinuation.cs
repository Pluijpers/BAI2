namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Transaction Detail Continuation (Record Type 88)
    /// Can follow record types 03 (Account Identifier), 16 (Transaction Detail), or 88 (Continuation)
    /// Used when data exceeds physical record size or for any other continuation purpose
    /// </summary>
    public class Bai2TransactionContinuation
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "88"
        /// </summary>
        public string RecordCode { get; } = "88";

        /// <summary>
        /// Field 2: Continuation Text - Extended description or additional information
        /// </summary>
        public string Text { get; set; } = string.Empty;
    }
}