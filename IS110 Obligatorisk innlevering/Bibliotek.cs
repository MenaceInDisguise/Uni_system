using IS110_Obligatorisk_innlevering;
using System.Collections.Generic;

namespace IS110_Obligatorisk_innlevering;

public class Bibliotek
{
    public List<Bok> Bøker { get; private set; }
    public List<Lån> LåneHistorikk { get; private set; }

    public Bibliotek()
    {
        Bøker = new List<Bok>();
        LåneHistorikk = new List<Lån>();
    }

    public Bok FinnBok(int id)
    {
        foreach (var b in Bøker)
        {
            if (b.Id == id)
                return b;
        }
        return null;
    }

    public List<Bok> SøkBok(string søk)
    {
        var resultat = new List<Bok>();
        if (string.IsNullOrWhiteSpace(søk))
            return resultat;

        string s = søk.ToLower();

        foreach (var b in Bøker)
        {
            if (b.Tittel.ToLower().Contains(s) || b.Forfatter.ToLower().Contains(s))
                resultat.Add(b);
        }

        return resultat;
    }

    public bool RegistrerBok(int id, string tittel, string forfatter, int år, int antall)
    {
        if (antall <= 0)
            return false;

        Bok eksisterende = FinnBok(id);

        // Hvis boka finnes fra før: øk antall eksemplarer
        if (eksisterende != null)
        {
            eksisterende.Kopier += antall;
            return true;
        }

        Bøker.Add(new Bok(id, tittel, forfatter, år, antall));
        return true;
    }

    public bool LånBok(int bokId, Bruker låner)
    {
        Bok bok = FinnBok(bokId);
        if (bok == null)
            return false;

        if (låner == null)
            return false;

        if (!bok.LånUt())
            return false;

        LåneHistorikk.Add(new Lån(bok, låner));
        return true;
    }

    public bool ReturnerBok(int bokId)
    {
        Bok bok = FinnBok(bokId);
        if (bok == null)
            return false;

        // Finn første aktive lån på denne boka
        foreach (var l in LåneHistorikk)
        {
            if (l.Bok.Id == bokId && l.Returnert == false)
            {
                if (!bok.Returner())
                    return false;

                l.MarkertReturnert();
                return true;
            }
        }

        return false;
    }

    public void AktiveLån()
    {
        bool AktivLån = false;

        foreach (var l in LåneHistorikk)
        {
            if (l.Returnert == false)
            {
                System.Console.WriteLine(l.ToString());
                AktivLån = true;
            }
        }

        if (!AktivLån)
            System.Console.WriteLine("Ingen aktive lån.");
    }

    public void SkrivHistorikk()
    {
        if (LåneHistorikk.Count == 0)
        {
            System.Console.WriteLine("Ingen lånehistorikk.");
            return;
        }

        foreach (var l in LåneHistorikk)
            System.Console.WriteLine(l.ToString());
    }

    public void SkrivUtAlleBøker()
    {
        if (Bøker.Count == 0)
        {
            Console.WriteLine("Ingen bøker registert.");
            return;
        }

        Console.WriteLine("\n--- Alle bøker ---");
        foreach ( var bok in Bøker)
        {
            Console.WriteLine(bok.ToString());
        }
    }
}