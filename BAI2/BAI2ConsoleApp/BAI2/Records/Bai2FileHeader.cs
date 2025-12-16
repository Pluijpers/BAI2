using System;

namespace App.BAI2.Records
{
    /// <summary>
    /// Represents a BAI2 File Header (Record Type 01)
    /// Indicates the beginning of the file. Each file contains exactly one file header.
    /// </summary>
    public class Bai2FileHeader
    {
        /// <summary>
        /// Field 1: Record Code - Fixed value of "01"
        /// </summary>
        public string RecordCode { get; } = "01";

        /// <summary>
        /// Field 2: Sender ID - Alphanumeric value identifying the sender of the file
        /// </summary>
        public string SenderId { get; set; } = string.Empty;

        /// <summary>
        /// Field 3: Receiver ID - Alphanumeric value identifying the intended recipient
        /// </summary>
        public string ReceiverId { get; set; } = string.Empty;

        /// <summary>
        /// Field 4: File Creation Date - Format: YYMMDD
        /// </summary>
        public string FileCreationDate { get; set; } = string.Empty;

        /// <summary>
        /// Field 5: File Creation Time - Format: HHMM (24-hour military time)
        /// </summary>
        public string FileCreationTime { get; set; } = string.Empty;

        /// <summary>
        /// Field 6: File Identification Number - Unique value to distinguish files sent on the same date
        /// </summary>
        public string FileIdNumber { get; set; } = string.Empty;

        /// <summary>
        /// Field 7: Physical Record Length - Optional
        /// </summary>
        public int? PhysicalRecordLength { get; set; }

        /// <summary>
        /// Field 8: Block Size - Optional
        /// </summary>
        public int? BlockSize { get; set; }

        /// <summary>
        /// Field 9: Version Number - Should be "2" for BAI2 format
        /// </summary>
        public string VersionNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets the File Creation Date as a DateTime object
        /// </summary>
        public DateTime? GetFileCreationDateTime()
        {
            if (string.IsNullOrEmpty(FileCreationDate) || FileCreationDate.Length != 6)
                return null;

            if (int.TryParse(FileCreationDate.Substring(0, 2), out int year) &&
                int.TryParse(FileCreationDate.Substring(2, 2), out int month) &&
                int.TryParse(FileCreationDate.Substring(4, 2), out int day))
            {
                int fullYear = 2000 + year;

                if (!string.IsNullOrEmpty(FileCreationTime) && FileCreationTime.Length == 4 &&
                    int.TryParse(FileCreationTime.Substring(0, 2), out int hour) &&
                    int.TryParse(FileCreationTime.Substring(2, 2), out int minute))
                {
                    return new DateTime(fullYear, month, day, hour, minute, 0);
                }

                return new DateTime(fullYear, month, day);
            }

            return null;
        }
    }
}