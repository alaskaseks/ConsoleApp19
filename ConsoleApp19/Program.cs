using System.Linq;

namespace ConsoleApp19
{
    internal class Program
    {
        public class Firm
        {
            public string Name { get; set; }
            public DateTime Data{ get; set; }
            public string BusinessProfile { get; set; }
            public string DirectorName { get; set; }
            public int PeopleCount { get; set; }
            public string Address { get; set; }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}, Founded: {Data},Profile: {BusinessProfile}, Director: {DirectorName}, People: {PeopleCount}, Address: {Address}");
            }
        }
        public class Phone
        {
            public string Name { get; set; }
            public string Author { get; set; }
            public decimal Price { get; set; }
            public DateTime Data { get; set; }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}, Manufacturer: {Author}, Price: {Price}, Release Date: {Data}");
            }
        }
        static void Main(string[] args)
        {
            Firm[] firms = new Firm[]
{
                new Firm { Name="Foodies Ltd", Data=new DateTime(2020,1,15), BusinessProfile="Marketing", DirectorName="John White", PeopleCount=120, Address="London" },
                new Firm { Name="Tech IT Solutions", Data=new DateTime(2022,5,10), BusinessProfile="IT", DirectorName="Alice Black", PeopleCount=200, Address="New York" },
                new Firm { Name="Marketing Masters", Data=new DateTime(2021,3,5), BusinessProfile="Marketing", DirectorName="Mary Green", PeopleCount=90, Address="London" },
                new Firm { Name="White & Co", Data=new DateTime(2019,8,20), BusinessProfile="Finance", DirectorName="Bob Black", PeopleCount=150, Address="London" },
                new Firm { Name="Global Food Corp", Data=DateTime.Now.AddDays(-123), BusinessProfile="Food Industry", DirectorName="Emma White", PeopleCount=50, Address="Paris" },
                new Firm { Name="Creative IT Labs", Data=new DateTime(2020,11,1), BusinessProfile="IT", DirectorName="Charlie Brown", PeopleCount=350, Address="Berlin" }
};

            Console.WriteLine("1 All companies:");
            foreach (var f in firms) f.Print();

            Console.WriteLine("\n2 Companies with 'Food' in the name:");
            foreach (var f in firms.Where(f => f.Name.Contains("Food"))) f.Print();

            Console.WriteLine("\n3 Marketing firms:");
            foreach (var f in firms.Where(f => f.BusinessProfile == "Marketing")) f.Print();

            Console.WriteLine("\n4 Marketing or IT firms:");
            foreach (var f in firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT")) f.Print();

            Console.WriteLine("\n5 Companies with > 100 employees:");
            foreach (var f in firms.Where(f => f.PeopleCount > 100)) f.Print();

            Console.WriteLine("\n6 Companies with 100 to 300 employees:");
            foreach (var f in firms.Where(f => f.PeopleCount >= 100 && f.PeopleCount <= 300)) f.Print();

            Console.WriteLine("\n7 Companies in London:");
            foreach (var f in firms.Where(f => f.Address == "London")) f.Print();

            Console.WriteLine("\n8 Firmy, director with the nickname White:");
            foreach (var f in firms.Where(f => f.DirectorName.Contains("White"))) f.Print();

            Console.WriteLine("\n9 Firms founded more than 2 years ago:");
            foreach (var f in firms.Where(f => (DateTime.Now - f.Data).TotalDays > 365*2)) f.Print();

            Console.WriteLine("\n10 Companies founded 123 days ago:");
            foreach (var f in firms.Where(f => (DateTime.Now - f.Data).TotalDays == 123)) f.Print();

            Console.WriteLine("\n11 The company, director Black and the name of revenge White:");
            foreach (var f in firms.Where(f => f.DirectorName.Contains("Black") && f.Name.Contains("White"))) f.Print();



            Phone[] phones = new Phone[]
{
                new Phone { Name="iPhone 14", Author="Apple", Price=999, Data=new DateTime(2022,9,16) },
                new Phone { Name="Galaxy S23", Author="Samsung", Price=799, Data=new DateTime(2023,2,1) },
                new Phone { Name="Pixel 7", Author="Google", Price=599, Data=new DateTime(2022,10,13) },
                new Phone { Name="Nokia 3310", Author="Nokia", Price=120, Data=new DateTime(2000,9,1) },
                new Phone { Name="Xperia 5", Author="Sony", Price=650, Data=new DateTime(2021,4,10) },
                new Phone { Name="Moto G Power", Author="Motorola", Price=180, Data=new DateTime(2022,1,5) }
};

            Console.WriteLine($"\n1 Number of phones: {phones.Count()}");

            Console.WriteLine($"\n2 Phones with price > 100: {phones.Count(p => p.Price > 100)}");

            Console.WriteLine($"\n3 Phones priced between 400-700: {phones.Count(p => p.Price >= 400 && p.Price <= 700)}");

            string author = "Samsung";
            Console.WriteLine($"\n4 Phones from {author}: {phones.Count(p => p.Author == author)}");

            var minPricePhone = phones.OrderBy(p => p.Price).First();
            Console.WriteLine("\n5 Phone with minimum price:");
            minPricePhone.Print();

            var maxPricePhone = phones.OrderByDescending(p => p.Price).First();
            Console.WriteLine("\n6 Phone with the highest price:");
            maxPricePhone.Print();

            var oldestPhone = phones.OrderBy(p => p.Data).First();
            Console.WriteLine("\n7 The oldest phone:");
            oldestPhone.Print();

            var newestPhone = phones.OrderByDescending(p => p.Data).First();
            Console.WriteLine("\n8 The latest phone:");
            newestPhone.Print();

            Console.WriteLine($"\n9 Average phone price: {phones.Average(p => p.Price)}");
        }
    }
}
