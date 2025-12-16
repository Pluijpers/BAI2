using System.Collections.Generic;
using App.BAI2.Records;

namespace App.BAI2.Models
{
    /// <summary>
    /// Represents a BAI2 Account (Records 03-49)
    /// </summary>
    public class Bai2Account
    {
        /// <summary>
        /// Account Identifier (Record 03)
        /// </summary>
        public Bai2AccountIdentifier AccountIdentifier { get; set; } = new Bai2AccountIdentifier();

        /// <summary>
        /// Transaction details for this account
        /// </summary>
        public List<Bai2TransactionDetail> Transactions { get; set; } = new List<Bai2TransactionDetail>();

        /// <summary>
        /// Account Trailer (Record 49)
        /// </summary>
        public Bai2AccountTrailer AccountTrailer { get; set; } = new Bai2AccountTrailer();
    }
}