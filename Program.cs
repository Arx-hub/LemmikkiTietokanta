namespace LemmikkiTietokanta;

using Microsoft.Data.Sqlite;

class Program
{
    static void Main(string[] args)
    {
        LemmikkiDB lemmikkiDB = new LemmikkiDB();

        while (true)
        {
            Console.WriteLine("Haluatko rekisteröidä uusi omistaja (R), päivittää puhelinnumeroa (P), etsiä lemmikin omistajan puhelinnumeroa (E) vai poistua (X)?");
            string? valinta = Console.ReadLine();

            switch (valinta)
            {
                case "R":
                    Console.WriteLine("Anna omistajan nimi:");
                    string? nimi1 = Console.ReadLine();
                    Console.WriteLine("Anna puhelinnumero:");
                    string? puhelinnumero1 = Console.ReadLine();
                    Console.WriteLine("Anna lemmikin nimi:");
                    string? nimi2 = Console.ReadLine();
                    Console.WriteLine("Anna lemmikin laji:");
                    string? laji = Console.ReadLine();
                    lemmikkiDB.LisaaOmistajaLemmikki(nimi1, puhelinnumero1, nimi2, laji);
                    break;

                case "P":
                    //Päivitä omistajan puhelinnumero
                    Console.WriteLine("Anna omistajan nimi:");
                    string? nimi3 = Console.ReadLine();
                    Console.WriteLine("Anna puhelinnumero:");
                    string? puhelinnumero2 = Console.ReadLine();
                    lemmikkiDB.PaivitaPuhelinnumero(nimi3, puhelinnumero2);
                    break;

                case "E":
                    //Hae omistajan puhelinnumero
                    Console.WriteLine("Anna lemmikin nimi:");
                    string? haettavanNimi = Console.ReadLine();
                    string? puhelinnumero3 = lemmikkiDB.EtsiOmistajanPuhelinnumero(haettavanNimi);
                    Console.WriteLine(puhelinnumero3);
                    break;

                case "X":
                    return;

                default:
                    Console.WriteLine("Väärä valinta, Anna R, P, E tai X.");
                    break;
            }
        }
        
    }
}
