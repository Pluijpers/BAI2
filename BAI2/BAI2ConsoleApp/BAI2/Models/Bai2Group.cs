using System.Collections.Generic;
using App.BAI2.Records;

namespace App.BAI2.Models
{
    /// <summary>
    /// Represents a BAI2 Group (Records 02-98)
    /// </summary>
    public class Bai2Group
    {
        /// <summary>
        /// Group Header (Record 02)
        /// </summary>
        public Bai2GroupHeader GroupHeader { get; set; } = new Bai2GroupHeader();

        /// <summary>
        /// Accounts within this group
        /// </summary>
        public List<Bai2Account> Accounts { get; set; } = new List<Bai2Account>();

        /// <summary>
        /// Group Trailer (Record 98)
        /// </summary>
        public Bai2GroupTrailer GroupTrailer { get; set; } = new Bai2GroupTrailer();
    }
}