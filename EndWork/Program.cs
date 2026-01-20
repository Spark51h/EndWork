using System;
using System.Collections.Generic;
using System.Linq;

class Clinet
{
    public int Id { get; set; }
    public string Nmae { get; set; }
}

class Ordr
{
    public int ClinetId { get; set; }
    public decimal Suma { get; set; }
    public DateTime Dataa { get; set; }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Clinet> clinets = new List<Clinet>()
        {
            new Clinet { Id = 1, Nmae = "Petro" },
            new Clinet { Id = 2, Nmae = "Serhii" },
            new Clinet { Id = 3, Nmae = "Arsenii" }
        };

        List<Ordr> ordrs = new List<Ordr>()
        {
            new Ordr { ClinetId = 1, Suma = 1200, Dataa = new DateTime(2025, 1, 10) },
            new Ordr { ClinetId = 2, Suma = 1800, Dataa = new DateTime(2025, 2, 5) },

            new Ordr { ClinetId = 3, Suma = 900,  Dataa = new DateTime(2025, 1, 15) },
            new Ordr { ClinetId = 3, Suma = 1400, Dataa = new DateTime(2025, 2, 1) },
            new Ordr { ClinetId = 3, Suma = 700,  Dataa = new DateTime(2025, 2, 20) },
            new Ordr { ClinetId = 3, Suma = 1600, Dataa = new DateTime(2025, 3, 3) }
        };

        Console.WriteLine("1) Загальна сума покупок для кожного клієнта");
        var totalByClinet = ordrs
            .GroupBy(o => o.ClinetId)
            .Select(grp => new
            {
                Name = clinets.First(c => c.Id == grp.Key).Nmae,
                Total = grp.Sum(x => x.Suma)
            });

        foreach (var el in totalByClinet)
            Console.WriteLine(el.Name + " - " + el.Total);

        Console.WriteLine("\n2) Клієнт який витратив найбільше грошей");
        var bestClinet = totalByClinet.OrderByDescending(x => x.Total).First();
        Console.WriteLine(bestClinet.Name);

        Console.WriteLine("\n3) Ім'я, кількість замовлень, середній чек");
        var statystik = ordrs
            .GroupBy(o => o.ClinetId)
            .Select(grp => new
            {
                Name = clinets.First(c => c.Id == grp.Key).Nmae,
                Cunt = grp.Count(),
                Avrage = grp.Average(x => x.Suma)
            });

        foreach (var s in statystik)
            Console.WriteLine(s.Name + " | " + s.Cunt + " | " + s.Avrage);

        Console.WriteLine("\n4) Найдорожче замовлення кожного клієнта");
        var maxOrdr = ordrs
            .GroupBy(o => o.ClinetId)
            .Select(grp => new
            {
                Name = clinets.First(c => c.Id == grp.Key).Nmae,
                MaxSuma = grp.Max(x => x.Suma)
            });

        foreach (var m in maxOrdr)
            Console.WriteLine(m.Name + " - " + m.MaxSuma);

        Console.WriteLine("\n5) Клієнти з сумою > 1000 і мінімум 2 замовленя");
        var richClinets = ordrs
            .GroupBy(o => o.ClinetId)
            .Where(grp => grp.Sum(x => x.Suma) > 1000 && grp.Count() >= 2)
            .Select(grp => clinets.First(c => c.Id == grp.Key).Nmae);

        foreach (var r in richClinets)
            Console.WriteLine(r);

        Console.WriteLine("\n6) Групування замовлень по місяцям");
        var byMounth = ordrs
            .GroupBy(o => o.Dataa.Month)
            .Select(grp => new
            {
                Mounth = grp.Key,
                Cunt = grp.Count(),
                TotalSuma = grp.Sum(x => x.Suma)
            });

        foreach (var m in byMounth)
            Console.WriteLine("Місяць " + m.Mounth + ": " + m.Cunt + " замовленя, сума " + m.TotalSuma);
    }
}
