var countries = new List<Country>
{
    new Country { Id = 1, Name = "Tajikistan" },
    new Country { Id = 2, Name = "Uzbekistan" },
    new Country { Id = 3, Name = "Kazakhstan" },
    new Country { Id = 4, Name = "Kyrgyzstan" },
    new Country { Id = 5, Name = "Russia" },
    new Country { Id = 6, Name = "China" },
    new Country { Id = 7, Name = "India" },
    new Country { Id = 8, Name = "Iran" },
    new Country { Id = 9, Name = "Turkey" },
    new Country { Id = 10, Name = "USA" }
};


var cities = new List<City>
{
    new City { Id = 1, Name = "Dushanbe", Population = 9000000, CountryId = 1 },
    new City { Id = 2, Name = "Khujand", Population = 3000000, CountryId = 1 },
    new City { Id = 3, Name = "Tashkent", Population = 2500000, CountryId = 2 },
    new City { Id = 4, Name = "Samarkand", Population = 600000, CountryId = 2 },
    new City { Id = 5, Name = "Almaty", Population = 2000000, CountryId = 3 },
    new City { Id = 6, Name = "Bishkek", Population = 1100000, CountryId = 4 },
    new City { Id = 7, Name = "Moscow", Population = 12000000, CountryId = 5 },
    new City { Id = 8, Name = "Beijing", Population = 21500000, CountryId = 6 },
    new City { Id = 9, Name = "Delhi", Population = 19000000, CountryId = 7 },
    new City { Id = 10, Name = "Istanbul", Population = 15000000, CountryId = 9 }
};


var persons = new List<Person>
{
    new Person { Id = 1, Name = "Alice", Age = 20, CityId = 1 },
    new Person { Id = 2, Name = "Sara", Age = 25, CityId = 2 },
    new Person { Id = 3, Name = "John", Age = 30, CityId = 3 },
    new Person { Id = 4, Name = "Omar", Age = 18, CityId = 4 },
    new Person { Id = 5, Name = "Amina", Age = 22, CityId = 5 },
    new Person { Id = 6, Name = "David", Age = 35, CityId = 6 },
    new Person { Id = 7, Name = "Madina", Age = 27, CityId = 7 },
    new Person { Id = 8, Name = "Alex", Age = 40, CityId = 8 },
    new Person { Id = 9, Name = "Nina", Age = 19, CityId = 9 },
    new Person { Id = 10, Name = "Hasan", Age = 33, CityId = 10 }
};


//Task1
// var t1 = persons
//     .Join(cities,
//         p => p.CityId,
//         c => c.Id,
//         (p, c) => new
//         {
//             Person = p,
//             City = c
//         })
//     .Where(c => c.City.Population >= 300000)
//     .Select(p => p.Person.Name);
//
// foreach (var person in t1)
// {
//     Console.WriteLine(person);
// }


//Task2
// var avg = cities.Average(x => x.Population);

// var t2 = cities.Where(c => c.Population > avg)
//     .OrderByDescending(c => c.Population)
//     .Join(countries,
//     c => c.CountryId,
//     coun => coun.Id,
//     (c, coun) => new
//     {
//        City = c,
//        Country = coun 
//     })
//     .Select(c => c.Country.Name);
// foreach (var item in t2)
// {
//     Console.WriteLine(item);
// }


//Task3
// var maxcity = cities.Max(c => c.Population);
// var t3 = cities.Join(countries,
//     c => c.CountryId,
//     coun => coun.Id,
//     (c, coun) => new
//     {
//         City = c,
//         Country = coun
//     }).Where(c => c.City.Population == maxcity)
//     .Select(c => c.City.Name + "  " + c.Country.Name);
//
// foreach (var item in t3)
// {
//     Console.WriteLine(item);
// }


//Task4
// var t4 = persons.Join(cities,
//     c => c.CityId,
//     p => p.Id,
//     (p, c) => new { p,c})
//     .Join(countries,
//         pc => pc.c.CountryId,
//         co => co.Id,
//         (pc, co) => new
//         {
//             PersonName = pc.p.Name,
//             CityName = pc.c.Name,
//             CountryName = co.Name
//         });


// foreach (var item in t4)
// {
//     Console.WriteLine($"{item.PersonName} - {item.CityName} - {item.CountryName}");
// }


//Task5
// var t5 = persons.Join(cities,
//         p => p.CityId,
//         c => c.Id,
//         (p, c) => new
//         {
//             Person = p,
//             City = c
//         }).Where(c => c.Person.Name == "Alice")
//     .Select(c => c.Person.Name + "  " + c.City.Name);
// foreach (var city in t5)
// {
//     Console.WriteLine(city);
// }


//Task6
// var old = persons.Max(p => p.Age);
// var t6 = persons.Join(cities,
//     c => c.CityId,
//     p => p.Id,
//     (p, c) => new
//     {
//         Person = p,
//         City = c
//     }).Where(p => p.Person.Age == old)
//     .Select(p => p.City.Name + "  "  + p.Person.Name);
//
// foreach (var c in t6)
// {
//     Console.WriteLine(c);
// }



//Task7
// var t7 = persons
//     .Join(cities,
//         p => p.CityId,
//         c => c.Id,
//         (p, c) => new { p, c })
//     .Join(countries,
//         pc => pc.c.CountryId,
//         co => co.Id,
//         (pc, co) => new
//         {
//             PersonName = pc.p.Name,
//             CityName = pc.c.Name,
//             CountryName = co.Name
//         });
//
// foreach (var item in t7)
// {
//     Console.WriteLine($"{item.PersonName} + "  "  +  {item.CityName} +  "  "  +  {item.CountryName}");
// }



//Task9
// var yong = persons.Min(p => p.Age);
// var t6 = persons.Join(cities,
//     c => c.CityId,
//     p => p.Id,
//     (p, c) => new
//     {
//         Person = p,
//         City = c
//     }).Where(p => p.Person.Age == yong)
//     .Select(p => p.City.Name + "  "  + p.Person.Name);
//
// foreach (var c in t6)
// {
//     Console.WriteLine(c);
// }



//Task10
// int minAge = 20;
// int maxAge = 30;
//
// var t10 = persons
//     .Where(p => p.Age >= minAge && p.Age <= maxAge)
//     .Join(cities,
//         p => p.CityId,
//         c => c.Id,
//         (p, c) => c)
//     .GroupBy(c => c.Name)
//     .Select(g => new
//     {
//         City = g.Key,
//         Count = g.Count()
//     })
//     .OrderByDescending(x => x.Count)
//     .FirstOrDefault();
//
//     Console.WriteLine($"{t10.City} - {t10.Count}");


//Task11
// var t12 = cities.
//     Join(countries,
//         c => c.CountryId,
//         coun => coun.Id,
//         (c, coun) => new
//         {
//             City = c,
//             Country = coun
//         }).Where(c => c.City.Population <= 1000000)
//     .Select(c => c.City.Name + "  " + c.Country.Name);
// foreach (var city in t12)
// {
//     Console.WriteLine(city);
// }



//Task13
// var avgper =  persons.Average(p => p.Age);
// var t13 = persons.Where(p => p.Age > avgper)
//     .Select(p => p.Name);
// foreach (var person in t13)
// {
//     Console.WriteLine(person);
// }




public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public int CityId { get; set; }
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Population { get; set; }
    public int CountryId { get; set; }
}

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}