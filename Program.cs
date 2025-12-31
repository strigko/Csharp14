namespace CS14._2
{
    class Phone
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public override string ToString()
        {
            return
                $"Name: {Name}\n" + $"Manufacturer: {Manufacturer}\n" + $"Price: {Price}\n" + $"ReleaseDate: {ReleaseDate:yyyy-mm-dd}\n";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone[] phones =
            {
                new Phone { Name="iPhone 14", Manufacturer="Apple", Price=899m, ReleaseDate=new DateTime(2022, 9, 16) },
                new Phone { Name="iPhone SE", Manufacturer="Apple", Price=429m, ReleaseDate=new DateTime(2022, 3, 18) },
                new Phone { Name="Galaxy A54", Manufacturer="Samsung", Price=449m, ReleaseDate=new DateTime(2023, 3, 24) },
                new Phone { Name="Galaxy S21", Manufacturer="Samsung", Price=799m, ReleaseDate=new DateTime(2021, 1, 29) },
                new Phone { Name="Redmi Note 12", Manufacturer="Xiaomi", Price=299m, ReleaseDate=new DateTime(2023, 4, 1) },
                new Phone { Name="Pixel 7", Manufacturer="Google", Price=599m, ReleaseDate=new DateTime(2022, 10, 13) }
            };

            string targetManuf = "Apple";

            var p1 = (from p in phones select p).Count();

            var p2 = (from p in phones
                      where p.Price > 100m
                      select p).Count();

            var p3 = (from p in phones
                      where p.Price >= 400m && p.Price <= 700m
                      select p).Count();

            var p4 = (from p in phones
                      where p.Manufacturer.ToLower() == targetManuf.ToLower()
                      select p).Count();

            var p5 = (from p in phones
                      orderby p.Price
                      select p).FirstOrDefault();

            var p6 = (from p in phones
                      orderby p.Price descending
                      select p).FirstOrDefault();

            var p7 = (from p in phones
                      orderby p.ReleaseDate
                      select p).FirstOrDefault();

            var p8 = (from p in phones
                      orderby p.ReleaseDate descending
                      select p).FirstOrDefault();

            var p9 = (from p in phones
                      select p.Price).Average();

            Console.WriteLine($"1) Count of phones: {p1}");
            Console.WriteLine($"2) Count of phones with price > 100: {p2}");
            Console.WriteLine($"3) Count of phones with price in range [400-700]: {p3}");
            Console.WriteLine($"4) Count of phones by manufacturer '{targetManuf}': {p4}");

            Console.WriteLine("5) Phone with min price:");
            Console.WriteLine(p5 == null ? "no results\n" : p5 + "\n");

            Console.WriteLine("6) Phone with max price:");
            Console.WriteLine(p6 == null ? "no results\n" : p6 + "\n");

            Console.WriteLine("7) Oldest phone:");
            Console.WriteLine(p7 == null ? "no results\n" : p7 + "\n");

            Console.WriteLine("8) Newest phone:");
            Console.WriteLine(p8 == null ? "no results\n" : p8 + "\n");

            Console.WriteLine($"9) Average price: {p9:F2}");
        }
    }
}
