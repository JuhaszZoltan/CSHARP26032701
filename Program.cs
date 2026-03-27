using System.Text;

const string AllatokTxt = "..\\..\\..\\data\\allatok.txt";

List<Department> departments = [];
List<Zookeeper> zookeepers = [];
List<Animal> animals = [];

#region file reading
using StreamReader sr = new(AllatokTxt, Encoding.UTF8);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var tmp = sr.ReadLine()!.Split(';');

    //     0        1         2         3
    //allat_id;allat_nev;allat_faj;allat_eletkor;
    //       4          5           6
    //reszleg_id;reszleg_nev;reszleg_meret_nm;
    //       7          8           9
    //gondozo_id;gondozo_nev;gondozo_szakterulet

    int dptId = int.Parse(tmp[4]);
    int kprId = int.Parse(tmp[7]);

    Department? dpt = departments.SingleOrDefault(d => d.Id == dptId);
    if (dpt is null)
    {
        dpt = new()
        {
            Id = dptId,
            Name = tmp[5],
            Size = int.Parse(tmp[6])
        };
        departments.Add(dpt);
    }

    Zookeeper? kpr = zookeepers.SingleOrDefault(k => k.Id == kprId);
    if (kpr is null)
    {
        kpr = new()
        {
            Id = kprId,
            Name = tmp[8],
            Expertise = tmp[9],
        };
        zookeepers.Add(kpr);
    }

    animals.Add(new()
    {
        Id = int.Parse(tmp[0]),
        Name = tmp[1] == "NULL" ? null : tmp[1],
        Species = tmp[2],
        Age = float.Parse(tmp[3].Replace('.', ',')),
        Department = dpt,
        Zookeeper = kpr,
    });
}
#endregion

Console.WriteLine($"nbr of departments: {departments.Count}");
Console.WriteLine($"nbr of keepers: {zookeepers.Count}");
Console.WriteLine($"nbr of animals: {animals.Count}");

var f01 = animals.Where(a => a.Species == "Oroszlán").Average(a => a.Age);
Console.WriteLine($"query #01: {f01:0.00} years");

var f02 = animals.Count(a => a.Name is not null);
Console.WriteLine($"query #02: {f02} pcs");

var f03 = animals.Where(a => a.Department.Name == "Majom-sziget" && a.Age > 2);
Console.WriteLine($"query #03:\n{string.Join('\n', f03)}");

var f04 = animals.GroupBy(a => a.Zookeeper);
Console.WriteLine("query #04:");
foreach (var grp in f04) Console.WriteLine($"\t{grp.Key.Name+':', -13} {grp.Count()} pcs");

var f05 = animals.Where(a => a.Zookeeper.Name == "Nagy Anna").DistinctBy(a => a.Species).Count();
Console.WriteLine($"query #05: {f05} pcs");

var f06 = animals.Where(a => a.Department.Size < 2000).Select(a => a.Species).Distinct().Order();
Console.WriteLine("query #06:");
foreach (var spc in f06) Console.WriteLine($"\t{spc}");

var f07 = animals.GroupBy(a => a.Department);
Console.WriteLine("query #07:");
foreach (var grp in f07) Console.WriteLine($"\t{grp.Key.Name+':', -17} {grp.Count() / (float)grp.Key.Size * 100:0.0000} pp100sm");

var f08 = animals.Where(a => a.Zookeeper == (zookeepers.Single(z => z.Expertise == "Vízi állatok")))
    .Select(a => a.Department.Name).Distinct();
Console.WriteLine($"query #08: {string.Join(", ", f08)}");

Console.Write($"query #09: input species: ");
string spcs = Console.ReadLine()!;
var f09 = animals.FirstOrDefault(a => a.Species == spcs);
Console.WriteLine($"\t{(f09 is null ? "no match" : $"{f09.Zookeeper.Name}")}");