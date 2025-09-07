using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class Rent
    {
        public int RentId { get; set; }
        public DateTime RentedDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Charge { get; set; }

        public int MemberId { get; set; }
        public int CopyId { get; set; }

        public Member Member { get; set; }
        public TapeDVD TapeDVD { get; set; }
    }
}
