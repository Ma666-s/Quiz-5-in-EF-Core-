using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class TapeDVD
    {
        public int CopyId { get; set; }
        public decimal PurchasedPrice { get; set; }
        public DateTime PurchaseDate { get; set; }

        public int MovieId { get; set; }
        public int SupplierId { get; set; }

        public Movie Movie { get; set; }
        public Supplier Supplier { get; set; }
        public ICollection<Rent> Rents { get; set; }
    }
}
