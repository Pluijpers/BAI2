using System;
using System.IO;
using System.Text;

namespace App.BAI2.Parsers
{
    /// <summary>
    /// Helper utilities for BAI2 file operations
    /// </summary>
    public static class Bai2FileHelper
    {
        /// <summary>
        /// Reads a file from disk and returns its content as a byte array
        /// </summary>
        /// <param name="filePath">Path to the file</param>
        /// <returns>File content as byte array</returns>
        public static byte[] ReadFileToByteArray(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}", filePath);

            return File.ReadAllBytes(filePath);
        }

        /// <summary>
        /// Reads a file from disk with specific encoding and returns as byte array
        /// </summary>
        /// <param name="filePath">Path to the file</param>
        /// <param name="encoding">Encoding to use when reading the file</param>
        /// <returns>File content as byte array</returns>
        public static byte[] ReadFileToByteArray(string filePath, Encoding? encoding)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}", filePath);

            encoding ??= Encoding.UTF8;

            string content = File.ReadAllText(filePath, encoding);
            return encoding.GetBytes(content);
        }

        /// <summary>
        /// Validates if a byte array appears to be a valid BAI2 file
        /// </summary>
        /// <param name="fileContent">File content to validate</param>
        /// <param name="encoding">Optional encoding (defaults to UTF-8)</param>
        /// <returns>True if the content appears to be a valid BAI2 file</returns>
        public static bool IsValidBai2File(byte[] fileContent, Encoding? encoding = null)
        {
            if (fileContent == null || fileContent.Length == 0)
                return false;

            try
            {
                encoding ??= Encoding.UTF8;
                string content = encoding.GetString(fileContent);

                // Check if it starts with record code 01 (File Header)
                return content.TrimStart().StartsWith("01,");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the encoding of a BAI2 file by examining its byte order mark (BOM) or defaulting to UTF-8
        /// </summary>
        /// <param name="fileContent">File content to examine</param>
        /// <returns>Detected or default encoding</returns>
        public static Encoding DetectEncoding(byte[] fileContent)
        {
            if (fileContent == null || fileContent.Length < 2)
                return Encoding.UTF8;

            // Check for UTF-8 BOM
            if (fileContent.Length >= 3 &&
                fileContent[0] == 0xEF &&
                fileContent[1] == 0xBB &&
                fileContent[2] == 0xBF)
            {
                return Encoding.UTF8;
            }

            // Check for UTF-16 LE BOM
            if (fileContent[0] == 0xFF && fileContent[1] == 0xFE)
            {
                return Encoding.Unicode;
            }

            // Check for UTF-16 BE BOM
            if (fileContent[0] == 0xFE && fileContent[1] == 0xFF)
            {
                return Encoding.BigEndianUnicode;
            }

            // Default to UTF-8
            return Encoding.UTF8;
        }
    }
}