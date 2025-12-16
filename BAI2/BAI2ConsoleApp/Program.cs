using System;
using System.IO;
using System.Linq;
using App.BAI2.Models;
using App.BAI2.Parsers;

namespace BAI2ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Use relative path from project directory
                string filePath = Path.Combine("Data", "FMHE649S_PREVIOUS_DAY_USD_20251113.TXT");

                // Or if the executable is in bin/Debug/net9.0, go up 3 levels
                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine("..", "..", "..", "data", "FMHE649S_PREVIOUS_DAY_USD_20251110.TXT");
                }

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"ERROR: File not found at: {Path.GetFullPath(filePath)}");
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Parsing file: {Path.GetFullPath(filePath)}\n");
                Console.WriteLine("=== Parsing Production BAI2 File ===\n");

                Bai2File bai2File = Bai2Parser.ParseFromFile(filePath);

                // File Header Summary
                Console.WriteLine("FILE HEADER:");
                Console.WriteLine($"  Sender: {bai2File.FileHeader.SenderId}");
                Console.WriteLine($"  Receiver: {bai2File.FileHeader.ReceiverId}");
                Console.WriteLine($"  Date: {bai2File.FileHeader.FileCreationDate}");
                Console.WriteLine($"  Time: {bai2File.FileHeader.FileCreationTime}");
                Console.WriteLine($"  File ID: {bai2File.FileHeader.FileIdNumber}");
                Console.WriteLine($"  Version: {bai2File.FileHeader.VersionNumber}");
                Console.WriteLine();

                // Group Summary
                Console.WriteLine($"GROUPS: {bai2File.Groups.Count}");
                foreach (var group in bai2File.Groups)
                {
                    Console.WriteLine($"  Originator: {group.GroupHeader.OriginatorId}");
                    Console.WriteLine($"  Ultimate Receiver: {group.GroupHeader.UltimateReceiverId}");
                    Console.WriteLine($"  As of Date: {group.GroupHeader.AsOfDate}");
                    Console.WriteLine($"  As of Time: {group.GroupHeader.AsOfTime}");
                    Console.WriteLine($"  Currency: {group.GroupHeader.CurrencyCode}");
                    Console.WriteLine($"  Group Status: {group.GroupHeader.GroupStatus} ({group.GroupHeader.GetGroupStatusDescription()})");
                    Console.WriteLine($"  Date Modifier: {group.GroupHeader.AsOfDateModifier} ({group.GroupHeader.GetAsOfDateModifierDescription()})");
                    Console.WriteLine($"  Accounts: {group.Accounts.Count}");
                    Console.WriteLine();

                    // Account Summary
                    int accountNum = 1;
                    foreach (var account in group.Accounts)
                    {
                        Console.WriteLine($"  Account #{accountNum}: {account.AccountIdentifier.CustomerAccountNumber}");
                        Console.WriteLine($"    Currency: {account.AccountIdentifier.CurrencyCode}");
                        Console.WriteLine($"    Summary Items: {account.AccountIdentifier.SummaryItems.Count}");
                        Console.WriteLine($"    Continuations: {account.AccountIdentifier.Continuations.Count}");
                        Console.WriteLine($"    Transactions: {account.Transactions.Count}");

                        // Show key balance summary items (010, 015, 045)
                        var opening = account.AccountIdentifier.SummaryItems.FirstOrDefault(x => x.TypeCode == "010");
                        var closing = account.AccountIdentifier.SummaryItems.FirstOrDefault(x => x.TypeCode == "015");
                        var available = account.AccountIdentifier.SummaryItems.FirstOrDefault(x => x.TypeCode == "045");

                        if (opening != null)
                            Console.WriteLine($"      Opening Ledger (010): {opening.GetAmountWithDecimals():C}");
                        if (closing != null)
                            Console.WriteLine($"      Closing Ledger (015): {closing.GetAmountWithDecimals():C}");
                        if (available != null)
                            Console.WriteLine($"      Closing Available (045): {available.GetAmountWithDecimals():C}");

                        // Show all summary items for accounts with balances
                        if (closing?.Amount > 0 || opening?.Amount > 0)
                        {
                            Console.WriteLine($"      All Summary Items:");
                            foreach (var item in account.AccountIdentifier.SummaryItems)
                            {
                                Console.WriteLine($"        [{item.TypeCode}] Amount: {item.GetAmountWithDecimals():C}, Count: {item.ItemCount}, Funds: {item.FundsType}");
                            }
                        }

                        // Show continuation records
                        if (account.AccountIdentifier.Continuations.Count > 0)
                        {
                            Console.WriteLine($"      Continuation Records:");
                            foreach (var cont in account.AccountIdentifier.Continuations)
                            {
                                Console.WriteLine($"        {cont.Text}");
                            }
                        }

                        // Show transactions if any
                        if (account.Transactions.Count > 0)
                        {
                            Console.WriteLine($"      Transaction Details:");
                            int txnNum = 1;
                            foreach (var txn in account.Transactions)
                            {
    Console.WriteLine($"        Transaction #{txnNum}:");
    Console.WriteLine($"          Type Code: {txn.TypeCode} ({txn.GetTypeCodeDescription()})");
    Console.WriteLine($"          Amount: {txn.GetAmountWithDecimals():C}");
    Console.WriteLine($"          Credit/Debit: {(txn.IsCredit() ? "Credit" : txn.IsDebit() ? "Debit" : "Unknown")}");
    Console.WriteLine($"          Funds Type: {txn.FundsType} ({txn.GetFundsTypeDescription()})");

    var availDays = txn.GetAvailabilityDays();
    if (availDays.HasValue)
    {
        Console.WriteLine($"          Availability: {availDays} day(s)");
    }




                               Console.WriteLine($"          Bank Ref: {txn.BankReferenceNumber}");
    Console.WriteLine($"          Customer Ref: {txn.CustomerReferenceNumber}");
    Console.WriteLine($"          Text: {txn.Text}");

                                if (txn.Continuations.Count > 0)
                                {
                                    Console.WriteLine($"          Continuations ({txn.Continuations.Count}):");
                                    foreach (var cont in txn.Continuations)
                                    {
                                        Console.WriteLine($"            {cont.Text}");
                                    }
                                    Console.WriteLine($"          Full Text: {txn.GetFullText()}");
                                }
                                txnNum++;
                            }
                        }

                        Console.WriteLine($"      Account Trailer:");
                        Console.WriteLine($"        Control Total: {account.AccountTrailer.GetControlTotalWithDecimals():C}");
                        Console.WriteLine($"        Number of Records: {account.AccountTrailer.NumberOfRecords}");
                        Console.WriteLine();
                        accountNum++;
                    }

                    // Group Trailer
                    Console.WriteLine($"  GROUP TRAILER:");
                    Console.WriteLine($"    Control Total: {group.GroupTrailer.GetControlTotalWithDecimals():C}");
                    Console.WriteLine($"    Number of Accounts: {group.GroupTrailer.NumberOfAccounts}");
                    Console.WriteLine($"    Number of Records: {group.GroupTrailer.NumberOfRecords}");
                }

                // File Trailer
                Console.WriteLine("\nFILE TRAILER:");
                Console.WriteLine($"  Control Total: {bai2File.FileTrailer.GetControlTotalWithDecimals():C}");
                Console.WriteLine($"  Number of Groups: {bai2File.FileTrailer.NumberOfGroups}");
                Console.WriteLine($"  Number of Records: {bai2File.FileTrailer.NumberOfRecords}");

                Console.WriteLine("\n=== SUCCESS! File parsed correctly ===");

                // Additional Statistics
                Console.WriteLine("\n=== STATISTICS ===");
                int totalAccounts = bai2File.Groups.Sum(g => g.Accounts.Count);
                int totalTransactions = bai2File.Groups.Sum(g => g.Accounts.Sum(a => a.Transactions.Count));
                int accountsWithBalances = bai2File.Groups.Sum(g => g.Accounts.Count(a =>
                    a.AccountIdentifier.SummaryItems.Any(s => s.TypeCode == "015" && s.Amount > 0)));

                Console.WriteLine($"Total Accounts: {totalAccounts}");
                Console.WriteLine($"Accounts with Balances: {accountsWithBalances}");
                Console.WriteLine($"Total Transactions: {totalTransactions}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n=== ERROR ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"\nStack Trace:\n{ex.StackTrace}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}