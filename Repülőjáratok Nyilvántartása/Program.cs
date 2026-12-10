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
