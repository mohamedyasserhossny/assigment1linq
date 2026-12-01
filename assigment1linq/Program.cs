using LINQ.DataSources;
using LINQ.Models;

namespace assigment1linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productresult = Source.ProductList.Where(p => p.Category == "Seafood");
            foreach(var item in productresult)
            {
                Console.WriteLine(item);
            }




            var productname = Source.ProductList.Select(p => p.ProductName);
            foreach(var item in productname)
            {
                Console.WriteLine(item);
            }




            var sortproduct = Source.ProductList.Select(p => new { p.ProductName, p.UnitPrice }).OrderBy(p => p.UnitPrice);
            foreach(var item in sortproduct)
            {
                Console.WriteLine(item);
            }





            var productbyunitprice = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <=30);
            foreach (var item in productbyunitprice)
            {
                Console.WriteLine(item);
            }


            var productinstock = Source.ProductList.Where(p => p.UnitsInStock>0&&p.Category== "Condiments");
            foreach (var item in productinstock)
            {
                Console.WriteLine(item);
            }


            var productdetails = new
            {
                name = Source.ProductList.Select(p => p.ProductName),
                price = Source.ProductList.Select(p => p.UnitPrice),

                stockstatus=Source.ProductList.Select(p=>p.UnitsInStock>0?"avaialbale":"outofstock")
        
            };
            Console.WriteLine(productdetails.name);
            Console.WriteLine(productdetails.price);
            Console.WriteLine(productdetails.stockstatus);




            var productpostion = Source.ProductList.Select((p, i) => $"{i + 1},{p.ProductName}");
            foreach(var item in productpostion)
            {
                Console.WriteLine(item);
            }


            var productbycatogry = Source.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach(var item in productbycatogry)
            {
                Console.WriteLine(item);
            }



            var getproductbycatogry = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitPrice).Select(p => new { p.ProductName, p.UnitsInStock });
            foreach (var item in getproductbycatogry)
            {
                Console.WriteLine(item);
            }



            var querysentax = from order in Source.CustomerList
                              
                              select order;




        }
    }
}
