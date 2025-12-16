namespace App.BAI2.Constants
{
    /// <summary>
    /// BAI2 Transaction Type Codes and Account Summary Codes
    /// Based on BAI Cash Management Balance Reporting Specification Version 2
    /// </summary>
    public static class Bai2TypeCodes
    {
        #region Account Summary Type Codes (Used in Record 03)

        /// <summary>
        /// Opening Ledger Balance
        /// </summary>
        public const string OPENING_LEDGER = "010";

        /// <summary>
        /// Closing Ledger Balance
        /// </summary>
        public const string CLOSING_LEDGER = "015";

        /// <summary>
        /// Current Ledger Balance
        /// </summary>
        public const string CURRENT_LEDGER = "020";

        /// <summary>
        /// Opening Available Balance
        /// </summary>
        public const string OPENING_AVAILABLE = "040";

        /// <summary>
        /// Closing Available Balance
        /// </summary>
        public const string CLOSING_AVAILABLE = "045";

        /// <summary>
        /// Current Available Balance
        /// </summary>
        public const string CURRENT_AVAILABLE = "050";

        /// <summary>
        /// One Day Float
        /// </summary>
        public const string ONE_DAY_FLOAT = "072";

        /// <summary>
        /// Two or More Days Float
        /// </summary>
        public const string TWO_DAYS_FLOAT = "074";

        /// <summary>
        /// Adjustment to Balance
        /// </summary>
        public const string ADJUSTMENT = "075";

        /// <summary>
        /// Total Credits (deposits)
        /// </summary>
        public const string TOTAL_CREDITS = "100";

        /// <summary>
        /// Total Debits (withdrawals)
        /// </summary>
        public const string TOTAL_DEBITS = "400";

        /// <summary>
        /// Total Credit Amount MTD
        /// </summary>
        public const string TOTAL_CREDITS_MTD = "309";

        /// <summary>
        /// Total Debit Amount MTD
        /// </summary>
        public const string TOTAL_DEBITS_MTD = "405";

        #endregion

        #region Transaction Detail Type Codes (Used in Record 16)

        /// <summary>
        /// Credit - Generic/Wire/Deposit/ACH
        /// </summary>
        public const string CREDIT = "195";

        /// <summary>
        /// Credit - Return
        /// </summary>
        public const string CREDIT_RETURN = "266";

        /// <summary>
        /// Credit - Reversal
        /// </summary>
        public const string CREDIT_REVERSAL = "252";

        /// <summary>
        /// Debit - Generic/Wire/Withdrawal/ACH
        /// </summary>
        public const string DEBIT = "495";

        /// <summary>
        /// Debit - Return/Reversal
        /// </summary>
        public const string DEBIT_RETURN = "566";

        /// <summary>
        /// Miscellaneous Credit/Debit
        /// </summary>
        public const string MISC_CREDIT_DEBIT = "200";

        /// <summary>
        /// Interest Credit / ZBA Credit
        /// </summary>
        public const string INTEREST_CREDIT = "360";

        /// <summary>
        /// Interest Debit / ZBA Debit
        /// </summary>
        public const string INTEREST_DEBIT = "361";

        /// <summary>
        /// Loan Payment
        /// </summary>
        public const string LOAN_PAYMENT = "691";

        /// <summary>
        /// Return Item (Credit)
        /// </summary>
        public const string RETURN_ITEM = "206";

        /// <summary>
        /// ACH Credit
        /// </summary>
        public const string ACH_CREDIT = "205";

        /// <summary>
        /// ACH Debit
        /// </summary>
        public const string ACH_DEBIT = "685";

        /// <summary>
        /// Service Charge
        /// </summary>
        public const string SERVICE_CHARGE = "965";

        /// <summary>
        /// Adjustment Credit
        /// </summary>
        public const string ADJUSTMENT_CREDIT = "966";

        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets a description for a given type code
        /// </summary>
        public static string GetTypeCodeDescription(string typeCode)
        {
            return typeCode switch
            {
                OPENING_LEDGER => "Opening Ledger Balance",
                CLOSING_LEDGER => "Closing Ledger Balance",
                CURRENT_LEDGER => "Current Ledger Balance",
                OPENING_AVAILABLE => "Opening Available Balance",
                CLOSING_AVAILABLE => "Closing Available Balance",
                CURRENT_AVAILABLE => "Current Available Balance",
                ONE_DAY_FLOAT => "One Day Float",
                TWO_DAYS_FLOAT => "Two or More Days Float",
                ADJUSTMENT => "Adjustment to Balance",
                TOTAL_CREDITS => "Total Credits",
                TOTAL_DEBITS => "Total Debits",
                TOTAL_CREDITS_MTD => "Total Credits MTD",
                TOTAL_DEBITS_MTD => "Total Debits MTD",

                CREDIT => "Credit (Generic/Wire/Deposit/ACH)",
                CREDIT_RETURN => "Credit Return",
                CREDIT_REVERSAL => "Credit Reversal",
                DEBIT => "Debit (Generic/Wire/Withdrawal/ACH)",
                DEBIT_RETURN => "Debit Return/Reversal",
                MISC_CREDIT_DEBIT => "Miscellaneous Credit/Debit",
                INTEREST_CREDIT => "Interest Credit / ZBA Credit",
                INTEREST_DEBIT => "Interest Debit / ZBA Debit",
                LOAN_PAYMENT => "Loan Payment",
                RETURN_ITEM => "Return Item",
                ACH_CREDIT => "ACH Credit",
                ACH_DEBIT => "ACH Debit",
                SERVICE_CHARGE => "Service Charge",
                ADJUSTMENT_CREDIT => "Adjustment Credit",

                _ => $"Unknown Type Code ({typeCode})"
            };
        }

        /// <summary>
        /// Determines if a type code represents a credit (positive) transaction
        /// </summary>
        public static bool IsCredit(string typeCode)
        {
            return typeCode switch
            {
                "100" or "195" or "200" or "205" or "206" or "252" or "266" or "360" or "966" => true,
                _ => false
            };
        }

        /// <summary>
        /// Determines if a type code represents a debit (negative) transaction
        /// </summary>
        public static bool IsDebit(string typeCode)
        {
            return typeCode switch
            {
                "400" or "495" or "566" or "361" or "685" or "691" or "965" => true,
                _ => false
            };
        }

        /// <summary>
        /// Determines if a type code is an account summary code (vs transaction detail)
        /// </summary>
        public static bool IsSummaryCode(string typeCode)
        {
            return typeCode switch
            {
                "010" or "015" or "020" or "040" or "045" or "050" or
                "072" or "074" or "075" or "100" or "400" or "309" or "405" => true,
                _ => false
            };
        }

        /// <summary>
        /// Determines if a type code is a transaction detail code
        /// </summary>
        public static bool IsTransactionCode(string typeCode)
        {
            return !IsSummaryCode(typeCode);
        }

        #endregion
    }
}