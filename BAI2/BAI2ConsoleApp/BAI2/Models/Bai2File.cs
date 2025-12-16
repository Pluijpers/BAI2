using System.Collections.Generic;
using App.BAI2.Records;

namespace App.BAI2.Models
{
    /// <summary>
    /// Represents a complete BAI2 file with hierarchical structure
    /// </summary>
    public class Bai2File
    {
        /// <summary>
        /// File Header (Record 01)
        /// </summary>
        public Bai2FileHeader FileHeader { get; set; } = new Bai2FileHeader();

        /// <summary>
        /// Groups containing accounts and transactions
        /// </summary>
        public List<Bai2Group> Groups { get; set; } = new List<Bai2Group>();

        /// <summary>
        /// File Trailer (Record 99)
        /// </summary>
        public Bai2FileTrailer FileTrailer { get; set; } = new Bai2FileTrailer();
    }
}