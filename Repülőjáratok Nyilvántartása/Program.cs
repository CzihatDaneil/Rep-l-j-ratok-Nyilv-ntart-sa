using Repülőjáratok_Nyilvántartása;

List<Jarat> adatok = new List<Jarat>();

if (File.Exists("jaratok.txt"))
{
    foreach (string sor in File.ReadAllLines("jaratok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Jarat jarat = new Jarat(sor);
            adatok.Add(jarat);
            Console.WriteLine(jarat.ToString());
        }
    }

}
else Console.WriteLine("A txt nem létezik!");
int osszUtas = adatok.Sum(j => j.EladottJegyek);
double atlagAr = adatok.Average(j => j.Jegyar);
int legrovidebb = adatok.Min(j => j.TavolsagKm);
int legdragabb = adatok.Max(j => j.Jegyar);
int WizzDb = adatok.Count(j => j.Legitarsasag == "Wizz Air");
bool vanHosszu = adatok.Any(j => j.TavolsagKm > 3000);

Console.WriteLine("\nStatisztikák:");
Console.WriteLine($"Összes utas száma: {osszUtas:N0} fő");
Console.WriteLine($"Átlagos jegyár: {atlagAr:N0} Ft");
Console.WriteLine($"Legrövidebb repülési távolság: {legrovidebb} km");
Console.WriteLine($"Legmagasabb jegyár: {legdragabb:N0} Ft");
Console.WriteLine($"Wizz Air járatok száma: {WizzDb} db");
Console.WriteLine($"Van 3000 km-nél távolabbi járat? {(vanHosszu ? "Igen" : "Nem")}\n");

Console.WriteLine("\nLégitársaság kereső");
Console.Write("Add meg a keresett légitársaság nevét: ");
string keresett = Console.ReadLine() ;

bool talalat = false;
foreach (Jarat t in adatok)
{
    if (t.LegitarsasagEgyezik(keresett))
    {
        talalat = true;
        int bevetel = t.OsszesBevetel();
        Console.WriteLine($"- [{t.Jaratszam}] {t.Celallomas} -> Összes jegybevétel: {bevetel:N0} Ft");
    }
}
if (!talalat) Console.WriteLine("Nincs ilyen légitársaság a kínálatban.");

List<string> kimenet = new List<string>();
foreach (Jarat k in adatok)
{
    if (k.Jegyar < 30000)
    {
        kimenet.Add(k.ToString());
    }
}
File.WriteAllLines("fapados_jaratok.txt", kimenet);
Console.WriteLine($"\nSikeresen elmentve {kimenet.Count} db 30 000 Ft alatti járat a 'fapados_jaratok.txt' fájlba."); File.WriteAllLines("fapados_jaratok.txt", kimenet); Console.WriteLine($"\nSikeresen elmentve {kimenet.Count} db 30 000 Ft alatti járat a 'fapados_jaratok.txt' fájlba.");