using ConsoleApp.Contexts;
using ConsoleApp.Models;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using MovieRentalContext context = new MovieRentalContext();


            // ======== Create ========
            var member = new Member
            {
                Name = "Saad",
                Address = "Cairo"
            };
           // context.Members.Add(member);

           
            var movie = new Movie
            {
                Title = "Matrix",
                Rating = "Good"
            };
            //context.Movies.Add(movie);

            
            var supplier = new Supplier
            {
                SupplierName = "Supplier06",
                SupplierAddress = "Alex"
            };
            //context.Suppliers.Add(supplier);


            var copy = new TapeDVD
            {
                MovieId = 1,
                SupplierId = 1,
                PurchasedPrice = 150,
                PurchaseDate = DateTime.Now
            };
            //context.TapeDVDs.Add(copy);

            var rent = new Rent
            {
                MemberId = 2,
                CopyId = 9,
                RentedDate = DateTime.Now,
                ReturnDate = DateTime.Now,
                Charge = 50
            };
            context.Rents.Add(rent);
            context.SaveChanges();
            

            // ====== Read =====
            //var Result = context.Members.ToList();
            // foreach(var item in Result)
            //{
            //    Console.WriteLine(item.Name);
            //}

            //var Result = context.Movies.FirstOrDefault(a => a.MovieId == 1);
            //Console.WriteLine(Result.Title);

            //var Result = context.Suppliers.Where(s => s.SupplierAddress == "Alex");
            //foreach(var item in Result)
            //{
            //    Console.WriteLine(item.SupplierName);
            //}

            // ===== Update ======
            //var Result = context.Members.FirstOrDefault(m => m.Name == "Saleh Ahmed");
            //if(Result != null)
            //{
            //    Result.Address = "Alex";
            //    context.SaveChanges();
            //}

            // var Result = context.Movies.Where(m => m.Rating == "Popular").ToList();

            //foreach(var item in Result)
            // {
            //     item.Rating = "good";
            // }
            // context.SaveChanges();

            //var Result = context.Suppliers.FirstOrDefault(s => s.SupplierAddress == "Giza");

            //if(Result != null)
            //{
            //    Result.SupplierAddress = "Tanta";
            //    context.SaveChanges();
            //}



        }
    }
}
