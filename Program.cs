namespace LemmikkiTietokanta;

using Microsoft.Data.Sqlite;

class Program
{
    static void Main(string[] args)
    {
        LemmikkiDB lemmikkiDB = new LemmikkiDB();

        while (true)
        {
            Console.WriteLine("Haluatko päivittää puhelinnumeroa (P) vai etsiä omistajan puhelinnumeroa (E)?");
            string? valinta = Console.ReadLine();

            switch (valinta)
            {
                case "P":
                    Console.WriteLine();
                    break;

                case "E":
                    //Hae omistajan puhelinnumero
                    Console.WriteLine("Anna lemmikin nimi:");
                    string? haettavanNimi = Console.ReadLine();
                    string? puhelinnumero = lemmikkiDB.EtsiOmistajanPuhelinnumero(haettavanNimi);
                    Console.WriteLine(puhelinnumero);
                    break;

                default:
                    Console.WriteLine("Väärä valinta, Anna P tai E.");
                    break;
            }
        }
        
    }
}
