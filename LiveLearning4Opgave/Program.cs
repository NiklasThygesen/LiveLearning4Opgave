using System;
using System.Collections.Generic;
using System.Linq;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public int Vægt { get; set; }
}

class Program
{
    static void Main()
    {
        List<Person> people = new List<Person>
        {
            new Person { Name = "Alice", Age = 1, Vægt = 11 },
            new Person { Name = "Bob", Age = 15, Vægt = 70 },
            new Person { Name = "Charlie", Age = 35, Vægt = 80 },
            new Person { Name = "David", Age = 35, Vægt = 75 },
            new Person { Name = "Eve", Age = 22, Vægt = 60 },
            new Person { Name = "Frank", Age = 40, Vægt = 85 },

        };
       
        var under2 = people.Where(p => p.Age < 2).ToList();

        var ligeAlder = people.Where(p => p.Age % 2 == 0).ToList();

        var LigeVægt = people.Where(p => p.Vægt % 2 == 0 && p.Vægt > 60).ToList();

        var VægtDeligtMed3 = people.Where(p => p.Vægt % 3 == 0).ToList();

        var Kriterier = people.Select(p => new
        {
            p.Name,
            p.Age,
            p.Vægt,
            Kriterier = p.Age
            switch
            {
                < 13 => "Under 13",
                >= 13 and < 20 => "Teenager",
                >= 20 and < 60 => "Adult",
                _ => "Senior"
            }
        }).ToList();

        foreach (var item in Kriterier)
        {
            Console.WriteLine(item);
        }
        ;

        int sumAlder = people.Aggregate(0, (sum, p) => sum + p.Age);
        Console.WriteLine($"Summen af aldrene er: {sumAlder}");

        int HøjesteAlder = people.Aggregate(0, (max, p) => p.Age > max ? p.Age : max);
        Console.WriteLine($"Den højeste alder er: {HøjesteAlder}");

        int AlderOver20 = people.Where(p => p.Age > 20).Aggregate(0, (sum, p) => sum + p.Age);
        Console.WriteLine($"Summen af aldrene for personer over 20 er: {AlderOver20}");


        var GrupperetEfterAlder = people.GroupBy(p => p.Age).Select(g => new { Alder = g.Key, Vægt = g.Sum(p => p.Vægt) }).ToList();

        foreach (var group in GrupperetEfterAlder)
        {
            Console.WriteLine($"Alder: {group.Alder}");
            Console.WriteLine($"  - Samlet vægt: {group.Vægt}");
        }

        
    }
}