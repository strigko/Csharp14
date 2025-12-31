namespace CS14
{
    enum BizProfile
    {
        IT,
        Marketing,
        Logistics,
        Finance,
        Food,
        Other
    }
    class Firm
    {
        public string Name { get; set; }
        public DateTime Founded { get; set; }
        public BizProfile Profile { get; set; }
        public string DirectorFirstName { get; set; }
        public string DirectorLastName { get; set; }
        public int Employees { get; set; }
        public string City { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return
                $"Name: {Name}\n" + $"Founded: {Founded:yyyy-MM-dd}\n" + $"Profile: {Profile}\n" + $"Director: {DirectorFirstName} {DirectorLastName}\n" + $"Employees: {Employees}\n" + $"City: {City}\n" + $"Address: {Address}\n";
        }
    }
    internal class Program
    {
        static void Print(string title, Firm[] firms)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine(title);
            Console.WriteLine("---------------------------------");

            if (firms.Length == 0) {
                Console.WriteLine("no results\n");
                return;
            }

            foreach(var f in firms)
                Console.WriteLine(f);
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            Firm[] firms =
            {
                new Firm
                {
                    Name = "Green Food Empire",
                    Founded = DateTime.Today.AddDays(-123),
                    Profile = BizProfile.Food,
                    DirectorFirstName = "John",
                    DirectorLastName = "White",
                    Employees = 250,
                    City = "London",
                    Address = "221B Baker Street"
                },
                new Firm
                {
                    Name = "Sky Marketing Group",
                    Founded = DateTime.Today.AddYears(-3),
                    Profile = BizProfile.Marketing,
                    DirectorFirstName = "Alice",
                    DirectorLastName = "Black",
                    Employees = 140,
                    City = "Berlin",
                    Address = "Alexanderplatz 10"
                },
                new Firm
                {
                    Name = "Nova IT Solutions",
                    Founded = DateTime.Today.AddMonths(-10),
                    Profile = BizProfile.IT,
                    DirectorFirstName = "Mark",
                    DirectorLastName = "Stone",
                    Employees = 90,
                    City = "London",
                    Address = "Tech Street 5"
                },
                new Firm
                {
                    Name = "White & Black Logistics",
                    Founded = DateTime.Today.AddYears(-5),
                    Profile = BizProfile.Logistics,
                    DirectorFirstName = "Eva",
                    DirectorLastName = "Black",
                    Employees = 420,
                    City = "Washington",
                    Address = "Docklands"
                },
                new Firm
                {
                    Name = "Foodies Market Lab",
                    Founded = DateTime.Today.AddMonths(-6),
                    Profile = BizProfile.Marketing,
                    DirectorFirstName = "Olivia",
                    DirectorLastName = "White",
                    Employees = 310,
                    City = "Paris",
                    Address = "Champs-Élysées"
                }
            };

            var f1 = (from f in firms select f).ToArray();

            var f2 = (from f in firms
                      where f.Name.ToLower().Contains("food")
                      select f).ToArray();

            var f3 = (from f in firms
                      where f.Profile == BizProfile.Marketing
                      select f).ToArray();

            var f4 = (from f in firms
                      where f.Profile == BizProfile.Marketing
                         || f.Profile == BizProfile.IT
                      select f).ToArray();

            var f5 = (from f in firms
                      where f.Employees > 100
                      select f).ToArray();

            var f6 = (from f in firms
                      where f.Employees >= 100 && f.Employees <= 300
                      select f).ToArray();

            var f7 = (from f in firms
                      where f.City.ToLower() == "london"
                      select f).ToArray();

            var f8 = (from f in firms
                      where f.DirectorLastName.ToLower() == "white"
                      select f).ToArray();

            var f9 = (from f in firms
                      where f.Founded < DateTime.Today.AddYears(-2)
                      select f).ToArray();

            var f10 = (from f in firms
                       where (DateTime.Today - f.Founded).Days == 123
                       select f).ToArray();

            var f11 = (from f in firms
                       where f.DirectorLastName.ToLower() == "black"
                          && f.Name.ToLower().Contains("white")
                       select f).ToArray();

            Print("1) All firms", f1);
            Print("2) Name contains 'Food'", f2);
            Print("3) Marketing firms", f3);
            Print("4) Marketing or IT firms", f4);
            Print("5) Employees > 100", f5);
            Print("6) Employees [100-300]", f6);
            Print("7) Located in London", f7);
            Print("8) Director last name White", f8);
            Print("9) Founded more than 2 years ago", f9);
            Print("10) Founded 123 days ago", f10);
            Print("11) Director Black + Name contains White", f11);
        }
    }
}
