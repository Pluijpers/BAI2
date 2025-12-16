using System.Collections.Generic;
using App.BAI2.Constants;

namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 Account Identifier and Summary Status (Record Type 03)
    /// Indicates account number, activity summary, and account status information
    /// </summary>
    public class Bai2AccountIdentifier
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "03"
        /// </summary>
        public string RecordCode { get; } = "03";

        /// <summary>
        /// Field 2: Customer Account Number - At the originator financial institution
        /// </summary>
        public string CustomerAccountNumber { get; set; } = string.Empty;

        /// <summary>
        /// Field 3: Currency Code - ISO currency code (optional)
        /// </summary>
        public string CurrencyCode { get; set; } = string.Empty;

        /// <summary>
        /// Fields 4-7: Account Summary Items (repeating group)
        /// Type Code, Amount, Item Count, Funds Type
        /// Indicates the type of balance (Summary/Transaction) being reported
        /// Uses Account Status & Activity Summary codes
        /// </summary>
        public List<AccountSummaryItem> SummaryItems { get; set; } = new List<AccountSummaryItem>();

        /// <summary>
        /// Continuation records (Record Type 88) that follow this account identifier
        /// </summary>
        public List<Bai2TransactionContinuation> Continuations { get; set; } = new List<Bai2TransactionContinuation>();
    }

    /// <summary>
    /// Represents a repeating group of account summary information (Fields 4-7)
    /// </summary>
    public class AccountSummaryItem
    {
        /// <summary>
        /// Field 4: Type Code - Account summary or status activity (optional)
        /// Indicates the type of balance (Summary/Transaction) being reported
        /// </summary>
        public string TypeCode { get; set; } = string.Empty;

        /// <summary>
        /// Field 5: Amount - Value without decimal places (optional)
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Field 6: Item Count - Total count of transactions (optional)
        /// </summary>
        public int? ItemCount { get; set; }

        /// <summary>
        /// Field 7: Funds Type (optional)
        /// </summary>
        public string FundsType { get; set; } = string.Empty;

        /// <summary>
        /// Gets the amount with decimal places (divides by 100)
        /// </summary>
        public decimal? GetAmountWithDecimals()
        {
            return Amount.HasValue ? Amount.Value / 100m : null;
        }

        /// <summary>
        /// Gets the description of this type code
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
        /// Determines if this is a summary code (vs transaction detail code)
        /// </summary>
        public bool IsSummaryCode()
        {
            return Bai2TypeCodes.IsSummaryCode(TypeCode);
        }
    }
}