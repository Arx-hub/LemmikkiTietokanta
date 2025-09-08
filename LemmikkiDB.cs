using System.Data;
using Microsoft.Data.Sqlite;

public class LemmikkiDB
{
    private string _connectionString = "Data Source = lemmikki.db";

    public LemmikkiDB()
    {
        //Luodaan yhteys tietokantaan.
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        //Luodaan taulut, jos niitä ei vielä ole
        //Yksinkertainen tietokanta, jossa on yksi taulu

        //Taulu Omistajia sarakkeet id, nimi, puhelin
        var commandForOwnerTableCreation = connection.CreateCommand();
        commandForOwnerTableCreation.CommandText = "CREATE TABLE IF NOT EXISTS Omistajat (id INTEGER PRIMARY KEY, nimi TEXT, puhelinnumero REAL)";
        commandForOwnerTableCreation.ExecuteNonQuery();

        //Taulu Lemmikit sarakkeet id, nimi, laji, omistajan_id
        var commandForPetTableCreation = connection.CreateCommand();
        commandForOwnerTableCreation.CommandText = "CREATE TABLE IF NOT EXISTS Lemmikit (id INTEGER PRIMARY KEY, nimi TEXT, laji TEXT, omistajan_id FOREIGN KEY REFERENCES Omistajat.id)";
        commandForOwnerTableCreation.ExecuteNonQuery();
        connection.Close();
    }

    public void PaivitaPuhelinnumero()
    {

    }

    public string EtsiOmistajanPuhelinnumero(string haettavanNimi)
    {
        //Luodaan yhteys tietokantaan
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var commandForSearch = connection.CreateCommand();
        commandForSearch.CommandText = "SELECT puhelinnumero From Omistajat WHERE Lemmikit.nimi LIKE @Nimi";
        commandForSearch.Parameters.AddWithValue("Nimi", haettavanNimi);
        var reader = commandForSearch.ExecuteReader();
        string puhelinnumero = "";

        while (reader.Read())
        {
            puhelinnumero += $"Omistajan nimi: {reader.GetString(1)}, Puhelinnumero: {reader.GetInt32(2)}";
        }
        reader.Close();
        connection.Close();

        if (puhelinnumero == "")
        {
            return "puhelinnumeroa ei löytynyt.";
        }
        return puhelinnumero;
    }
}