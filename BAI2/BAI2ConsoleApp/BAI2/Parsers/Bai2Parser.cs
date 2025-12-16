using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using App.BAI2.Models;
using App.BAI2.Records;

namespace App.BAI2.Parsers
{
    /// <summary>
    /// Parser for BAI2 file format
    /// </summary>
    public class Bai2Parser
    {
        /// <summary>
        /// Parses a BAI2 file from a byte array
        /// </summary>
        /// <param name="fileContent">The BAI2 file content as byte array</param>
        /// <param name="encoding">Optional encoding (defaults to UTF-8)</param>
        /// <returns>Parsed BAI2 file structure</returns>
        public static Bai2File Parse(byte[] fileContent, Encoding? encoding = null)
        {
            if (fileContent == null || fileContent.Length == 0)
                throw new ArgumentException("File content cannot be null or empty", nameof(fileContent));

            encoding ??= Encoding.UTF8;
            string content = encoding.GetString(fileContent);

            return ParseContent(content);
        }

        /// <summary>
        /// Reads a file from disk and parses it as a BAI2 file
        /// </summary>
        /// <param name="filePath">Path to the BAI2 file</param>
        /// <param name="encoding">Optional encoding (defaults to UTF-8)</param>
        /// <returns>Parsed BAI2 file structure</returns>
        public static Bai2File ParseFromFile(string filePath, Encoding? encoding = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}", filePath);

            byte[] fileContent = File.ReadAllBytes(filePath);
            return Parse(fileContent, encoding);
        }

        /// <summary>
        /// Parses the BAI2 content string and builds the object structure
        /// </summary>
        private static Bai2File ParseContent(string content)
        {
            // Split content into records (BAI2 uses / as record delimiter)
            var records = content.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(r => r.Trim())
                                .Where(r => !string.IsNullOrWhiteSpace(r))
                                .ToList();

            if (records.Count == 0)
                throw new InvalidDataException("No records found in BAI2 file");

            var bai2File = new Bai2File();
            Bai2Group? currentGroup = null;
            Bai2Account? currentAccount = null;
            Bai2TransactionDetail? currentTransaction = null;
            Bai2AccountIdentifier? currentAccountIdentifier = null;

            foreach (var record in records)
            {
                var fields = ParseRecord(record);
                if (fields.Length == 0) continue;

                string recordCode = fields[0];

                switch (recordCode)
                {
                    case "01": // File Header
                        bai2File.FileHeader = ParseFileHeader(fields);
                        break;

                    case "02": // Group Header
                        currentGroup = new Bai2Group
                        {
                            GroupHeader = ParseGroupHeader(fields)
                        };
                        bai2File.Groups.Add(currentGroup);
                        currentAccount = null;
                        currentTransaction = null;
                        currentAccountIdentifier = null;
                        break;

                    case "03": // Account Identifier
                        if (currentGroup == null)
                            throw new InvalidDataException("Account record found without group header");

                        currentAccountIdentifier = ParseAccountIdentifier(fields);
                        currentAccount = new Bai2Account
                        {
                            AccountIdentifier = currentAccountIdentifier
                        };
                        currentGroup.Accounts.Add(currentAccount);
                        currentTransaction = null;
                        break;

                    case "16": // Transaction Detail
                        if (currentAccount == null)
                            throw new InvalidDataException("Transaction record found without account");

                        currentTransaction = ParseTransactionDetail(fields);
                        currentAccount.Transactions.Add(currentTransaction);
                        currentAccountIdentifier = null; // No longer attaching continuations to account identifier
                        break;

                    case "88": // Transaction Detail Continuation
                        // Can follow 03, 16, or 88
                        var continuation = ParseTransactionContinuation(fields);

                        if (currentTransaction != null)
                        {
                            // Following a 16 or another 88 after a 16
                            currentTransaction.Continuations.Add(continuation);
                        }
                        else if (currentAccountIdentifier != null)
                        {
                            // Following a 03
                            currentAccountIdentifier.Continuations.Add(continuation);
                        }
                        else
                        {
                            throw new InvalidDataException("Continuation record (88) found without preceding 03 or 16 record");
                        }
                        break;

                    case "49": // Account Trailer
                        if (currentAccount == null)
                            throw new InvalidDataException("Account trailer found without account");

                        currentAccount.AccountTrailer = ParseAccountTrailer(fields);
                        currentTransaction = null;
                        currentAccountIdentifier = null;
                        break;

                    case "98": // Group Trailer
                        if (currentGroup == null)
                            throw new InvalidDataException("Group trailer found without group");

                        currentGroup.GroupTrailer = ParseGroupTrailer(fields);
                        currentGroup = null;
                        currentAccount = null;
                        currentTransaction = null;
                        currentAccountIdentifier = null;
                        break;

                    case "99": // File Trailer
                        bai2File.FileTrailer = ParseFileTrailer(fields);
                        break;

                    default:
                        // Unknown record type - could log or ignore
                        break;
                }
            }

            return bai2File;
        }

