using System.Collections.Generic;
using App.BAI2.Constants;

namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Transaction Detail (Record Type 16)
    /// Optional record providing transaction detail information
    /// Uses Transaction Detail codes only (not Account Status or Activity Summary codes)
    /// </summary>
    public class Bai2TransactionDetail
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "16"
        /// </summary>
        public string RecordCode { get; } = "16";

        /// <summary>
        /// Field 2: Type Code - Transaction Detail data type
        /// Indicates the type of transaction being reported
        /// Uses Transaction Detail codes only
        /// </summary>
        public string TypeCode { get; set; } = string.Empty;

        /// <summary>
        /// Field 3: Amount - Transaction amount without decimal places
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Field 4: Funds Type (optional)
        /// </summary>
        public string FundsType { get; set; } = string.Empty;

        /// <summary>
        /// Field 5: Bank Reference Number (optional)
        /// Bank-assigned reference to help identify the transaction
        /// </summary>
        public string BankReferenceNumber { get; set; } = string.Empty;

        /// <summary>
        /// Field 6: Customer Reference Number (optional)
        /// Corporate reference for reconciliation purposes - this is the key field for corporates
        /// </summary>
        public string CustomerReferenceNumber { get; set; } = string.Empty;

        /// <summary>
        /// Field 7: Text - Transaction description (optional)
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Continuation records (Record Type 88) containing extended descriptions
        /// Can be followed by multiple 88 records
        /// </summary>
        public List<Bai2TransactionContinuation> Continuations { get; set; } = new List<Bai2TransactionContinuation>();

        /// <summary>
        /// Gets the complete text including all continuation records
        /// </summary>
        public string GetFullText()
        {
            var fullText = Text ?? string.Empty;

            foreach (var continuation in Continuations)
            {
                if (!string.IsNullOrEmpty(continuation.Text))
                {
                    fullText += " " + continuation.Text;
                }
            }

            return fullText.Trim();
        }

        /// <summary>
        /// Gets the amount with decimal places (divides by 100)
        /// </summary>
        public decimal? GetAmountWithDecimals()
        {
            return Amount.HasValue ? Amount.Value / 100m : null;
        }

        /// <summary>
        /// Gets the description of this transaction type code
        /// </summary>
        public string GetTypeCodeDescription()
        {
            return Bai2TypeCodes.GetTypeCodeDescription(TypeCode);
        }

        /// <summary>
        /// Gets the description of the funds type
        /// </summary>
        public string GetFundsTypeDescription()
        {
            return Bai2FundsType.GetDescription(FundsType);
        }

        /// <summary>
        /// Determines if this is a credit transaction
        /// </summary>
        public bool IsCredit()
        {
            return Bai2TypeCodes.IsCredit(TypeCode);
        }

        /// <summary>
        /// Determines if this is a debit transaction
        /// </summary>
        public bool IsDebit()
        {
            return Bai2TypeCodes.IsDebit(TypeCode);
        }

        /// <summary>
        /// Gets the number of days until funds are available
        /// </summary>
        public int? GetAvailabilityDays()
        {
            return Bai2FundsType.GetAvailabilityDays(FundsType);
        }
    }
}