using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;

public class KursRegisteret
{
    public List<Kurs> KursListe { get; private set; } // Private set betyr klassen selv kan andre det, hensikten er: Andre deler av programmet kan se listen, men ikke endre/erstatte den.

    public KursRegisteret()
    {
        KursListe = new List<Kurs>();
    }

    public bool OpprettKurs(string kode, string navn, int studiepoeng, int maksplasser)
    {
        if (string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(navn)) //Sjekker om kode ELLER navn er tomme eller bare har "space", null, "", " " = true
            return false;

        foreach (var k in KursListe) //Vi sjekker om koden eksiterer først. Vi ser gjennom hver vare en om gangen hvor "k" er kurset/emnet i registeret. DERSOM vi legger til samme kurs/kode = returner FALSE.
        {
            if (k.Kode == kode)
                return false;
        }

        KursListe.Add(new Kurs(kode, navn, studiepoeng, maksplasser)); // Dersom loop er "TRUE" går den gjennom til KursListe.Add = Legger til kurs som ikke er ugyldig og som ikke er inkludert i listen
        return true;
    }

    public Kurs FinnKurs(string kode)
    {
        foreach (var k in KursListe)
        {
            if (k.Kode == kode)
                return k;
        }
        return null;
    }

    public List<Kurs> SøkKurs(string søketekst)
    {
        var resultat = new List<Kurs>(); // Oppretter en tom liste for kurs som passer til søke ordet

        if (string.IsNullOrWhiteSpace(søketekst)) // Returnerer tomt hvis ingenting relevant er skrevet i søkefeltet
            return resultat;

        string s = søketekst.ToLower(); // Små bokstaver

        foreach (var k in KursListe) // Går gjennom hele lista i en loop
        {
            if (k.Kode.ToLower().Contains(s) || k.Navn.ToLower().Contains(s)) // Hvis kurs kode eller navn finnes i databasen:
                resultat.Add(k); // legger til kurset til lista
        }

        return resultat; // Returnerer alle kursene som matcher søket i lista.
    }
}
 