        /// <summary>
        /// Splits a record into fields using comma delimiter
        /// </summary>
        private static string[] ParseRecord(string record)
        {
            return record.Split(new[] { ',' }, StringSplitOptions.None)
                        .Select(f => f.Trim())
                        .ToArray();
        }

        private static Bai2FileHeader ParseFileHeader(string[] fields)
        {
            return new Bai2FileHeader
            {
                SenderId = GetField(fields, 1),
                ReceiverId = GetField(fields, 2),
                FileCreationDate = GetField(fields, 3),
                FileCreationTime = GetField(fields, 4),
                FileIdNumber = GetField(fields, 5),
                PhysicalRecordLength = GetIntField(fields, 6),
                BlockSize = GetIntField(fields, 7),
                VersionNumber = GetField(fields, 8)
            };
        }

        private static Bai2GroupHeader ParseGroupHeader(string[] fields)
        {
            return new Bai2GroupHeader
            {
                UltimateReceiverId = GetField(fields, 1),
                OriginatorId = GetField(fields, 2),
                GroupStatus = GetField(fields, 3),
                AsOfDate = GetField(fields, 4),
                AsOfTime = GetField(fields, 5),
                CurrencyCode = GetField(fields, 6),
                AsOfDateModifier = GetField(fields, 7)
            };
        }

        private static Bai2AccountIdentifier ParseAccountIdentifier(string[] fields)
        {
            var accountIdentifier = new Bai2AccountIdentifier
            {
                CustomerAccountNumber = GetField(fields, 1),
                CurrencyCode = GetField(fields, 2)
            };

            // Parse repeating groups (fields 3-6, then 7-10, etc.)
            // Each group is: TypeCode, Amount, ItemCount, FundsType
            for (int i = 3; i < fields.Length; i += 4)
            {
                if (i + 3 < fields.Length)
                {
                    var summaryItem = new AccountSummaryItem
                    {
                        TypeCode = GetField(fields, i),
                        Amount = GetDecimalField(fields, i + 1),
                        ItemCount = GetIntField(fields, i + 2),
                        FundsType = GetField(fields, i + 3)
                    };

                    // Only add if TypeCode is present
                    if (!string.IsNullOrEmpty(summaryItem.TypeCode))
                    {
                        accountIdentifier.SummaryItems.Add(summaryItem);
                    }
                }
            }

            return accountIdentifier;
        }

        private static Bai2TransactionDetail ParseTransactionDetail(string[] fields)
        {
            return new Bai2TransactionDetail
            {
                TypeCode = GetField(fields, 1),
                Amount = GetDecimalField(fields, 2),
                FundsType = GetField(fields, 3),
                BankReferenceNumber = GetField(fields, 4),
                CustomerReferenceNumber = GetField(fields, 5),
                Text = GetField(fields, 6)
            };
        }

        private static Bai2TransactionContinuation ParseTransactionContinuation(string[] fields)
        {
            return new Bai2TransactionContinuation
            {
                Text = GetField(fields, 1)
            };
        }

        private static Bai2AccountTrailer ParseAccountTrailer(string[] fields)
        {
            return new Bai2AccountTrailer
            {
                AccountControlTotal = GetDecimalField(fields, 1),
                NumberOfRecords = GetIntField(fields, 2)
            };
        }

        private static Bai2GroupTrailer ParseGroupTrailer(string[] fields)
        {
            return new Bai2GroupTrailer
            {
                GroupControlTotal = GetDecimalField(fields, 1),
                NumberOfAccounts = GetIntField(fields, 2),
                NumberOfRecords = GetIntField(fields, 3)
            };
        }

        private static Bai2FileTrailer ParseFileTrailer(string[] fields)
        {
            return new Bai2FileTrailer
            {
                FileControlTotal = GetDecimalField(fields, 1),
                NumberOfGroups = GetIntField(fields, 2),
                NumberOfRecords = GetIntField(fields, 3)
            };
        }

        /// <summary>
        /// Safely gets a field from the array, returns empty string if index out of range
        /// </summary>
        private static string GetField(string[] fields, int index)
        {
            return index < fields.Length ? fields[index] : string.Empty;
        }

        /// <summary>
        /// Safely parses an integer field, returns null if empty or invalid
        /// </summary>
        private static int? GetIntField(string[] fields, int index)
        {
            string value = GetField(fields, index);
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return int.TryParse(value, out int result) ? result : null;
        }

        /// <summary>
        /// Safely parses a decimal field, returns null if empty or invalid
        /// </summary>
        private static decimal? GetDecimalField(string[] fields, int index)
        {
            string value = GetField(fields, index);
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return decimal.TryParse(value, out decimal result) ? result : null;
        }
    }
}